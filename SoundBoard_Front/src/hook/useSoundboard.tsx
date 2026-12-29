import { useCallback, useEffect, useRef, useState } from "react";
import type { Sound } from "../data/sounds";

export const useSoundboard = () => {
  const audioRef = useRef<HTMLAudioElement | null>(null);

  const [currentSound, setCurrentSound] = useState<Sound | null>(null);
  const [isPlaying, setIsPlaying] = useState(false);
  const [volume, setVolume] = useState(0.8);
  const [loop, setLoop] = useState(false);

  const stop = useCallback(() => {
    const audio = audioRef.current;

    if (audio) {
      audio.pause();
      audio.currentTime = 0;
      audioRef.current = null;
    }

    setIsPlaying(false);
    setCurrentSound(null);
  }, []);

  const play = useCallback(
    async (sound: Sound) => {
      stop();

      const audio = new Audio(sound.file);

      audio.volume = volume;
      audio.loop = loop;

      audioRef.current = audio;
      setCurrentSound(sound);

      audio.onended = () => {
        if (audioRef.current === audio) {
          setIsPlaying(false);
        }
      };

      try {
        await audio.play();

        if (audioRef.current === audio) {
          setIsPlaying(true);
        }
      } catch (error) {
        if (audioRef.current === audio) {
          console.error("Audio playback failed:", error);
          stop();
        }
      }
    },
    [volume, loop, stop]
  );

  const pause = useCallback(() => {
    audioRef.current?.pause();
    setIsPlaying(false);
  }, []);

  const resume = useCallback(async () => {
    if (!audioRef.current) return;

    try {
      await audioRef.current.play();
      setIsPlaying(true);
    } catch (error) {
      console.error("Unable to resume playback:", error);
    }
  }, []);

  useEffect(() => {
    if (audioRef.current) {
      audioRef.current.volume = volume;
    }
  }, [volume]);

  useEffect(() => {
    if (audioRef.current) {
      audioRef.current.loop = loop;
    }
  }, [loop]);

  useEffect(() => {
    return () => {
      audioRef.current?.pause();
      audioRef.current = null;
    };
  }, []);

  return {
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
  };
};