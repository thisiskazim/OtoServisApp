// features/auth/register/register-form.tsx
"use client";

import { useRouter } from "next/navigation";
import { useTransition } from "react";
import { useForm } from "react-hook-form";
import { Button } from "@/components/ui/button";
import { TextField } from "@/components/forms/text-field";
import { setApiFormErrors } from "@/components/forms/set-api-form-errors";
import { registerTenant, type RegisterInput } from "./register-api";
import { ArrowRight } from "lucide-react";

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
      setApiFormErrors<RegisterInput>(
        error, fields.map(field => field.name), setError, "Kayıt tamamlanamadı.",
      );
      return;
    }

    startTransition(() => router.replace("/login?registered=1"));
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="grid gap-5">
      <div className="grid gap-x-4 gap-y-3.5 sm:grid-cols-2">
        {fields.map(({ name, label, type, autoComplete }) => (
          <TextField
            key={name}
            id={name}
            label={label}
            type={type}
            autoComplete={autoComplete}
            className="h-11 rounded-lg border-[#C9C2BA] bg-transparent px-4 text-base shadow-none placeholder:text-[#242424]/40 focus-visible:border-[#F2A10C] focus-visible:ring-[#F2A10C]/20"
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

      <Button
        type="submit"
        disabled={isSubmitting || isRedirecting}
        aria-busy={isSubmitting || isRedirecting}
        className="h-12 justify-between rounded-lg bg-[#2A2A29] px-5 text-base font-semibold text-white shadow-none hover:bg-[#242424] focus-visible:border-[#F2A10C] focus-visible:ring-[#F2A10C]/30"
      >
        <span>{isSubmitting || isRedirecting ? "Hesap oluşturuluyor…" : "Servis hesabı oluştur"}</span>
        <ArrowRight aria-hidden="true" className="size-5" />
      </Button>
    </form>
  );
}
