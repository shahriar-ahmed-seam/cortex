import { ArrowRight, Github, Terminal } from "lucide-react";
import { Reveal } from "./Reveal";

export function Download() {
  return (
    <section id="download" className="relative py-28">
      <div className="container-x">
        <Reveal>
          <div className="relative overflow-hidden rounded-[2.5rem] border border-white/10 bg-gradient-to-br from-ink-800 to-ink-950 p-10 text-center sm:p-16">
            <div className="glow-orb left-1/3 top-0 h-[300px] w-[300px] bg-cortex/40" />
            <div className="glow-orb right-1/4 bottom-0 h-[260px] w-[260px] bg-cortex-cyan/30" />

            <h2 className="relative font-display text-4xl font-bold tracking-tight sm:text-5xl">
              Bring AI home.
            </h2>
            <p className="relative mx-auto mt-5 max-w-xl text-lg text-white/60">
              Free and open source. Requires Windows 10/11 and Ollama. Set up
              takes about five minutes.
            </p>

            <div className="relative mx-auto mt-8 max-w-xl rounded-2xl border border-white/10 bg-black/40 p-4 text-left font-mono text-sm">
              <div className="mb-2 flex items-center gap-2 text-white/40">
                <Terminal className="h-4 w-4" /> PowerShell
              </div>
              <code className="block text-cortex-cyan">
                ollama pull gemma3:4b
              </code>
              <code className="block text-cortex-cyan">
                ollama pull nomic-embed-text
              </code>
            </div>

            <div className="relative mt-9 flex flex-wrap items-center justify-center gap-4">
              <a
                href="https://github.com/shahriar-ahmed-seam/cortex/releases"
                className="btn-primary"
              >
                Download for Windows <ArrowRight className="h-4 w-4" />
              </a>
              <a
                href="https://github.com/shahriar-ahmed-seam/cortex"
                className="btn-ghost"
              >
                <Github className="h-4 w-4" /> View source
              </a>
            </div>
          </div>
        </Reveal>
      </div>
    </section>
  );
}
