import "./App.css";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import { AuthProvider } from "./context/AuthContext";
import { PlayerProvider } from "./context/PlayerContext";
import Layout from "./components/Layout/Layout.jsx";
import SearchPage from "./pages/SearchPage/SearchPage.jsx";
import PlaylistsPage from "./pages/PlaylistsPage/PlaylistsPage.jsx";
import RecommendationsPage from "./pages/RecommendationsPage/RecommendationsPage.jsx";
import HistoryPage from "./pages/HistoryPage/HistoryPage.jsx";
import RegisterPage from "./pages/RegisterPage.jsx";
import UserInfoPage from "./pages/UserInfoPage.jsx";
import NotFoundPage from "./pages/NotFoundPage/NotFoundPage.jsx";

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <PlayerProvider>
          <Routes>
            <Route path="/" element={<Layout />}>
              <Route index element={<SearchPage />} />
              <Route path="playlists" element={<PlaylistsPage />} />
              <Route path="recommendations" element={<RecommendationsPage />} />
              <Route path="history" element={<HistoryPage />} />
              <Route path="register" element={<RegisterPage />} />
              <Route path="user" element={<UserInfoPage />} />
              <Route path="*" element={<NotFoundPage />} />
            </Route>
          </Routes>
        </PlayerProvider>
      </AuthProvider>
    </BrowserRouter>
  );
}
