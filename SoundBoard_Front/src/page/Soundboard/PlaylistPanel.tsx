import {
  PlayArrow,
  GraphicEq,
} from "@mui/icons-material";

import type { Sound } from "../../data/sounds";

interface PlaylistPanelProps {
  sounds: Sound[];
  currentSound: Sound | null;
  isPlaying: boolean;
  onPlay: (sound: Sound) => void;
}

const PlaylistPanel = ({
  sounds,
  currentSound,
  isPlaying,
  onPlay,
}: PlaylistPanelProps) => {
  return (
    <div className="flex h-full flex-col bg-[var(--eu-surface)]">

      <div className="border-b border-[var(--eu-border)] p-4">
        <p className="text-xs text-[var(--eu-accent)]">
          AUDIO DATABASE // 01
        </p>

        <h2 className="text-xl font-bold uppercase">
          Playlist
        </h2>
      </div>

      <div className="flex-1 space-y-2 overflow-y-auto p-3">
        {sounds.map((sound) => {
          const active = currentSound?.id === sound.id;

          return (
            <button
              key={sound.id}
              type="button"
              onClick={() => onPlay(sound)}
              className={`
                flex w-full items-center gap-3
                border p-3 text-left transition-colors
                ${
                  active
                    ? "border-[var(--eu-accent)] bg-[var(--eu-surface-2)]"
                    : "border-[var(--eu-border-soft)] hover:border-[var(--eu-accent)]"
                }
              `}
            >
              <span className="text-2xl">
                {sound.icon}
              </span>

              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-bold">
                  {sound.name}
                </p>

                <p className="text-xs text-[var(--eu-muted)]">
                  {sound.category}
                </p>
              </div>

              {active && isPlaying ? (
                <GraphicEq className="text-green-400" />
              ) : (
                <PlayArrow className="text-[var(--eu-accent)]" />
              )}
            </button>
          );
        })}
      </div>

    </div>
  );
};

export default PlaylistPanel;