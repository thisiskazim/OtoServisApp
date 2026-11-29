# OtoServisApp frontend

Next.js App Router, React, TypeScript, Tailwind CSS ve shadcn/ui kullanılır.
Node.js 22 ile frontend klasöründe `npm ci` çalıştırın. IIS Express ile geliştirmede
`.env.example` dosyasını `.env.local` olarak kopyalayın. Kestrel'in http profili için
`NEXT_PUBLIC_API_BASE_URL=http://localhost:5080/api/v1` kullanın.

`npm run dev` ile kayıt ekranı http://localhost:5173/register adresinde açılır.
`npm run build` üretim derlemesini oluşturur. API adresi derleme sırasında belirlenir.
Değişken ayarlanmazsa istekler aynı origin üzerindeki `/api/v1` yoluna gider.

Rotalar ve yerleşimler `src/app`, kayıt akışı `src/features/auth/register`,
ortak form alanları `src/components/forms`, shadcn bileşenleri `src/components/ui`
altındadır. Tema değerleri `src/theme/tokens.css` dosyasından yönetilir.
