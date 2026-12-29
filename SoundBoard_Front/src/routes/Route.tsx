import { lazy, type ReactNode } from "react";

import {
  Home,
  Settings,
  Person,
  MusicNote,
} from "@mui/icons-material";

import Soundboard from "../page/Soundboard/Soundboard";

// Lazy-loaded pages
const HomePage = lazy(() => import("../page/Home/Home"));
const SettingPage = lazy(() => import("../page/Setting/Setting"));
const UserPage = lazy(() => import("../page/User/User"));

export interface IRoute {
  name: string;
  path: string;
  component: ReactNode;
  Icon?: ReactNode;
}

export const AppRoute: IRoute[] = [
  {
    name: "Home",
    path: "/",
    component: <HomePage />,
    Icon: <Home />,
  },
];

export const SideBarAppRoute: IRoute[] = [
  {
    name: "Settings",
    path: "/setting",
    component: <SettingPage />,
    Icon: <Settings />,
  },
  {
    name: "User",
    path: "/user",
    component: <UserPage />,
    Icon: <Person />,
  },
  {
    name: "Soundboard",
    path: "/soundboard",
    component: <Soundboard />,
    Icon: <MusicNote />,
  },
];