import { EvaShell } from "../../../components/evangelion/shell";

const HeroSection = () => {
  return (
    <EvaShell theme="original">
      <section
        aria-labelledby="hero-title"
        className="
          relative isolate flex min-h-[85vh]
          items-center justify-center overflow-hidden
          bg-[#090b0e] px-6 py-20 text-[#f5f0e8]
          md:px-12 lg:px-20
        "
      >
        {/* Background grid */}
        <div
          aria-hidden="true"
          className="
            pointer-events-none absolute inset-0
            bg-[linear-gradient(rgba(255,152,48,0.05)_1px,transparent_1px),linear-gradient(90deg,rgba(255,152,48,0.05)_1px,transparent_1px)]
            bg-[size:48px_48px]
          "
        />

        {/* Background glow */}
        <div
          aria-hidden="true"
          className="
            pointer-events-none absolute
            -right-32 top-10 h-[500px] w-[500px]
            rounded-full bg-orange-500/10 blur-[120px]
          "
        />

        {/* Background label */}
        <div
          aria-hidden="true"
          className="
            pointer-events-none absolute
            bottom-0 right-0
            text-[clamp(7rem,25vw,25rem)]
            font-black leading-none tracking-tighter
            text-orange-500/[0.04]
          "
        >
          EVA
        </div>

        {/* Main content */}
        <div className="relative z-10 mx-auto w-full max-w-6xl">

          {/* System status */}
          <div
            className="
              mb-10 inline-flex items-center gap-3
              border border-orange-500/40
              bg-orange-500/5 px-4 py-2
              font-mono text-xs tracking-[0.2em]
              text-orange-400
            "
          >
            <span
              className="
                h-2 w-2 rounded-full
                bg-orange-400 shadow-[0_0_12px_#fb923c]
                animate-pulse
              "
            />
            SYSTEM ONLINE // 001
          </div>

          {/* Eyebrow */}
          <p
            className="
              mb-5 font-mono text-xs
              uppercase tracking-[0.3em]
              text-orange-400 md:text-sm
            "
          >
            NERV // AUDIO CONTROL SYSTEM
          </p>

          {/* Title */}
          <h1
            id="hero-title"
            className="
              max-w-5xl
              text-[clamp(3.5rem,10vw,9rem)]
              font-black uppercase
              leading-[0.85] tracking-[-0.04em]
            "
            style={{
              fontFamily: "var(--eva-display)",
            }}
          >
            CONTROL
            <span className="block text-orange-400">
              YOUR SOUND.
            </span>
          </h1>

          {/* Description */}
          <p
            className="
              mt-10 max-w-xl
              text-base leading-relaxed
              text-zinc-400 md:text-lg
            "
          >
            Your ultimate audio command center.
            Trigger sound effects, manage your soundboard,
            and take full control of your audio experience.
          </p>

          {/* Buttons */}
          <div className="flex-1 justify-center  mt-10 flex flex-col gap-4 sm:flex-row">

            <a
              href="/soundboard"
              className="
                group inline-flex min-h-14 items-center
                justify-between gap-8
                bg-orange-400 px-7 py-4
                font-mono text-sm font-bold
                tracking-wider text-black
                transition-all duration-200
                hover:-translate-y-1 hover:bg-orange-300
                hover:shadow-[0_0_30px_rgba(251,146,60,0.3)]
                focus-visible:outline-2
                focus-visible:outline-offset-4
                focus-visible:outline-orange-400
              "
            >
              INITIALIZE SOUNDBOARD

              <span className="transition-transform group-hover:translate-x-1">
                ↗
              </span>
            </a>

            <a
              href="#how-it-works"
              className="
                group inline-flex min-h-14 items-center
                justify-between gap-8
                border border-orange-500/50
                bg-orange-500/5 px-7 py-4
                font-mono text-sm font-bold
                tracking-wider text-orange-400
                transition-all duration-200
                hover:border-orange-400
                hover:bg-orange-500/15
                focus-visible:outline-2
                focus-visible:outline-offset-4
                focus-visible:outline-orange-400
              "
            >
              VIEW PROTOCOL

              <span className="transition-transform group-hover:translate-x-1">
                →
              </span>
            </a>

          </div>

          {/* Footer */}
          <div
            className="
              mt-20 flex flex-col gap-3
              border-t border-orange-500/20 pt-5
              font-mono text-[10px]
              uppercase tracking-[0.15em]
              text-zinc-500
              sm:flex-row sm:justify-between
            "
          >
            <span>SYS.STATUS: OPERATIONAL</span>
            <span>AUDIO SYSTEM // READY</span>
            <span>SOUL SYNC // ACTIVE</span>
          </div>

        </div>
      </section>
    </EvaShell>
  );
};

export default HeroSection;