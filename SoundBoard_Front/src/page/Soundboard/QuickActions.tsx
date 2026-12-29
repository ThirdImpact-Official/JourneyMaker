import type { Sound } from "../../data/sounds";

interface QuickActionsProps {
  sounds: Sound[];
  onPlay: (sound: Sound) => void;
}

const QuickActions = ({
  sounds,
  onPlay,
}: QuickActionsProps) => {
  const quickSounds = sounds.filter((sound) =>
    ["Announcements", "Effects"].includes(sound.category)
  );

  return (
    <section className="bg-[var(--eu-bg)] p-3">
      <div className="mb-3 flex items-center justify-between">
        <h2 className="text-xs font-bold uppercase tracking-widest text-[var(--eu-accent)]">
          QUICK ACTIONS
        </h2>

        <span className="text-xs text-[var(--eu-muted)]">
          DIRECT ACCESS
        </span>
      </div>

      <div className="flex gap-2 overflow-x-auto pb-2">
        {quickSounds.map((sound) => (
          <button
            key={sound.id}
            type="button"
            onClick={() => onPlay(sound)}
            className="flex min-h-24 min-w-32 flex-col items-center justify-center gap-2 border-2 p-3 text-center transition-transform hover:scale-[1.03] active:scale-95"
            style={{
              backgroundColor: sound.color,
              borderColor: "var(--eu-border)",
              color: "#111",
            }}
          >
            <span className="text-3xl">
              {sound.icon}
            </span>

            <span className="text-xs font-bold uppercase">
              {sound.name}
            </span>
          </button>
        ))}
      </div>
    </section>
  );
};

export default QuickActions;