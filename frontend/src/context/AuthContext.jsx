import { createContext, useCallback, useEffect, useState } from "react";
import { getMe, loginUser, logoutUser } from "../api/auth";
import { getPlaylists } from "../api/playlists";

export const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [playlists, setPlaylists] = useState([]);

  const refreshPlaylists = useCallback(async () => {
    try {
      const list = await getPlaylists();
      setPlaylists(list || []);
    } catch {
      setPlaylists([]);
    }
  }, []);

  useEffect(() => {
    async function restoreSession() {
      const me = await getMe();
      if (me) {
        setUser({
          ...me,
          name: me.name || me.userName || me.email,
        });
        await refreshPlaylists();
      }
    }
    restoreSession();
  }, [refreshPlaylists]);

  async function handleLogin(email, password) {
    const data = await loginUser(email, password);
    const profile = data?.user ?? data;
    setUser({
      ...profile,
      name: profile.name || profile.userName || profile.email,
    });
    await refreshPlaylists();
  }

  async function handleLogout() {
    try {
      await logoutUser();
    } finally {
      setUser(null);
      setPlaylists([]);
    }
  }

  return (
    <AuthContext.Provider value={{ user, playlists, refreshPlaylists, handleLogin, handleLogout }}>
      {children}
    </AuthContext.Provider>
  );
}
