// shared/api-error.ts
import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export interface ApiError {
  /** General message to show in a banner/toast */
  message: string;
  /** Per-field messages, keys are camelCased to match form controls */
  fieldErrors: Record<string, string[]>;
}

const camelCase = (s: string) => s.charAt(0).toLowerCase() + s.slice(1);

export function parseApiError(error: HttpErrorResponse): ApiError {
  if (error.status === 0) {
    return { message: 'Cannot reach the server. Check your connection.', fieldErrors: {} };
  }

  const body = error.error as ProblemDetails | null;
  const fieldErrors: Record<string, string[]> = {};

  for (const [key, messages] of Object.entries(body?.errors ?? {})) {
    fieldErrors[camelCase(key)] = messages;
  }

  const hasFieldErrors = Object.keys(fieldErrors).length > 0;

  return {
    message:
      body?.detail ??
      (hasFieldErrors ? 'Please fix the highlighted fields.' : body?.title) ??
      'Something went wrong. Please try again.',
    fieldErrors,
  };
}
