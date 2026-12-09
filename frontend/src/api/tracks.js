import { apiFetch, formatDuration } from "./client.js";

function mapTrack(track) {
  return {
    ...track,
    durationSeconds: typeof track.duration === "number" ? track.duration : 0,
    duration: formatDuration(track.duration),
  };
}

export async function getTracks(queryOrParams = "rock") {
  const params = new URLSearchParams();

  if (typeof queryOrParams === "string") {
    if (queryOrParams.trim()) {
      params.set("q", queryOrParams.trim());
    }
  } else if (queryOrParams && typeof queryOrParams === "object") {
    if (queryOrParams.q?.trim()) params.set("q", queryOrParams.q.trim());
    if (queryOrParams.genre?.trim()) params.set("genre", queryOrParams.genre.trim());
    if (queryOrParams.artist?.trim()) params.set("artist", queryOrParams.artist.trim());
  }

  const data = await apiFetch(`/api/tracks/search?${params.toString()}`);
  return (data || []).map(mapTrack);
}

export async function likeTrack(trackId) {
  return apiFetch(`/api/tracks/${trackId}/like`, { method: "POST" });
}

export async function unlikeTrack(trackId) {
  return apiFetch(`/api/tracks/${trackId}/like`, { method: "DELETE" });
}

export async function getRecommendations() {
  const data = await apiFetch("/api/tracks/recommendations");
  return (data || []).map(mapTrack);
}
