import type { Sound } from "../../data/sounds";
import SoundButton from "./soundbutton";

interface SoundGridProps {
  sounds: Sound[];
  currentSound: Sound | null;
  isPlaying: boolean;
  onPlay: (sound: Sound) => void;
}

const SoundGrid = ({
  sounds,
  currentSound,
  isPlaying,
  onPlay,
}: SoundGridProps) => {
  return (
    <section>
      <div className="mb-4 flex items-center justify-between">
        <h2 className="text-sm font-bold uppercase tracking-widest text-[var(--eu-accent)]">
          SOUND LIBRARY
        </h2>

        <span className="text-xs text-[var(--eu-muted)]">
          {sounds.length} SOUNDS AVAILABLE
        </span>
      </div>

      {sounds.length === 0 ? (
        <p className="p-6 text-center text-[var(--eu-muted)]">
          No sounds found in this category.
        </p>
      ) : (
        <div
          className="
            grid grid-cols-2 gap-2
            sm:grid-cols-3
            lg:grid-cols-4
            xl:grid-cols-5
            2xl:grid-cols-6
          "
        >
          {sounds.map((sound) => (
            <SoundButton
              key={sound.id}
              sound={sound}
              isActive={
                isPlaying && currentSound?.id === sound.id
              }
              onPlay={onPlay}
            />
          ))}
        </div>
      )}
    </section>
  );
};

export default SoundGrid;