import Link from "next/link";
import Image from "next/image";
import { LoginForm } from "@/features/auth/login/login-form";
import workshopImage from "@/img/oto-servis-atolye.webp";

export default async function LoginPage({
  searchParams,
}: {
  searchParams: Promise<{ registered?: string | string[] }>;
}) {
  const { registered } = await searchParams;

  return (
    <div className="min-h-svh bg-[#FAF5EF] text-[#242424] lg:h-svh lg:overflow-hidden">
      <div className="grid min-h-svh lg:h-svh lg:min-h-0 lg:grid-cols-[minmax(0,1.05fr)_minmax(28rem,0.95fr)]">
        <section className="flex min-h-svh flex-col px-6 py-7 sm:px-10 sm:py-9 lg:h-svh lg:min-h-0 lg:px-[clamp(3rem,6vw,7rem)] lg:py-6">
          <div className="flex items-center gap-3" aria-label="Oto Servis">
            <span className="grid size-10 place-items-center rounded-[0.65rem] bg-[#2A2A29] shadow-sm">
              <svg aria-hidden="true" viewBox="0 0 32 32" className="size-6 fill-none stroke-[#F2A10C] stroke-[4]">
                <path d="M10 4h12l6 6v12l-6 6H10l-6-6V10z" />
              </svg>
            </span>
            <span className="text-xl font-semibold tracking-[-0.03em]">Oto Servis</span>
          </div>

          <div className="flex flex-1 items-center py-10 sm:py-12 lg:min-h-0 lg:py-6">
            <section aria-labelledby="login-title" className="mx-auto grid w-full max-w-md gap-6 lg:mx-0">
              <header className="grid gap-2">
                <h1 id="login-title" className="text-3xl font-semibold tracking-[-0.035em]">
                  Servis paneline giriş
                </h1>
                <p className="text-base text-[#242424]/65">
                  Devam etmek için hesabınıza giriş yapın.
                </p>
              </header>

              {registered === "1" && (
                <p role="status" className="rounded-lg border border-[#F2A10C]/35 bg-[#F2A10C]/10 p-3 text-sm">
                  Servis hesabınız oluşturuldu. E-posta adresiniz ve parolanızla giriş yapabilirsiniz.
                </p>
              )}

              <LoginForm />

              <p className="text-center text-sm text-[#242424]/70">
                Henüz hesabınız yok mu?{" "}
                <Link href="/register" className="font-semibold text-[#242424] underline decoration-[#F2A10C] decoration-2 underline-offset-4">
                  Servis hesabı oluşturun
                </Link>
              </p>
            </section>
          </div>
        </section>

        <aside className="hidden h-svh p-4 pl-0 lg:block" aria-label="Oto servis atölyesi">
          <div className="relative h-full min-h-0 overflow-hidden rounded-[1.5rem] bg-[#2A2A29]">
            <Image
              src={workshopImage}
              alt="Araç bakımının yapıldığı modern oto servis atölyesi"
              fill
              preload
              sizes="(min-width: 1024px) 48vw, 0px"
              className="object-cover"
            />
            <div className="absolute inset-0 bg-gradient-to-t from-black/75 via-black/5 to-transparent" />
            <div className="absolute inset-x-0 bottom-0 p-8 text-white xl:p-10">
              <span className="mb-4 block h-1 w-10 rounded-full bg-[#F2A10C]" />
              <p className="max-w-md text-3xl font-semibold leading-[1.08] tracking-[-0.03em]">
                Servis işlerinizi<br />tek yerden yönetin.
              </p>
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}
