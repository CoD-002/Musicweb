import { apiFetch, TOKEN_KEY } from "./client.js";

const API_URL = "/api/auth";

export async function registerUser(userData) {
  const data = await apiFetch(`${API_URL}/register`, {
    method: "POST",
    body: JSON.stringify(userData),
  });
  return data;
}

export async function loginUser(email, password) {
  const data = await apiFetch(`${API_URL}/login`, {
    method: "POST",
    credentials: "include",
    body: JSON.stringify({ email, password }),
  });

  if (data?.token) {
    localStorage.setItem(TOKEN_KEY, data.token);
  }
  return data;
}

export async function getMe() {
  if (!localStorage.getItem(TOKEN_KEY)) {
    return null;
  }
  try {
    return await apiFetch(`${API_URL}/me`);
  } catch {
    localStorage.removeItem(TOKEN_KEY);
    return null;
  }
}

export async function logoutUser() {
  try {
    await apiFetch(`${API_URL}/logout`, {
      method: "POST",
      credentials: "include",
    });
  } catch (err) {
    if (err.status !== 401) {
      throw err;
    }
  } finally {
    localStorage.removeItem(TOKEN_KEY);
  }
}
