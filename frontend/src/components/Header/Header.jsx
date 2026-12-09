import "./Header.css";

export default function Header() {
  return (
    <header className="site-header">
      <div className="site-header__inner">
        <p className="site-header__logo">♪ MusicStream</p>
        <span className="site-header__subtitle">Потоковая музыка из каталога Jamendo</span>
      </div>
    </header>
  );
}
