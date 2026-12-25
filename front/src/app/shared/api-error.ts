import { HttpErrorResponse } from '@angular/common/http';

interface ApiError {
  messageKey: string | null;
}

function parseBody(raw: unknown): ApiError | null {
  if (typeof raw === 'string') {
    try {
      const parsed: unknown = JSON.parse(raw);
      return parsed && typeof parsed === 'object' ? (parsed as ApiError) : null;
    } catch {
      return null;
    }
  }

  return raw && typeof raw === 'object' ? (raw as ApiError) : null;
}

// TODO: backend might return an message key
// (used as translation key) to describe the details field
export function parseApiError(response: HttpErrorResponse): ApiError {
  if (response.status === 0) return { messageKey: 'errors.network' };

  const body = parseBody(response.error);
  return {
    messageKey: 'errors.' + (body?.messageKey ?? 'default'),
  };
}
