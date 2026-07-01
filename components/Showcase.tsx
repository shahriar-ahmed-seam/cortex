import { Brain, Paperclip, Send } from "lucide-react";
import { Reveal } from "./Reveal";

export function Showcase() {
  return (
    <section className="relative py-16">
      <div className="glow-orb left-1/4 top-10 h-[360px] w-[360px] bg-cortex/30" />
      <div className="container-x">
        <Reveal>
          <div className="relative mx-auto max-w-5xl overflow-hidden rounded-3xl border border-white/10 bg-ink-900/70 shadow-[0_40px_120px_-30px_rgba(124,92,255,0.5)]">
            {/* Title bar */}
            <div className="flex items-center gap-2 border-b border-white/5 px-5 py-3.5">
              <span className="h-3 w-3 rounded-full bg-red-400/80" />
              <span className="h-3 w-3 rounded-full bg-amber-400/80" />
              <span className="h-3 w-3 rounded-full bg-emerald-400/80" />
              <span className="ml-3 text-xs text-white/40">Cortex — Local Assistant</span>
              <span className="ml-auto inline-flex items-center gap-1.5 rounded-full bg-emerald-500/10 px-2.5 py-1 text-[11px] font-medium text-emerald-300">
                <span className="h-1.5 w-1.5 rounded-full bg-emerald-400 animate-pulse-slow" />
                gemma3:4b · offline
              </span>
            </div>

            <div className="grid md:grid-cols-[220px_1fr]">
              {/* Sidebar */}
              <div className="hidden border-r border-white/5 p-4 md:block">
                <div className="rounded-xl bg-gradient-to-r from-cortex/20 to-transparent px-3 py-2.5 text-sm text-white/90">
                  Quarterly report Q&amp;A
                </div>
                <div className="mt-1 px-3 py-2.5 text-sm text-white/45">
                  Refactor plan
                </div>
                <div className="px-3 py-2.5 text-sm text-white/45">
                  Trip itinerary
                </div>
                <div className="px-3 py-2.5 text-sm text-white/45">
                  Research notes
                </div>
              </div>

              {/* Chat */}
              <div className="p-6">
                <div className="flex justify-end">
                  <div className="max-w-[80%] rounded-2xl rounded-br-sm bg-gradient-to-r from-cortex to-cortex-glow px-4 py-3 text-sm text-white shadow-lg">
                    Summarize the attached PDF and list the three biggest risks.
                  </div>
                </div>

                <div className="mt-5 flex gap-3">
                  <span className="mt-0.5 flex h-8 w-8 flex-none items-center justify-center rounded-lg bg-white/5">
                    <Brain className="h-4 w-4 text-cortex-light" />
                  </span>
                  <div className="max-w-[85%] rounded-2xl rounded-bl-sm bg-white/5 px-4 py-3 text-sm leading-relaxed text-white/85">
                    Here&apos;s a grounded summary from your document. The three
                    biggest risks are supply-chain concentration, FX exposure in
                    Q4, and a widening churn gap in the SMB segment.
                    <span className="mt-2 block text-xs text-white/40">
                      Cited from pages 4, 11 and 18 · retrieved locally
                    </span>
                  </div>
                </div>

                {/* Input */}
                <div className="mt-6 flex items-center gap-3 rounded-2xl border border-white/10 bg-ink-800/60 px-4 py-3">
                  <Paperclip className="h-4 w-4 text-white/40" />
                  <span className="flex-1 text-sm text-white/40">
                    Ask anything, or drop a file…
                  </span>
                  <button className="flex h-8 w-8 items-center justify-center rounded-lg bg-gradient-to-br from-cortex to-cortex-cyan">
                    <Send className="h-4 w-4 text-white" />
                  </button>
                </div>
              </div>
            </div>
          </div>
        </Reveal>
      </div>
    </section>
  );
}
