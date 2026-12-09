import "./RecommendationsPage.css";
import TrackGrid from "../../components/TrackGrid/TrackGrid.jsx";

const RECOMMENDED_TRACKS = [
  { id: 101, title: "Starlight Echoes", artist: "Lunar Tide", genre: "Electronic", duration: "3:48", isPlaying: false, isLiked: true },
  { id: 102, title: "Acoustic Morning", artist: "Woodland Trio", genre: "Jazz", duration: "3:22", isPlaying: false, isLiked: false },
  { id: 103, title: "Overdrive Sky", artist: "Crimson Volt", genre: "Rock", duration: "3:55", isPlaying: false, isLiked: true },
  { id: 104, title: "Deep Horizon", artist: "Nordic Ambient", genre: "Ambient", duration: "4:40", isPlaying: false, isLiked: false },
];

export default function RecommendationsPage() {
  return (
    <section className="recommendations-page">
      <h1 className="recommendations-page__title">Рекомендации для вас</h1>
      <p className="recommendations-page__subtitle">
        Персональная подборка треков на основе ваших любимых жанров и истории прослушиваний.
      </p>
      <TrackGrid tracks={RECOMMENDED_TRACKS} />
    </section>
  );
}
