import {
  FileText,
  Layers,
  Lock,
  MessageSquareText,
  Sparkles,
  Zap
} from "lucide-react";
import { Reveal } from "./Reveal";

const features = [
  {
    icon: MessageSquareText,
    title: "Streaming local chat",
    body: "Token-by-token responses from any Ollama model — gemma3, llama3, mistral and more. Switch models in a click.",
    accent: "from-cortex to-cortex-glow"
  },
  {
    icon: FileText,
    title: "Chat with your documents",
    body: "Drag in a PDF and Cortex ingests, chunks, and embeds it locally. Ask questions, get answers grounded in your files.",
    accent: "from-cortex-cyan to-sky-500"
  },
  {
    icon: Lock,
    title: "Truly private by design",
    body: "Everything runs on your hardware. No accounts, no telemetry, no network calls. Your conversations stay yours.",
    accent: "from-emerald-400 to-teal-500"
  },
  {
    icon: Layers,
    title: "In-memory vector store",
    body: "Cosine-similarity retrieval with zero external databases. RAG that just works, right out of the box.",
    accent: "from-fuchsia-500 to-cortex"
  },
  {
    icon: Sparkles,
    title: "Fluent Mica design",
    body: "A native WinUI 3 experience with Mica material, custom title bar, and a conversation sidebar that feels like home.",
    accent: "from-amber-400 to-orange-500"
  },
  {
    icon: Zap,
    title: "Built for speed",
    body: "MVVM architecture, full dependency injection, and async streaming keep the UI buttery even under load.",
    accent: "from-rose-400 to-pink-500"
  }
];

export function Features() {
  return (
    <section id="features" className="relative py-28">
      <div className="bg-grid absolute inset-0 -z-10" />
      <div className="container-x">
        <Reveal className="max-w-2xl">
          <span className="text-sm font-semibold uppercase tracking-[0.2em] text-cortex-light">
            Capabilities
          </span>
          <h2 className="mt-4 font-display text-4xl font-bold tracking-tight sm:text-5xl">
            Everything a great assistant needs.
            <span className="text-white/50"> Nothing it shouldn&apos;t.</span>
          </h2>
        </Reveal>

        <div className="mt-16 grid gap-6 md:grid-cols-2 lg:grid-cols-3">
          {features.map((f, i) => (
            <Reveal key={f.title} delay={(i % 3) * 0.1}>
              <div className="glass card-hover group h-full rounded-3xl p-7">
                <div
                  className={`flex h-12 w-12 items-center justify-center rounded-2xl bg-gradient-to-br ${f.accent} shadow-lg`}
                >
                  <f.icon className="h-6 w-6 text-white" />
                </div>
                <h3 className="mt-5 font-display text-xl font-semibold">
                  {f.title}
                </h3>
                <p className="mt-3 text-sm leading-relaxed text-white/60">
                  {f.body}
                </p>
              </div>
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  );
}
