export class ApiError extends Error {
  readonly status: number;
  readonly body: unknown;

  constructor(status: number, body: unknown) {
    super(`API request failed with status ${status}`);

    this.status = status;
    this.body = body;
  }
}

export const apiFetch = async <T>(url: string, options: RequestInit = {}) => {
  const response = await fetch(`/api${url}`, {
    ...options,
    credentials: "same-origin", // session cookie via the BFF (Phase 2)
    headers: { "Content-Type": "application/json", ...options.headers },
  });

  const text = await response.text();
  const body: unknown = text ? JSON.parse(text) : undefined;

  if (!response.ok) {
    throw new ApiError(response.status, body); // TanStack Query sees the error
  }

  return body as T;
};
