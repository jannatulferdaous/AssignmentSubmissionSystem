import Cookies from "js-cookie";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000/api";
export const TOKEN_COOKIE_NAME = "token";

export class ApiError extends Error {
  constructor(public status: number, message: string) {
    super(message);
  }
}

function getToken(): string | undefined {
  return Cookies.get(TOKEN_COOKIE_NAME);
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let message = `Request failed with status ${response.status}`;
    try {
      const body = await response.json();
      if (body?.message) message = body.message;
    } catch {
      // response body wasn't JSON — keep the generic message
    }
    throw new ApiError(response.status, message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

interface RequestOptions {
  method?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
  body?: unknown;
}

/**
 * JSON request helper — used for every endpoint except file upload/download.
 * Mirrors the generic apiGet<T> pattern from the TypeScript curriculum,
 * extended to cover all HTTP verbs this app needs.
 */
export async function apiRequest<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const token = getToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: options.method ?? "GET",
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {})
    },
    body: options.body !== undefined ? JSON.stringify(options.body) : undefined
  });

  return handleResponse<T>(response);
}

/** Multipart request helper — used only for assignment submission (text + optional file). */
export async function apiRequestForm<T>(path: string, formData: FormData): Promise<T> {
  const token = getToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: "POST",
    headers: {
      // No Content-Type here — the browser sets the multipart boundary itself.
      ...(token ? { Authorization: `Bearer ${token}` } : {})
    },
    body: formData
  });

  return handleResponse<T>(response);
}

/**
 * Downloads a protected file (the backend requires the same Bearer token as
 * any other endpoint, so a plain <a href> won't work — this fetches with the
 * auth header, then triggers a browser download via a temporary object URL.
 */
export async function downloadFile(path: string, suggestedFileName: string): Promise<void> {
  const token = getToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: token ? { Authorization: `Bearer ${token}` } : {}
  });

  if (!response.ok) {
    throw new ApiError(response.status, "Could not download the file.");
  }

  const blob = await response.blob();
  const objectUrl = URL.createObjectURL(blob);

  const link = document.createElement("a");
  link.href = objectUrl;
  link.download = suggestedFileName;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(objectUrl);
}

export function getAuthToken(): string | undefined {
  return getToken();
}
