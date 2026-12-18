import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  detail?: string;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  readonly fieldErrors: Record<string, string>;

  constructor(message: string, fieldErrors: Record<string, string> = {}) {
    super(message);
    this.name = 'ApiError';
    this.fieldErrors = fieldErrors;
  }

  fieldError(field: string): string | null {
    const key = Object.keys(this.fieldErrors).find(
      (name) => name.toLowerCase() === field.toLowerCase(),
    );
    return key ? this.fieldErrors[key] : null;
  }
}

export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error;
  }

  if (!(error instanceof HttpErrorResponse)) {
    return new ApiError('Something went wrong. Please try again.');
  }

  if (error.status === 0) {
    return new ApiError(
      "We can't reach the server. Check that the API is running and try again.",
    );
  }

  const body = (error.error ?? {}) as ProblemDetails;
  const fieldErrors: Record<string, string> = {};

  for (const [field, messages] of Object.entries(body.errors ?? {})) {
    if (messages.length > 0) {
      fieldErrors[field] = messages[0];
    }
  }

  const message =
    body.detail ??
    Object.values(fieldErrors)[0] ??
    (error.status >= 500
      ? 'Something went wrong on our side. Please try again in a moment.'
      : 'Something went wrong. Please try again.');

  return new ApiError(message, fieldErrors);
}
