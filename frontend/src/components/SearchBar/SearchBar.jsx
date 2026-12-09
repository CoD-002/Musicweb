import "./SearchBar.css";

export default function SearchBar() {
  return (
    <form className="search-bar" onSubmit={(e) => e.preventDefault()}>
      <input
        type="text"
        className="search-bar__input"
        placeholder="Название трека..."
        aria-label="Название трека"
      />
      <select className="search-bar__select" aria-label="Жанр">
        <option value="">Все жанры</option>
        <option value="rock">Rock</option>
        <option value="pop">Pop</option>
        <option value="electronic">Electronic</option>
        <option value="jazz">Jazz</option>
      </select>
      <input
        type="text"
        className="search-bar__input"
        placeholder="Исполнитель..."
        aria-label="Исполнитель"
      />
      <button type="submit" className="search-bar__button">
        Найти
      </button>
    </form>
  );
}
