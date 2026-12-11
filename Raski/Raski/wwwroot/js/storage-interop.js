// localStorage helpers for preferences that belong to this device only.
// Private mode can block storage, so failures fall back to "nothing stored".

export function getItem(key) {
    try {
        return localStorage.getItem(key);
    } catch {
        return null;
    }
}

export function setItem(key, value) {
    try {
        localStorage.setItem(key, value);
    } catch {
        // The choice still applies for this visit.
    }
}
