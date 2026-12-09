const API_URL = "/api/auth";
const TOKEN_KEY = "ms_token";

export async function registerUser(userData) {
  const response = await fetch(`${API_URL}/register`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(userData),
  });

  if (!response.ok) {
    throw new Error(`Ошибка регистрации: ${response.status}`);
  }
}

export async function loginUser(email, password) {
  const response = await fetch(`${API_URL}/login`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });

  if (!response.ok) {
    throw new Error("Не удалось выполнить вход");
  }

  const data = await response.json();
  if (data?.token) {
    localStorage.setItem(TOKEN_KEY, data.token);
  }
  return data;
}

export async function logoutUser() {
  const token = localStorage.getItem(TOKEN_KEY);
  const headers = token ? { Authorization: `Bearer ${token}` } : {};

  try {
    const response = await fetch(`${API_URL}/logout`, {
      method: "POST",
      credentials: "include",
      headers,
    });
    if (!response.ok && response.status !== 401) {
      throw new Error("Не удалось выполнить выход");
    }
  } finally {
    localStorage.removeItem(TOKEN_KEY);
  }
}
