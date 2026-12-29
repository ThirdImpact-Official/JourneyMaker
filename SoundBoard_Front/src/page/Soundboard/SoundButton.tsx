import type { Sound } from "../../data/sounds";

interface SoundButtonProps {
  sound: Sound;
  isActive: boolean;
  onPlay: (sound: Sound) => void;
}

const SoundButton = ({
  sound,
  isActive,
  onPlay,
}: SoundButtonProps) => {
  return (
    <button
      type="button"
      onClick={() => onPlay(sound)}
      aria-label={`Play ${sound.name}`}
      className={`
        relative flex aspect-square min-h-28
        flex-col items-center justify-center gap-3
        border-2 p-3
        transition-all duration-150
        hover:brightness-110
        active:scale-95
        ${
          isActive
            ? "ring-2 ring-white ring-offset-2 ring-offset-black"
            : ""
        }
      `}
      style={{
        backgroundColor: sound.color,
        borderColor: isActive ? "#fff" : "#111",
        color: "#111",
      }}
    >
      {isActive && (
        <span className="absolute right-2 top-2 h-2 w-2 rounded-full bg-white" />
      )}

      <span className="text-4xl">
        {sound.icon}
      </span>

      <span className="text-center text-xs font-black uppercase leading-tight">
        {sound.name}
      </span>
    </button>
  );
};

export default SoundButton;