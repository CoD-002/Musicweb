import { apiFetch, formatDuration, TOKEN_KEY } from "./client.js";

export async function getHistory() {
  const data = await apiFetch("/api/history");
  return (data || []).map((item) => ({
    ...item,
    track: item.track
      ? {
          ...item.track,
          durationSeconds: typeof item.track.duration === "number" ? item.track.duration : 0,
          duration: formatDuration(item.track.duration),
        }
      : null,
  }));
}

export async function recordHistory(trackId, isFullPlay = false) {
  if (!localStorage.getItem(TOKEN_KEY) || !trackId) {
    return;
  }
  try {
    await apiFetch("/api/history", {
      method: "POST",
      body: JSON.stringify({ trackId, isFullPlay }),
    });
  } catch {
    // Не прерываем воспроизведение при ошибке записи истории
  }
}
