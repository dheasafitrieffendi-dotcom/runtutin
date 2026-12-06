
import { useState } from "react";
import { NavLink } from "react-router-dom";
import "../styles/layout/sidebar.css";

function Sidebar() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <aside className={`sidebar ${isOpen ? "sidebar-open" : ""}`}>
      <div className="sidebar-header">
        <h2>runtut.in</h2>
        <button
          className="sidebar-toggle"
          onClick={() => setIsOpen(!isOpen)}
          aria-label="Toggle navigation menu"
        >
          ☰
        </button>
      </div>

      <nav>
        <ul>
          <li>
            <NavLink to="/" end onClick={() => setIsOpen(false)}>
              Dashboard
            </NavLink>
          </li>
          <li>
            <NavLink to="/transactions" onClick={() => setIsOpen(false)}>
              Transactions
            </NavLink>
          </li>
          <li>
            <NavLink to="/budget" onClick={() => setIsOpen(false)}>
              Budget
            </NavLink>
          </li>
          <li>
            <NavLink to="/habits" onClick={() => setIsOpen(false)}>
              Habits
            </NavLink>
          </li>
        </ul>
      </nav>
    </aside>
  );
}

export default Sidebar;
