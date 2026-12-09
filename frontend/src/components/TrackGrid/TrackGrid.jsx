import TrackCard from "../TrackCard/TrackCard.jsx";
import "./TrackGrid.css";

export default function TrackGrid({ tracks }) {
  return (
    <section className="track-grid" aria-label="Список треков">
      {tracks.map((track) => (
        <TrackCard
          key={track.id}
          title={track.title}
          artist={track.artist}
          genre={track.genre}
          duration={track.duration}
          isPlaying={track.isPlaying}
          isLiked={track.isLiked}
        />
      ))}
    </section>
  );
}
