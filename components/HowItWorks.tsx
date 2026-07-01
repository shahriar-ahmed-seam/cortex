import { Reveal } from "./Reveal";

const steps = [
  {
    n: "01",
    title: "Install Ollama",
    body: "Grab Ollama and pull a model — gemma3:4b for chat and nomic-embed-text for document search. One command each."
  },
  {
    n: "02",
    title: "Launch Cortex",
    body: "Open the native Windows app. Cortex auto-detects your local Ollama endpoint and lists every model you have."
  },
  {
    n: "03",
    title: "Chat & drop files",
    body: "Start a conversation, or drag a PDF into the window to ask questions grounded in your own documents."
  },
  {
    n: "04",
    title: "Stay in control",
    body: "Tune temperature, context window, and models in Settings. Nothing ever leaves your machine."
  }
];

export function HowItWorks() {
  return (
    <section id="how" className="relative py-28">
      <div className="container-x">
        <Reveal className="max-w-2xl">
          <span className="text-sm font-semibold uppercase tracking-[0.2em] text-cortex-light">
            How it works
          </span>
          <h2 className="mt-4 font-display text-4xl font-bold tracking-tight sm:text-5xl">
            From download to first answer in minutes.
          </h2>
        </Reveal>

        <div className="mt-16 grid gap-px overflow-hidden rounded-3xl border border-white/10 bg-white/5 md:grid-cols-2 lg:grid-cols-4">
          {steps.map((s, i) => (
            <Reveal
              key={s.n}
              delay={i * 0.1}
              className="group bg-ink-900/60 p-8 transition-colors hover:bg-ink-800/60"
            >
              <div className="font-display text-5xl font-bold text-white/10 transition-colors group-hover:text-cortex/40">
                {s.n}
              </div>
              <h3 className="mt-4 font-display text-lg font-semibold">
                {s.title}
              </h3>
              <p className="mt-2 text-sm leading-relaxed text-white/55">
                {s.body}
              </p>
            </Reveal>
          ))}
        </div>
      </div>
    </section>
  );
}
