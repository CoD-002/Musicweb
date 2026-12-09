import TrackCard from "../TrackCard/TrackCard.jsx";
import "./TrackGrid.css";

export default function TrackGrid({ tracks, onTrackChange }) {
  return (
    <section className="track-grid" aria-label="Список треков">
      {tracks.map((track) => (
        <TrackCard
          key={track.id}
          track={track}
          onTrackChange={onTrackChange}
        />
      ))}
    </section>
  );
}
