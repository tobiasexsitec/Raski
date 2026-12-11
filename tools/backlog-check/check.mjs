// Checks the backlog in Raski/DevOps for broken tables and duplicate ids (B-116). Several
// sessions create backlog items at the same time and used to pick the same next id.
//
// Usage (from anywhere in the repo):
//   node tools/backlog-check/check.mjs [--ref <ref>] [--against <ref>]
//   node tools/backlog-check/check.mjs --next-id
//
// --ref      the commit to check (default HEAD). Files are read from git, not from the working
//            tree, so uncommitted edits don't hide or cause problems in what a push sends.
// --against  e.g. origin/develop: fails when the checked commit and <against> have each added
//            the same id with different files since they split.
// --next-id  prints the next free id across origin/develop, every branch and every local
//            worktree, including files that aren't committed yet.

import { execFileSync } from "node:child_process";
import { existsSync, readdirSync } from "node:fs";
import { join } from "node:path";

const DEVOPS = "Raski/DevOps";
const ITEMS = `${DEVOPS}/items`;
const BACKLOG = `${DEVOPS}/backlog.md`;

// Columns per table, and which table an item with a given file status belongs in.
const TABLES = { "Öppna": 6, "Klara": 6, "Borttagna": 4 };
const sectionForStatus = status =>
    status === "Klar" ? "Klara" : status === "Borttagen" ? "Borttagna" : "Öppna";

const root = execFileSync("git", ["rev-parse", "--show-toplevel"], { encoding: "utf8" }).trim();

function git(args, options = {}) {
    return execFileSync("git", args, {
        cwd: root,
        encoding: "utf8",
        stdio: ["pipe", "pipe", "pipe"],
        maxBuffer: 64 * 1024 * 1024,
        ...options,
    });
}

function tryGit(args) {
    try {
        return git(args).trim();
    } catch {
        return null;
    }
}

function idOf(fileName) {
    return /^(B-\d+)-.+\.md$/.exec(fileName)?.[1] ?? null;
}

function idNumber(id) {
    return Number(id.slice(2));
}

// Id -> file names in items/ at a commit.
function itemsAt(commit) {
    const items = new Map();
    const listing = git(["ls-tree", "-z", "--name-only", commit, "--", `${ITEMS}/`]);

    for (const path of listing.split("\0").filter(Boolean)) {
        const file = path.slice(ITEMS.length + 1);
        const id = idOf(file);
        if (id) {
            items.set(id, [...(items.get(id) ?? []), file]);
        }
    }

    return items;
}

// Reads many files from one commit in a single git call.
function readFiles(commit, paths) {
    const files = new Map();
    if (paths.length === 0) {
        return files;
    }

    const out = execFileSync("git", ["cat-file", "--batch"], {
        cwd: root,
        input: paths.map(p => `${commit}:${p}`).join("\n") + "\n",
        maxBuffer: 64 * 1024 * 1024,
    });

    let pos = 0;
    for (const path of paths) {
        const end = out.indexOf(10, pos);
        const header = out.toString("utf8", pos, end);
        pos = end + 1;

        const size = /^\S+ blob (\d+)$/.exec(header)?.[1];
        if (size === undefined) {
            continue;
        }

        files.set(path, out.toString("utf8", pos, pos + Number(size)));
        pos += Number(size) + 1;
    }

    return files;
}

function cells(line) {
    return line.trim().replace(/^\|/, "").replace(/\|$/, "").split("|").map(c => c.trim());
}

function check(commit, against) {
    const errors = [];
    const backlog = tryGit(["show", `${commit}:${BACKLOG}`]);
    if (backlog === null) {
        // Commits from before the backlog existed (or other branches) have nothing to check.
        return errors;
    }

    const items = itemsAt(commit);
    for (const [id, files] of items) {
        if (files.length > 1) {
            errors.push(`${id} finns i flera filer: ${files.join(", ")}.`);
        }
    }

    // Id -> { section, line }
    const rows = new Map();
    const linkedFiles = new Set();
    let section = null;

    backlog.split(/\r?\n/).forEach((line, index) => {
        const lineNo = index + 1;
        if (line.startsWith("## ")) {
            section = line.slice(3).trim();
            return;
        }

        if (!(section in TABLES) || !line.trim().startsWith("|")) {
            return;
        }

        const columns = cells(line);
        if (columns[0] === "ID" || /^-{3}/.test(columns[0])) {
            return;
        }

        const where = `backlog.md rad ${lineNo} (${section})`;
        const link = /^\[(B-\d+)\]\(items\/([^)]+)\)$/.exec(columns[0]);
        if (!link) {
            errors.push(`${where}: raden börjar inte med [B-XXX](items/B-XXX-....md).`);
            return;
        }

        const [, id, file] = link;
        if (columns.length !== TABLES[section]) {
            errors.push(`${where}: ${id} har ${columns.length} kolumner, ska ha ${TABLES[section]}.`);
        }

        if (idOf(file) !== id) {
            errors.push(`${where}: ${id} länkar till ${file}, som har ett annat id.`);
        }

        if (!items.get(idOf(file) ?? "")?.includes(file)) {
            errors.push(`${where}: ${id} länkar till items/${file}, som inte finns.`);
        }

        if (rows.has(id)) {
            errors.push(`${where}: ${id} finns redan på rad ${rows.get(id).line}.`);
        } else {
            rows.set(id, { section, line: lineNo });
        }

        linkedFiles.add(file);
    });

    const paths = [...items.values()].flat().map(f => `${ITEMS}/${f}`);
    const contents = readFiles(commit, paths);

    for (const [id, files] of items) {
        for (const file of files) {
            if (!linkedFiles.has(file)) {
                errors.push(`items/${file} saknar rad i backlog.md.`);
                continue;
            }

            const status = /^- \*\*Status:\*\*\s*(.+?)\s*$/m.exec(contents.get(`${ITEMS}/${file}`) ?? "")?.[1];
            const row = rows.get(id);
            if (status && row && sectionForStatus(status) !== row.section) {
                errors.push(`${id} har status ${status} i filen men ligger i ${row.section} (rad ${row.line}).`);
            }
        }
    }

    if (against) {
        errors.push(...collisions(commit, against));
    }

    return errors;
}

// Ids that the checked commit and <against> have each added, with different files, since they
// split. An id that already existed at the split point is a rename, not a collision.
function collisions(commit, against) {
    const base = tryGit(["rev-parse", "--verify", "--quiet", `${against}^{commit}`]);
    if (!base) {
        console.warn(`backlog-check: ${against} finns inte, hoppar över jämförelsen.`);
        return [];
    }

    const split = tryGit(["merge-base", commit, base]);
    if (!split) {
        return [];
    }

    const before = itemsAt(split);
    const ours = itemsAt(commit);
    const theirs = itemsAt(base);
    const errors = [];

    for (const [id, files] of ours) {
        const other = theirs.get(id);
        if (before.has(id) || !other || other.some(f => files.includes(f))) {
            continue;
        }

        errors.push(
            `${id} krockar: den här grenen har items/${files[0]}, men ${against} har redan ` +
            `items/${other[0]}. Byt till ett ledigt id (node tools/backlog-check/check.mjs --next-id).`);
    }

    return errors;
}

function nextId() {
    if (tryGit(["fetch", "--quiet", "--prune", "origin"]) === null) {
        console.warn("backlog-check: kunde inte hämta från origin, använder lokala kopior.");
    }

    const ids = new Set();
    const refs = git(["for-each-ref", "--format=%(objectname)", "refs/heads", "refs/remotes"])
        .split("\n")
        .filter(Boolean);

    for (const commit of new Set(refs)) {
        for (const id of itemsAt(commit).keys()) {
            ids.add(id);
        }
    }

    // Uncommitted files in other sessions' worktrees (and the main folder) count too.
    const worktrees = git(["worktree", "list", "--porcelain"])
        .split("\n")
        .filter(line => line.startsWith("worktree "))
        .map(line => line.slice("worktree ".length));

    for (const worktree of worktrees) {
        const dir = join(worktree, ITEMS);
        if (!existsSync(dir)) {
            continue;
        }

        for (const file of readdirSync(dir)) {
            const id = idOf(file);
            if (id) {
                ids.add(id);
            }
        }
    }

    const highest = Math.max(0, ...[...ids].map(idNumber));
    return `B-${String(highest + 1).padStart(3, "0")}`;
}

const args = process.argv.slice(2);
const option = name => {
    const index = args.indexOf(name);
    return index >= 0 ? args[index + 1] : undefined;
};

if (args.includes("--next-id")) {
    console.log(nextId());
    process.exit(0);
}

const ref = option("--ref") ?? "HEAD";
const commit = tryGit(["rev-parse", "--verify", "--quiet", `${ref}^{commit}`]);
if (!commit) {
    console.error(`backlog-check: hittar inte ${ref}.`);
    process.exit(2);
}

const errors = check(commit, option("--against"));
for (const error of errors) {
    console.error(`backlog-check: ${error}`);
}

process.exit(errors.length > 0 ? 1 : 0);
