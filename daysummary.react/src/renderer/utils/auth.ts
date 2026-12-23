// Small wrapper around localStorage so the rest of the app never
// touches the storage API directly — makes it easy to swap later
// (e.g. for httpOnly cookies) without hunting through components.

const TOKEN_KEY = "authToken";

export function getToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function setToken(token: string) {
  localStorage.setItem(TOKEN_KEY, token);
}

export function clearToken() {
  localStorage.removeItem(TOKEN_KEY);
}

export function isAuthenticated() {
  const token = getToken();
  if (!token) return false;

  const payload = JSON.parse(atob(token.split(".")[1]));
  if (payload.exp * 1000 < Date.now()) {
    // expired — treat as logged out
    clearToken();
    return false;
  }
  return true;
}
