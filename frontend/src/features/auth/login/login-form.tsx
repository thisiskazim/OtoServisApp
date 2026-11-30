"use client";

import { useForm } from "react-hook-form";
import { TextField } from "@/components/forms/text-field";
import { Button } from "@/components/ui/button";
import { readApiProblem } from "@/lib/api/problem";
import { login, type LoginInput } from "./login-api";
import { useTransition } from "react";
import { useRouter } from "next/navigation";

export function LoginForm() {
  const router = useRouter();
  const [isRedirecting, startTransition] = useTransition();
  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } =
    useForm<LoginInput>();

  async function onSubmit(input: LoginInput) {
    try {
      await login(input);
      startTransition(() => router.replace("/anasayfa"));
    } catch (error) {
      const problem = readApiProblem(error);
      const emailError = problem.errors?.email?.[0];
      const passwordError = problem.errors?.password?.[0];
      if (emailError) setError("email", { message: emailError }, { shouldFocus: true });
      if (passwordError) setError("password", { message: passwordError }, { shouldFocus: !emailError });
      if (!emailError && !passwordError) {
        setError("root", { message: problem.detail || problem.title || "Giriş yapılamadı." });
      }
    }
  }

  

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="grid gap-5">
      <TextField id="email" label="E-posta" type="email" autoComplete="username"
        required error={errors.email?.message} {...register("email")} />
      <TextField id="password" label="Parola" type="password" autoComplete="current-password"
        required error={errors.password?.message} {...register("password")} />
      {errors.root?.message && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
      <Button
        type="submit"
        disabled={isSubmitting || isRedirecting}
        aria-busy={isSubmitting || isRedirecting}
      >
        {isSubmitting || isRedirecting ? "Giriş yapılıyor…" : "Giriş yap"}
      </Button>
    </form>
  );
}
