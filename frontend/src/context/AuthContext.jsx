import { createContext, useState } from "react";
import { loginUser, logoutUser } from "../api/auth";

export const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);

  async function handleLogin(email, password) {
    const data = await loginUser(email, password);
    const profile = data?.user ?? data;
    setUser({
      ...profile,
      name: profile.name || profile.userName || profile.email,
    });
  }

  async function handleLogout() {
    try {
      await logoutUser();
    } finally {
      setUser(null);
    }
  }

  return (
    <AuthContext.Provider value={{ user, handleLogin, handleLogout }}>
      {children}
    </AuthContext.Provider>
  );
}
