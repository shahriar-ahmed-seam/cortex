import type { Metadata, Viewport } from "next";
import { Inter, Sora } from "next/font/google";
import "./globals.css";

const inter = Inter({
  subsets: ["latin"],
  variable: "--font-sans",
  display: "swap"
});

const sora = Sora({
  subsets: ["latin"],
  variable: "--font-display",
  display: "swap"
});

const siteUrl = "https://cortex-ai.vercel.app";

export const metadata: Metadata = {
  metadataBase: new URL(siteUrl),
  title: {
    default: "Cortex — Private AI That Never Leaves Your Machine",
    template: "%s · Cortex"
  },
  description:
    "Cortex is a native Windows 11 AI assistant powered by local LLMs. Chat, reason, and search your documents with zero data leaving your device. 100% offline, 100% yours.",
  keywords: [
    "local AI",
    "offline AI assistant",
    "Ollama",
    "private LLM",
    "Windows AI",
    "RAG",
    "on-device AI",
    "Cortex"
  ],
  authors: [{ name: "Cortex" }],
  openGraph: {
    title: "Cortex — Private AI That Never Leaves Your Machine",
    description:
      "A native Windows 11 AI assistant powered by local models. Your data never leaves your device.",
    url: siteUrl,
    siteName: "Cortex",
    type: "website"
  },
  twitter: {
    card: "summary_large_image",
    title: "Cortex — Private AI That Never Leaves Your Machine",
    description:
      "A native Windows 11 AI assistant powered by local models. Your data never leaves your device."
  }
};

export const viewport: Viewport = {
  themeColor: "#05060a"
};

export default function RootLayout({
  children
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en" className={`${inter.variable} ${sora.variable}`}>
      <body className="font-sans antialiased">
        <div className="noise" aria-hidden />
        {children}
      </body>
    </html>
  );
}
