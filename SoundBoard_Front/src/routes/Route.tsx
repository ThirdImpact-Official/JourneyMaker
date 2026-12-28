import type { ReactNode } from "react";

import SettingPage from "../page/Setting/Setting";
import HomePage from "../page/Home/Home";
import UserPage from "../page/User/User";

import {
  Home ,
  Setting,
  Person ,
} from "@mui/icons-material";

export interface IRoute {
  path: string;
  component: ReactNode;
  Icon?: ReactNode;
}

export const Route: IRoute[] = [
  {
    path: "/",
    component: <HomePage />,
    Icon: <Home />,
  },
  {
    path: "/setting",
    component: <SettingPage />,
    Icon: <Setting/>,
  },
  {
    path: "/user",
    component: <UserPage />,
    Icon: <Person />,
  },
];