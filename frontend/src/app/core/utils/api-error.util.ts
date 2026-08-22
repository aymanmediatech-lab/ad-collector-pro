import { HttpErrorResponse } from '@angular/common/http';

import { ApiProblemDetails } from '../models/problem-details.model';

/**
 * Turns an HttpErrorResponse from the API into one user-facing sentence.
 * Prefers FluentValidation field errors (e.g. "Query: A page name, handle,
 * URL, or Page ID is required."), falls back to the ProblemDetails title,
 * then a generic network message -- never surfaces raw stack traces
 * (matches the backend's own "never expose internal exceptions" rule).
 */
export function extractErrorMessage(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'Could not reach the server. Check that the API is running.';
  }

  const problem = error.error as ApiProblemDetails | null | undefined;

  if (problem?.errors) {
    const firstField = Object.values(problem.errors)[0];
    if (firstField?.length) {
      return firstField[0];
    }
  }

  if (problem?.title) {
    return problem.title;
  }

  return `Something went wrong (${error.status}). Please try again.`;
}
