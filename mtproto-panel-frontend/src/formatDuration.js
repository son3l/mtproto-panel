export function formatDuration(seconds) {
    if (seconds === null || seconds === undefined) return "-";

    const h = Math.floor(seconds / 3600);
    const m = Math.floor((seconds % 3600) / 60);

    if (h > 0) {
        return `${h} h ${m} min`;
    }

    return `${m} min`;
}
export function formatDateFromEpoch(seconds) {
    if (!seconds) return "-";
    return new Date(seconds * 1000).toLocaleString();
}