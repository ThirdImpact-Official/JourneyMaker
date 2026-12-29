import { useMemo, useState } from "react";

import CategoryBar from "./CategoryBar";
import PlaylistPanel from "./PlaylistPanel";
import QuickActions from "./QuickActions";
import SoundToolbar from "./SoundToolBar";
import SoundGrid from "./Soundgrid";

import { sounds, categories } from "../../data/sounds";
import { useSoundboard } from "../../hook/useSoundboard";

const Soundboard = () => {
  // Selected sound category
  const [selectedCategory, setSelectedCategory] = useState("All");

  // Audio management
  const {
    currentSound,
    isPlaying,
    volume,
    setVolume,
    loop,
    setLoop,
    play,
    pause,
    resume,
    stop,
  } = useSoundboard();

  // Filter sounds by category
  const filteredSounds = useMemo(() => {
    if (selectedCategory === "All") {
      return sounds;
    }

    return sounds.filter(
      (sound) => sound.category === selectedCategory
    );
  }, [selectedCategory]);

  return (
    <div className="flex h-full min-h-0 flex-col overflow-hidden bg-[var(--eu-bg)] text-[var(--eu-ink)]">

      {/* Top Controls */}
      <header className="shrink-0 border-b border-[var(--eu-border)]">
        <SoundToolbar
          currentSound={currentSound}
          isPlaying={isPlaying}
          volume={volume}
          loop={loop}
          onPause={pause}
          onResume={resume}
          onStop={stop}
          onVolumeChange={setVolume}
          onLoopChange={setLoop}
        />
      </header>

      {/* Main Workspace */}
      <div className="flex min-h-0 flex-1">

        {/* Playlist / Audio Tracks */}
        <aside className="hidden w-72 shrink-0 overflow-y-auto border-r border-[var(--eu-border)] lg:block">
          <PlaylistPanel
            sounds={sounds}
            currentSound={currentSound}
            isPlaying={isPlaying}
            onPlay={play}
          />
        </aside>

        {/* Soundboard Area */}
        <section className="flex min-w-0 flex-1 flex-col">

          {/* Quick Actions */}
          <div className="shrink-0 border-b border-[var(--eu-border)]">
            <QuickActions
              sounds={sounds}
              onPlay={play}
            />
          </div>

          {/* Categories */}
          <div className="shrink-0 border-b border-[var(--eu-border)]">
            <CategoryBar
              categories={categories}
              selectedCategory={selectedCategory}
              onCategoryChange={setSelectedCategory}
            />
          </div>

          {/* Sound Grid */}
          <div className="min-h-0 flex-1 overflow-y-auto p-4">
            <SoundGrid
              sounds={filteredSounds}
              currentSound={currentSound}
              isPlaying={isPlaying}
              onPlay={play}
            />
          </div>

        </section>
      </div>
    </div>
  );
};

export default Soundboard;