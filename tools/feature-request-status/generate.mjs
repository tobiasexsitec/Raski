// Builds wwwroot/feature-request-status.json from the backlog so the app can show users what
// happened to their feature requests without anyone entering it by hand.
//
// Sources (all in Raski/DevOps):
//   items/*.md             "- **Önskemål:** <id>, <id>" links requests to a backlog item
//   backlog.md             the Öppna/Klara tables give each item's status and release version
//   onskemal-avbojda.md    declined requests with a reason and whether to show it
//
// The output is public, so it only ever contains request ids, backlog ids, states, versions
// and reasons explicitly marked as visible.
//
// Usage: node generate.mjs <devops-dir> <output-file>

import { readFileSync, readdirSync, writeFileSync, existsSync, mkdirSync } from "node:fs";
import { join, dirname } from "node:path";

const [devOpsDir, outputFile] = process.argv.slice(2);

if (!devOpsDir || !outputFile) {
    console.error("Usage: node generate.mjs <devops-dir> <output-file>");
    process.exit(1);
}

const warnings = [];

function cells(line) {
    return line.trim().replace(/^\|/, "").replace(/\|$/, "").split("|").map(c => c.trim());
}

function isTableRow(line) {
    return line.trim().startsWith("|") && !/^\|\s*-{3}/.test(line.trim());
}

// Backlog id -> { state, version }
function readBacklog() {
    const items = new Map();
    let section = null;

    for (const line of readFileSync(join(devOpsDir, "backlog.md"), "utf8").split(/\r?\n/)) {
        if (line.startsWith("## ")) {
            section = line.slice(3).trim();
            continue;
        }

        const idMatch = /^\|\s*\[(B-\d+)\]/.exec(line);
        if (!idMatch || !isTableRow(line)) {
            continue;
        }

        const columns = cells(line);
        const id = idMatch[1];

        if (section === "Öppna") {
            // ID | Titel | Typ | Status | Prioritet | Skapad
            items.set(id, { state: columns[3] === "Pågår" ? "inProgress" : "backlog" });
        } else if (section === "Klara") {
            // ID | Titel | Typ | Prioritet | Klar | Released
            const version = columns[5] ?? "";
            items.set(id, version ? { state: "released", version } : { state: "done" });
        } else if (section === "Borttagna") {
            items.set(id, { state: "declined" });
        }
    }

    return items;
}

// Request id -> backlog ids
function readLinks() {
    const links = new Map();
    const itemsDir = join(devOpsDir, "items");

    for (const file of readdirSync(itemsDir).filter(f => f.endsWith(".md")).sort()) {
        const backlogId = /^(B-\d+)/.exec(file)?.[1];
        if (!backlogId) {
            continue;
        }

        const text = readFileSync(join(itemsDir, file), "utf8");
        const match = /^- \*\*Önskemål:\*\*(.*)$/m.exec(text);
        if (!match) {
            continue;
        }

        for (const requestId of match[1].split(",").map(s => s.trim()).filter(Boolean)) {
            const list = links.get(requestId) ?? [];
            list.push(backlogId);
            links.set(requestId, list);
        }
    }

    return links;
}

// Request id -> { reason?: string }
function readDeclined() {
    const declined = new Map();
    const file = join(devOpsDir, "onskemal-avbojda.md");

    if (!existsSync(file)) {
        return declined;
    }

    for (const line of readFileSync(file, "utf8").split(/\r?\n/)) {
        if (!isTableRow(line)) {
            continue;
        }

        // Önskemål | Motivering | Visa motivering
        const [requestId, reason, show] = cells(line);
        if (!requestId || requestId === "Önskemål") {
            continue;
        }

        const visible = (show ?? "").toLowerCase() === "ja";
        declined.set(requestId, visible && reason ? { reason } : {});
    }

    return declined;
}

// Lower rank = less far along. A request linked to several items is only as done as the
// least finished of them.
const rank = { backlog: 0, inProgress: 1, done: 2, released: 3 };

const backlog = readBacklog();
const links = readLinks();
const declined = readDeclined();
const requests = {};

for (const [requestId, backlogIds] of links) {
    const known = backlogIds.filter(id => {
        if (backlog.has(id)) {
            return true;
        }
        warnings.push(`${id} länkar önskemålet ${requestId} men finns inte i backlog.md.`);
        return false;
    });

    if (known.length === 0) {
        continue;
    }

    // A removed item only declines the request when nothing else linked to it is still alive.
    const alive = known.filter(id => backlog.get(id).state !== "declined");
    if (alive.length === 0) {
        requests[requestId] = { state: "declined", ...(declined.get(requestId) ?? {}) };
        continue;
    }

    const least = alive
        .map(id => backlog.get(id))
        .reduce((a, b) => (rank[a.state] <= rank[b.state] ? a : b));

    // Several released items can have different versions; the newest is when it was all out.
    const version = least.state === "released"
        ? alive.map(id => backlog.get(id).version).sort(compareVersions).at(-1)
        : undefined;

    requests[requestId] = { state: least.state, items: alive, ...(version ? { version } : {}) };

    if (declined.has(requestId)) {
        warnings.push(`Önskemålet ${requestId} är både länkat (${alive.join(", ")}) och avböjt; länken gäller.`);
    }
}

for (const [requestId, info] of declined) {
    if (!(requestId in requests)) {
        requests[requestId] = { state: "declined", ...info };
    }
}

function compareVersions(a, b) {
    const pa = a.split(".").map(Number);
    const pb = b.split(".").map(Number);
    for (let i = 0; i < Math.max(pa.length, pb.length); i++) {
        const diff = (pa[i] ?? 0) - (pb[i] ?? 0);
        if (diff !== 0) {
            return diff;
        }
    }
    return 0;
}

const sorted = Object.fromEntries(Object.keys(requests).sort().map(k => [k, requests[k]]));
const json = JSON.stringify({ requests: sorted }, null, 2) + "\n";

// MSBuild's canonical message format, so Exec reports these as build warnings.
for (const warning of warnings) {
    console.warn(`feature-request-status : warning FRS001 : ${warning}`);
}

// Only touch the file when it changes so incremental builds stay incremental.
if (!existsSync(outputFile) || readFileSync(outputFile, "utf8") !== json) {
    mkdirSync(dirname(outputFile), { recursive: true });
    writeFileSync(outputFile, json);
}
