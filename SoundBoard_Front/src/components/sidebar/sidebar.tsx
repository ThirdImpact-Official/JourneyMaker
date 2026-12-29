import { NavLink } from "react-router-dom";
import { SideBarAppRoute } from "../../routes/Route";
import { EvaShell } from "../evangelion/shell";
import "./Sidebar.css";

const Sidebar = () => {
  return (
   
      <aside className="eva-sidebar justify-self-start">
        <div className="eva-sidebar-header">
          <span className="eva-sidebar-code">NERV // 01</span>
          <h2>CONTROL PANEL</h2>
          <span className="eva-sidebar-status">
            ● SYSTEM ONLINE
          </span>
        </div>

        <nav aria-label="Navigation principale">
          <ul className="eva-sidebar-nav justify-start">
            {SideBarAppRoute.map((route, index) => (
              <li key={route.path} className={`eva-sidebar-nav-item ${index === 0 ? "first" : ""}`}>
             <NavLink
                to={route.path}
                className="eu-btn flex items-center gap-3"
                data-variant="primary"
                >
                <span
                    className="flex items-center"
                    style={{
                    color: "var(--eu-accent)",
                    filter: "drop-shadow(var(--eu-glow))",
                    }}
                >
                    {route.Icon}
                </span>

                <span>{route.name}</span>
                </NavLink>
              </li>
            ))}
          </ul>
        </nav>

        <div className="eva-sidebar-footer">
          MAGI SYSTEM // ACTIVE
        </div>
      </aside>
  );
};

export default Sidebar;