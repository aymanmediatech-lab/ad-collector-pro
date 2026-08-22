/** RFC 7807 shape returned by ASP.NET Core's AddProblemDetails/ValidationProblem. */
export interface ApiProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
}
