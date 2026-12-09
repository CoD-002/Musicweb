import { createContext, useState } from "react";
import { loginUser, logoutUser } from "../api/auth";

export const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);

  async function handleLogin(email, password) {
    const currentUser = await loginUser(email, password);
    setUser(currentUser);
  }

  async function handleLogout() {
    await logoutUser();
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, handleLogin, handleLogout }}>
      {children}
    </AuthContext.Provider>
  );
}
