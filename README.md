<div align="center">

# 🧠 Cortex

### Private AI that never leaves your machine

A native **Windows 11** AI assistant powered by local LLMs via **Ollama**. Chat, reason, and search your own documents — with **zero data** leaving your device.

[![Next.js](https://img.shields.io/badge/Next.js-14-black?logo=next.js)](https://nextjs.org)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind-3-38bdf8?logo=tailwindcss&logoColor=white)](https://tailwindcss.com)
[![Framer Motion](https://img.shields.io/badge/Framer_Motion-11-ff4d8d?logo=framer)](https://www.framer.com/motion/)
[![License: MIT](https://img.shields.io/badge/License-MIT-a78bfa.svg)](LICENSE)
[![Deploy](https://img.shields.io/badge/Deploy-Vercel-000?logo=vercel)](https://vercel.com)

**[🌐 Live Site](https://cortex-ai.vercel.app)** · **[📦 Product Source](./product)**

</div>

---

## Overview

This repository contains the **official product website** for Cortex — a cinematic, production-grade landing experience built with Next.js 14, Tailwind CSS and Framer Motion — alongside the **Cortex desktop application source** (WinUI 3 / .NET 8) in [`/product`](./product).

Cortex is a privacy-first AI assistant. Everything — chat, reasoning, and document retrieval (RAG) — runs locally on your hardware through Ollama. No cloud. No telemetry. No accounts.

## ✨ Website highlights

- **Cinematic 4K hero** with layered depth, ambient glow orbs and a film-grain overlay
- **Scroll-choreographed reveals** powered by Framer Motion
- **Glassmorphic UI** with a live product mockup
- Fully **responsive**, accessible, and SEO-ready (Open Graph + Twitter cards)
- Zero runtime secrets — imagery served from the Unsplash CDN

## 🖥️ The Cortex app (in `/product`)

| Capability | Detail |
|---|---|
| **Local chat** | Streaming responses from any Ollama model (gemma3, llama3, mistral…) |
| **Document RAG** | Drag in a PDF — chunked, embedded, and searched entirely on-device |
| **Vector store** | In-memory cosine-similarity retrieval, no external database |
| **Design** | Native WinUI 3 with Mica material and a Fluent conversation shell |
| **Architecture** | MVVM + full dependency injection |

## 🚀 Run the website locally

```bash
npm install
npm run dev
# → http://localhost:3000
```

Build for production:

```bash
npm run build && npm start
```

## 🧱 Tech stack

| Layer | Technology |
|---|---|
| Framework | Next.js 14 (App Router) |
| Styling | Tailwind CSS 3 |
| Animation | Framer Motion 11 |
| Icons | Lucide |
| Hosting | Vercel |

## 📂 Structure

```
cortex/
├── app/               # Next.js App Router (layout, page, styles)
├── components/        # Hero, Features, Showcase, Privacy, Download…
├── product/           # Cortex desktop app source (WinUI 3 / .NET 8)
├── public/            # Static assets
└── README.md
```

## 🔌 Running the desktop app

See [`product/README.md`](./product/README.md). In short:

```powershell
ollama pull gemma3:4b
ollama pull nomic-embed-text
ollama serve
# then build & run the WinUI 3 project in /product
```

## 📸 Imagery & credits

Hero and section photography is provided by [Unsplash](https://unsplash.com) and served via their CDN. Photographers are credited on their respective Unsplash pages.

## 📜 License

[MIT](LICENSE) © Cortex
