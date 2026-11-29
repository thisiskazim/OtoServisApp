// features/auth/register/register-form.tsx
"use client";

import { useRouter } from "next/navigation";
import { useTransition } from "react";
import { useForm } from "react-hook-form";
import { Button } from "@/components/ui/button";
import { TextField } from "@/components/forms/text-field";
import { readApiProblem } from "@/lib/api/problem";
import { registerTenant, type RegisterInput } from "./register-api";

const fields = [
  { name: "companyName", label: "Servis adı", type: "text", autoComplete: "organization" },
  { name: "subdomain", label: "Alt alan adı", type: "text", autoComplete: "off" },
  { name: "phone", label: "Telefon", type: "tel", autoComplete: "tel" },
  { name: "fullName", label: "Ad soyad", type: "text", autoComplete: "name" },
  { name: "email", label: "E-posta", type: "email", autoComplete: "email" },
  { name: "password", label: "Parola", type: "password", autoComplete: "new-password" },
] as const satisfies ReadonlyArray<{
  name: keyof RegisterInput;
  label: string;
  type: string;
  autoComplete: string;
}>;

export function RegisterForm() {
  const router = useRouter();
  const [isRedirecting, startTransition] = useTransition();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<RegisterInput>();

  async function onSubmit(input: RegisterInput) {
    try {
      await registerTenant(input);
    } catch (error) {
      const problem = readApiProblem(error);
      let hasFieldError = false;

      for (const { name } of fields) {
        const message = problem.errors?.[name]?.[0];
        if (message) {
          setError(name, { message }, { shouldFocus: !hasFieldError });
          hasFieldError = true;
        }
      }

      if (!hasFieldError) {
        setError("root", {
          message: problem.detail || problem.title || "Kayıt tamamlanamadı.",
        });
      }
      return;
    }

    startTransition(() => router.replace("/login?registered=1"));
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="grid gap-5">
      <div className="grid gap-5 sm:grid-cols-2">
        {fields.map(({ name, label, type, autoComplete }) => (
          <TextField
            key={name}
            id={name}
            label={label}
            type={type}
            autoComplete={autoComplete}
            required
            error={errors[name]?.message}
            {...register(name)}
          />
        ))}
      </div>

      {errors.root?.message && (
        <p role="alert" className="text-sm text-destructive">
          {errors.root.message}
        </p>
      )}

      <Button type="submit" disabled={isSubmitting || isRedirecting} aria-busy={isSubmitting || isRedirecting}>
        {isSubmitting || isRedirecting ? "Hesap oluşturuluyor…" : "Servis hesabı oluştur"}
      </Button>
    </form>
  );
}
