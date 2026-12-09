import { apiFetch, formatDuration } from "./client.js";

export async function getPlaylists() {
  return apiFetch("/api/playlists");
}

export async function getPlaylistDetail(playlistId) {
  const data = await apiFetch(`/api/playlists/${playlistId}`);
  return {
    ...data,
    tracks: (data?.tracks || []).map((t) => ({
      ...t,
      durationSeconds: typeof t.duration === "number" ? t.duration : 0,
      duration: formatDuration(t.duration),
    })),
  };
}

export async function createPlaylist(payload) {
  return apiFetch("/api/playlists", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function deletePlaylist(playlistId) {
  return apiFetch(`/api/playlists/${playlistId}`, { method: "DELETE" });
}

export async function addTrackToPlaylist(playlistId, trackId) {
  return apiFetch(`/api/playlists/${playlistId}/tracks`, {
    method: "POST",
    body: JSON.stringify({ trackId }),
  });
}

export async function removeTrackFromPlaylist(playlistId, trackId) {
  return apiFetch(`/api/playlists/${playlistId}/tracks/${trackId}`, {
    method: "DELETE",
  });
}
