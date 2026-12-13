import { HttpErrorResponse } from '@angular/common/http';

export function getApiErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return error instanceof Error ? error.message : 'An unexpected error occurred.';
  }

  if (error.status === 0) {
    return 'Could not reach the API. Check that the .NET server is running at http://localhost:5199.';
  }

  const body: unknown = error.error;
  if (typeof body === 'string' && body.trim()) {
    return body;
  }

  if (body && typeof body === 'object') {
    const problem = body as {
      detail?: unknown;
      title?: unknown;
      message?: unknown;
      errors?: Record<string, string[]>;
    };

    if (typeof problem.detail === 'string') {
      return problem.detail;
    }

    if (typeof problem.message === 'string') {
      return problem.message;
    }

    if (problem.errors) {
      const validationMessages = Object.values(problem.errors).flat();
      if (validationMessages.length > 0) {
        return validationMessages.join(' ');
      }
    }

    if (typeof problem.title === 'string') {
      return problem.title;
    }
  }

  return `The API request failed with status ${error.status}.`;
}
