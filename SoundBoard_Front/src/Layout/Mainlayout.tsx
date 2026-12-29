import { Outlet, NavLink } from "react-router-dom";
import { EvaShell } from "../components/evangelion/shell";
import { AppRoute, SideBarAppRoute } from "../routes/Route";

const Mainlayout = () => {
  const routes = [...AppRoute, ...SideBarAppRoute];

  return (
    <EvaShell theme="original">
      <div className="min-h-screen flex flex-col bg-[#111016] text-white">

        {/* Top Navbar */}
        <header className="w-full border-b-4 border-[#f58220] bg-[#17151c]">

          <nav
            className="flex flex-wrap items-center justify-between gap-4 px-6 py-4"
            aria-label="Navigation principale"
          >

            {/* Logo */}
            <NavLink
              to="/"
              className="flex items-center gap-3"
            >
              <span className="text-3xl font-black tracking-widest text-[#f58220]">
                NERV
              </span>

              <span className="hidden text-sm font-bold tracking-widest text-white sm:block">
                SOUNDBOARD
              </span>
            </NavLink>

            {/* Navigation */}
            <ul className="flex max-w-full items-center gap-3 overflow-x-auto">
              {routes.map((route) => (
                <li key={route.path} className="shrink-0">
                  <NavLink
                    to={route.path}
                    end={route.path === "/"}
                    className={({ isActive }) =>
                      [
                        "eu-btn",
                        "inline-flex items-center gap-2",
                        "transition-all duration-200",
                        isActive
                          ? "ring-2 ring-[#f58220] ring-offset-2 ring-offset-[#17151c]"
                          : "opacity-80 hover:opacity-100",
                      ].join(" ")
                    }
                    data-variant="primary"
                  >
                    {route.Icon && (
                      <span className="flex items-center">
                        {route.Icon}
                      </span>
                    )}

                    <span className="uppercase tracking-wider">
                      {route.name}
                    </span>
                  </NavLink>
                </li>
              ))}
            </ul>

          </nav>
        </header>

        {/* Main Content */}
        <main className="flex-1 w-full">
          <Outlet />
        </main>

      </div>
    </EvaShell>
  );
};

export default Mainlayout;