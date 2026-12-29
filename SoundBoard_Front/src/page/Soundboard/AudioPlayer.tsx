import type { Sound } from "../../data/sounds";

interface AudioPlayerProps {
  currentSound: Sound | null;
  isPlaying: boolean;
}

const AudioPlayer = ({
  currentSound,
  isPlaying,
}: AudioPlayerProps) => {
  return (
    <div className="flex min-w-0 items-center gap-3">
      <div
        className={`h-3 w-3 shrink-0 rounded-full ${
          isPlaying ? "bg-green-400" : "bg-red-500"
        }`}
      />

      <div className="min-w-0">
        <p className="text-xs uppercase tracking-widest text-[var(--eu-accent)]">
          AUDIO SYSTEM
        </p>

        <p className="truncate text-sm font-bold text-[var(--eu-ink)]">
          {currentSound?.name ?? "NO AUDIO SELECTED"}
        </p>
      </div>
    </div>
  );
};

export default AudioPlayer;