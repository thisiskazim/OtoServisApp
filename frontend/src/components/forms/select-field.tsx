import type { ComponentProps } from "react";
import { Field, FieldError, FieldLabel } from "@/components/ui/field";
import { NativeSelect } from "@/components/ui/native-select";

type SelectFieldProps = ComponentProps<typeof NativeSelect> & {
  id: string;
  label: string;
  error?: string;
};

export function SelectField({ id, label, error, ...props }: SelectFieldProps) {
  const errorId = `${id}-error`;

  return (
    <Field data-invalid={Boolean(error)}>
      <FieldLabel htmlFor={id}>{label}</FieldLabel>
      <NativeSelect {...props} id={id} aria-invalid={Boolean(error)} aria-describedby={error ? errorId : undefined} />
      {error && <FieldError id={errorId}>{error}</FieldError>}
    </Field>
  );
}
