export interface Sound {
  id: string;
  name: string;
  category: string;
  file: string;
  color: string;
  icon: string;
}

export const sounds: Sound[] = [
  {
    id: "rain",
    name: "Heavy Rain",
    category: "Nature",
    file: "/sounds/rain.mp3",
    color: "#329b95",
    icon: "🌧️",
  },
  {
    id: "thunder",
    name: "Thunder",
    category: "Nature",
    file: "/sounds/thunder.mp3",
    color: "#facc15",
    icon: "⚡",
  },
  {
    id: "wind",
    name: "Strong Wind",
    category: "Nature",
    file: "/sounds/wind.mp3",
    color: "#38bdf8",
    icon: "🌬️",
  },
  {
    id: "fire",
    name: "Fire",
    category: "Ambience",
    file: "/sounds/fire.mp3",
    color: "#ef4444",
    icon: "🔥",
  },
  {
    id: "intro",
    name: "Introduction",
    category: "Announcements",
    file: "/sounds/intro.mp3",
    color: "#6366f1",
    icon: "🎤",
  },
  {
    id: "applause",
    name: "Applause",
    category: "Effects",
    file: "/sounds/applause.mp3",
    color: "#22c55e",
    icon: "👏",
  },
];

export const categories = [
  "All",
  "Nature",
  "Ambience",
  "Announcements",
  "Effects",
];