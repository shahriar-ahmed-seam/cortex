import Image from "next/image";
import { Check } from "lucide-react";
import { Reveal } from "./Reveal";

const points = [
  "No cloud inference — models run on your CPU/GPU",
  "No accounts, no sign-in, no tracking pixels",
  "Documents are embedded and stored in local memory only",
  "Fully open source — audit every line yourself"
];

const PRIVACY_IMG =
  "https://images.unsplash.com/photo-1590859808308-3d2d9c515b1a?q=85&w=1600&auto=format&fit=crop";

export function Privacy() {
  return (
    <section id="privacy" className="relative py-28">
      <div className="container-x grid items-center gap-14 lg:grid-cols-2">
        <Reveal>
          <div className="relative aspect-[4/3] overflow-hidden rounded-3xl border border-white/10">
            <Image
              src={PRIVACY_IMG}
              alt="Secure abstract visualization"
              fill
              sizes="(max-width: 1024px) 100vw, 50vw"
              className="object-cover"
            />
            <div className="absolute inset-0 bg-gradient-to-tr from-ink-950/80 via-transparent to-cortex/20" />
          </div>
        </Reveal>

        <Reveal delay={0.15}>
          <span className="text-sm font-semibold uppercase tracking-[0.2em] text-cortex-light">
            Privacy first
          </span>
          <h2 className="mt-4 font-display text-4xl font-bold tracking-tight sm:text-5xl">
            Your data doesn&apos;t need a passport.
          </h2>
          <p className="mt-5 text-lg leading-relaxed text-white/60">
            Most AI assistants ship your most sensitive thoughts and files to
            someone else&apos;s servers. Cortex flips that. Every token, every
            embedding, every document stays on the device in your hands.
          </p>

          <ul className="mt-8 space-y-4">
            {points.map((p) => (
              <li key={p} className="flex items-start gap-3">
                <span className="mt-0.5 flex h-6 w-6 flex-none items-center justify-center rounded-full bg-cortex/20">
                  <Check className="h-3.5 w-3.5 text-cortex-light" />
                </span>
                <span className="text-white/75">{p}</span>
              </li>
            ))}
          </ul>
        </Reveal>
      </div>
    </section>
  );
}
