import type { Metadata } from "next";
import "@fontsource-variable/estedad";
import "./globals.css";
import Providers from "@/Components/Providers";

export const metadata: Metadata = {
  title: "SweetShop | قنادی",
  description: "تجربه‌ای شیرین از طعم‌های خاص",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="fa" dir="rtl" className="h-full antialiased">
      <body className="min-h-full flex flex-col font-sans">
        <Providers>{children}</Providers>
      </body>
    </html>
  );
}
