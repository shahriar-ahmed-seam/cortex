import { Reveal } from "./Reveal";

const stats = [
  { value: "0", label: "Bytes sent to the cloud" },
  { value: "100%", label: "On-device inference" },
  { value: "<50ms", label: "First-token latency*" },
  { value: "MIT", label: "Open source license" }
];

export function Stats() {
  return (
    <section className="relative border-y border-white/5 bg-ink-900/40">
      <div className="container-x grid grid-cols-2 gap-8 py-12 md:grid-cols-4">
        {stats.map((s, i) => (
          <Reveal key={s.label} delay={i * 0.08} className="text-center">
            <div className="font-display text-4xl font-bold gradient-text">
              {s.value}
            </div>
            <div className="mt-2 text-sm text-white/55">{s.label}</div>
          </Reveal>
        ))}
      </div>
    </section>
  );
}
