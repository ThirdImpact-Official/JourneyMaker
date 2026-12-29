import {
  PlayArrow,
  Pause,
  Stop,
  Repeat,
  VolumeUp,
} from "@mui/icons-material";

import type { Sound } from "../../data/sounds";
import AudioPlayer from "./AudioPlayer";

interface SoundToolbarProps {
  currentSound: Sound | null;
  isPlaying: boolean;
  volume: number;
  loop: boolean;
  onPause: () => void;
  onResume: () => void;
  onStop: () => void;
  onVolumeChange: (volume: number) => void;
  onLoopChange: (loop: boolean) => void;
}

const SoundToolbar = ({
  currentSound,
  isPlaying,
  volume,
  loop,
  onPause,
  onResume,
  onStop,
  onVolumeChange,
  onLoopChange,
}: SoundToolbarProps) => {
  return (
    <div className="flex flex-wrap items-center justify-between gap-4 bg-[var(--eu-surface)] p-4">

      <AudioPlayer
        currentSound={currentSound}
        isPlaying={isPlaying}
      />

      <div className="flex items-center gap-2">
        <button
          type="button"
          className="eu-btn"
          data-variant="primary"
          onClick={isPlaying ? onPause : onResume}
          disabled={!currentSound}
          aria-label={isPlaying ? "Pause" : "Play"}
        >
          {isPlaying ? <Pause /> : <PlayArrow />}
        </button>

        <button
          type="button"
          className="eu-btn"
          data-variant="emergency"
          onClick={onStop}
          disabled={!currentSound}
          aria-label="Stop"
        >
          <Stop />
        </button>

        <button
          type="button"
          className="eu-btn"
          data-variant={loop ? "nominal" : "secondary"}
          onClick={() => onLoopChange(!loop)}
          aria-label="Toggle loop"
          aria-pressed={loop}
        >
          <Repeat />
        </button>
      </div>

      <div className="flex items-center gap-3">
        <VolumeUp className="text-[var(--eu-accent)]" />

        <input
          type="range"
          min="0"
          max="1"
          step="0.01"
          value={volume}
          onChange={(event) =>
            onVolumeChange(Number(event.target.value))
          }
          aria-label="Master volume"
          className="w-32 accent-orange-500"
        />

        <span className="w-12 text-right font-mono text-sm">
          {Math.round(volume * 100)}%
        </span>
      </div>

    </div>
  );
};

export default SoundToolbar;