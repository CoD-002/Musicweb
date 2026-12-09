function formatDuration(seconds) {
  if (typeof seconds !== "number" || Number.isNaN(seconds)) {
    return seconds ?? "0:00";
  }
  const mins = Math.floor(seconds / 60);
  const secs = Math.floor(seconds % 60);
  return `${mins}:${secs.toString().padStart(2, "0")}`;
}

export async function getTracks(query = "rock") {
  const params = new URLSearchParams();
  if (query) {
    params.set("q", query);
  }

  const response = await fetch(`/api/tracks/search?${params.toString()}`);

  if (!response.ok) {
    throw new Error(`Ошибка загрузки треков: ${response.status}`);
  }

  const data = await response.json();

  return data.map((track) => ({
    ...track,
    duration: formatDuration(track.duration),
  }));
}
