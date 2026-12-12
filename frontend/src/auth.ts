
const API_URL = import.meta.env.VITE_API_URL;

export type AuthUser = {
  id: string;
  fullName: string;
  email: string;
  roles: string[];
};

export type AuthResponse = {
  message: string;
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  user: AuthUser;
};

const TOKEN_KEY = 'urbanSignals.accessToken';
const USER_KEY = 'urbanSignals.user';

export function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY);
}

export function getCurrentUser(): AuthUser | null {
  const value = localStorage.getItem(USER_KEY);

  if (!value) return null;

  try {
    return JSON.parse(value) as AuthUser;
  } catch {
    localStorage.removeItem(USER_KEY);
    return null;
  }
}

function saveSession(response: AuthResponse): void {
  localStorage.setItem(TOKEN_KEY, response.accessToken);
  localStorage.setItem(USER_KEY, JSON.stringify(response.user));
}

export function logout(): void {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

export async function login(
  email: string,
  password: string
): Promise<AuthResponse> {
  const response = await fetch(`${API_URL}/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ email, password }),
  });

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || 'Неуспешен вход. Провери имейла и паролата.'
    );
  }

  const result = data as AuthResponse;
  saveSession(result);

  return result;
}

export async function register(data: {
  fullName: string;
  email: string;
  password: string;
}): Promise<void> {
  const response = await fetch(`${API_URL}/auth/register`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(data),
  });

  const result = await response.json();

  if (!response.ok) {
    const message =
      result?.message ||
      result?.title ||
      (result?.errors
        ? Object.values(result.errors).flat().join(' ')
        : 'Неуспешна регистрация.');

    throw new Error(String(message));
  }
}

