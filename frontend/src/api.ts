
import { getToken } from './auth';

const API_URL = import.meta.env.VITE_API_URL;

export type ApiCategory = {
  id: string;
  name: string;
  description?: string;
};

export type ApiReport = {
  id: string;
  title: string;
  description?: string;
  address: string;
  status: string | number;
  createdAtUtc: string;
  category: string;
};

async function apiFetch(
  endpoint: string,
  options: RequestInit = {}
): Promise<Response> {
  const token = getToken();

  const headers = new Headers(options.headers);

  if (options.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  return fetch(`${API_URL}${endpoint}`, {
    ...options,
    headers,
  });
}

export async function getReports(): Promise<ApiReport[]> {
  const response = await apiFetch('/reports');

  if (!response.ok) {
    throw new Error('Неуспешно зареждане на сигналите.');
  }

  return response.json();
}

export async function getCategories(): Promise<ApiCategory[]> {
  const response = await apiFetch('/categories');

  if (!response.ok) {
    throw new Error('Неуспешно зареждане на категориите.');
  }

  return response.json();
}

export async function getReportById(id: string) {
  const response = await apiFetch(`/reports/${id}`);

  if (!response.ok) {
    throw new Error('Неуспешно зареждане на сигнала.');
  }

  return response.json();
}

export async function createReport(data: {
  title: string;
  description: string;
  address: string;
  categoryId: string;
}) {
  const response = await apiFetch('/reports', {
    method: 'POST',
    body: JSON.stringify({
      ...data,
      latitude: null,
      longitude: null,
    }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => null);

    throw new Error(
      error?.message || 'Неуспешно подаване на сигнал.'
    );
  }

  return response.json();
}

export type ApiComment = {
  id: string;
  body: string;
  createdAtUtc: string;
};

export async function getComments(reportId: string): Promise<ApiComment[]> {
  const response = await apiFetch(`/reports/${reportId}/comments`);

  if (!response.ok) {
    throw new Error('Неуспешно зареждане на коментарите.');
  }

  return response.json();
}

export async function createComment(
  reportId: string,
  body: string
): Promise<ApiComment> {
  const response = await apiFetch(`/reports/${reportId}/comments`, {
    method: 'POST',
    body: JSON.stringify({ body }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => null);
    throw new Error(error?.message || 'Неуспешно добавяне на коментар.');
  }

  const result = await response.json();

  return {
    id: result.id,
    body: result.body,
    createdAtUtc: result.createdAtUtc,
  };
}
