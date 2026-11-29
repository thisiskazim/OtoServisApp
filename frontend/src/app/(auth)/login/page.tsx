import Link from "next/link";
import { LoginForm } from "@/features/auth/login/login-form";

export default async function LoginPage({
  searchParams,
}: {
  searchParams: Promise<{ registered?: string | string[] }>;
}) {
  const { registered } = await searchParams;

  return (
    <section aria-labelledby="login-title" className="grid gap-6">
      <h1 id="login-title" className="text-2xl font-semibold tracking-tight">
        Giriş yap
      </h1>
      {registered === "1" && (
        <p role="status" className="rounded-md bg-secondary p-3 text-sm text-secondary-foreground">
          Servis hesabınız oluşturuldu. E-posta adresiniz ve parolanızla giriş yapabilirsiniz.
        </p>
      )}
      <LoginForm />
      <Link href="/register" className="justify-self-start text-sm text-primary underline">
        Yeni servis hesabı oluştur
      </Link>
    </section>
  );
}
