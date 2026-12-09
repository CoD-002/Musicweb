import { Outlet } from "react-router-dom";
import Header from "../Header/Header.jsx";
import Navbar from "../Navbar/Navbar.jsx";
import AudioPlayer from "../AudioPlayer/AudioPlayer.jsx";
import "./Layout.css";

export default function Layout() {
  return (
    <>
      <Header />
      <Navbar userName="listener (User)" />
      <main className="page-content">
        <Outlet />
      </main>
      <AudioPlayer
        title="Electric Horizon"
        artist="Neon Echo"
        genre="Rock"
        duration="3:35"
      />
    </>
  );
}
