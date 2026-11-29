// app/(auth)/register/page.tsx
import { RegisterForm } from "@/features/auth/register/register-form";

export default function RegisterPage() {
  return (
    <section aria-labelledby="register-title" className="grid gap-6">
      <header className="grid gap-2">
        <h1 id="register-title" className="text-2xl font-semibold tracking-tight">
          Servis hesabı oluştur
        </h1>
        <p className="text-sm text-muted-foreground">
          Hesabınızı oluşturduğunuzda 30 günlük deneme süreniz başlar.
        </p>
      </header>

      <RegisterForm />
    </section>
  );
}
