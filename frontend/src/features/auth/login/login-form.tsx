"use client";

import { useForm } from "react-hook-form";
import { TextField } from "@/components/forms/text-field";
import { Button } from "@/components/ui/button";
import { Field, FieldError, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { setApiFormErrors } from "@/components/forms/set-api-form-errors";
import { login, type LoginInput } from "./login-api";
import { useState, useTransition } from "react";
import { useRouter } from "next/navigation";
import { ArrowRight, Eye, EyeOff } from "lucide-react";

export function LoginForm() {
  const router = useRouter();
  const [showPassword, setShowPassword] = useState(false);
  const [isRedirecting, startTransition] = useTransition();
  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } =
    useForm<LoginInput>();

  async function onSubmit(input: LoginInput) {
    try {
      await login(input);
      startTransition(() => router.replace("/anasayfa"));
    } catch (error) {
      setApiFormErrors<LoginInput>(error, ["email", "password"], setError, "Giriş yapılamadı.");
    }
  }

  

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="grid gap-5">
      <TextField
        id="email"
        label="E-posta adresi"
        type="email"
        autoComplete="username"
        placeholder="ornek@otoservis.com"
        className="h-12 rounded-lg border-[#C9C2BA] bg-transparent px-4 text-base shadow-none placeholder:text-[#242424]/40 focus-visible:border-[#F2A10C] focus-visible:ring-[#F2A10C]/20"
        required
        error={errors.email?.message}
        {...register("email")}
      />

      <Field data-invalid={Boolean(errors.password?.message)}>
        <FieldLabel htmlFor="password" className="text-base font-semibold">Şifre</FieldLabel>
        <div className="relative">
          <Input
            id="password"
            type={showPassword ? "text" : "password"}
            autoComplete="current-password"
            placeholder="Şifrenizi girin"
            className="h-12 rounded-lg border-[#C9C2BA] bg-transparent px-4 pr-12 text-base shadow-none placeholder:text-[#242424]/40 focus-visible:border-[#F2A10C] focus-visible:ring-[#F2A10C]/20"
            required
            aria-invalid={Boolean(errors.password?.message)}
            aria-describedby={errors.password?.message ? "password-error" : undefined}
            {...register("password")}
          />
          <button
            type="button"
            onClick={() => setShowPassword((visible) => !visible)}
            className="absolute inset-y-0 right-0 grid w-12 place-items-center rounded-r-lg text-[#242424]/60 transition-colors hover:text-[#242424] focus-visible:outline-2 focus-visible:outline-offset-[-4px] focus-visible:outline-[#F2A10C]"
            aria-label={showPassword ? "Şifreyi gizle" : "Şifreyi göster"}
          >
            {showPassword ? <EyeOff aria-hidden="true" /> : <Eye aria-hidden="true" />}
          </button>
        </div>
        {errors.password?.message && <FieldError id="password-error">{errors.password.message}</FieldError>}
      </Field>

      {errors.root?.message && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
      <Button
        type="submit"
        disabled={isSubmitting || isRedirecting}
        aria-busy={isSubmitting || isRedirecting}
        className="h-12 justify-between rounded-lg bg-[#2A2A29] px-5 text-base font-semibold text-white shadow-none hover:bg-[#242424] focus-visible:border-[#F2A10C] focus-visible:ring-[#F2A10C]/30"
      >
        <span>{isSubmitting || isRedirecting ? "Giriş yapılıyor…" : "Giriş yap"}</span>
        <ArrowRight aria-hidden="true" className="size-5" />
      </Button>
    </form>
  );
}
