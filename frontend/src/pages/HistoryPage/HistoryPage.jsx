import "./HistoryPage.css";

const HISTORY_ITEMS = [
  { id: 1, title: "Electric Horizon", artist: "Neon Echo", genre: "Rock", playedAt: "Сегодня, 09:20", duration: "3:35" },
  { id: 2, title: "Velvet Coffee", artist: "Blue Quartet", genre: "Jazz", playedAt: "Сегодня, 08:54", duration: "4:02" },
  { id: 3, title: "City Lights", artist: "Urban Beat", genre: "Pop", playedAt: "Вчера, 21:15", duration: "3:05" },
  { id: 4, title: "Neon Pulse", artist: "Synthwave Lab", genre: "Electronic", playedAt: "Вчера, 19:40", duration: "3:30" },
];

export default function HistoryPage() {
  return (
    <section className="history-page">
      <h1 className="history-page__title">История прослушиваний</h1>
      <ul className="history-list">
        {HISTORY_ITEMS.map((item) => (
          <li key={item.id} className="history-item">
            <div className="history-item__main">
              <span className="history-item__title">{item.title}</span>
              <span className="history-item__artist">{item.artist} · {item.genre}</span>
            </div>
            <div className="history-item__meta">
              <span className="history-item__time">{item.playedAt}</span>
              <span className="history-item__duration">{item.duration}</span>
            </div>
          </li>
        ))}
      </ul>
    </section>
  );
}
