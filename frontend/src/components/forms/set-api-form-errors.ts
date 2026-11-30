import type { FieldPath, FieldValues, UseFormSetError } from "react-hook-form";
import { readApiProblem } from "@/lib/api/problem";

export function setApiFormErrors<T extends FieldValues>(
  error: unknown,
  fields: readonly FieldPath<T>[],
  setError: UseFormSetError<T>,
  fallback: string,
) {
  const problem = readApiProblem(error);
  let hasFieldError = false;

  for (const name of fields) {
    const message = problem.errors?.[name]?.[0];
    if (message) {
      setError(name, { message }, { shouldFocus: !hasFieldError });
      hasFieldError = true;
    }
  }

  if (!hasFieldError) {
    setError("root", { message: problem.detail || problem.title || fallback });
  }
}
