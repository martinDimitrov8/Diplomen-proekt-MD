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

export async function getReports(): Promise<ApiReport[]> {
  const response = await fetch(`${API_URL}/reports`);

  if (!response.ok) {
    throw new Error("Неуспешно зареждане на сигналите.");
  }

  return response.json();
}

export async function getCategories(): Promise<ApiCategory[]> {
  const response = await fetch(`${API_URL}/categories`);

  if (!response.ok) {
    throw new Error("Неуспешно зареждане на категориите.");
  }

  return response.json();
}

export async function getReportById(id: string) {
  const response = await fetch(`${API_URL}/reports/${id}`);

  if (!response.ok) {
    throw new Error("Неуспешно зареждане на сигнала.");
  }

  return response.json();
}

export async function createReport(data: {
  title: string;
  description: string;
  address: string;
  categoryId: string;
  createdByUserId: string;
}) {
  const response = await fetch(`${API_URL}/reports`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      ...data,
      latitude: null,
      longitude: null,
    }),
  });

  if (!response.ok) {
    const error = await response.json().catch(() => null);

    throw new Error(
      error?.message || "Неуспешно подаване на сигнала."
    );
  }

  return response.json();
}