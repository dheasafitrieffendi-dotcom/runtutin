import { NavLink } from "react-router-dom";
function Sidebar() {
  return (
    <aside className="sidebar">
      <h2>runtut.in</h2>

      <nav>
        <ul>
          <li><NavLink to="/" end>Dashboard</NavLink></li>
          <li><NavLink to="/transactions">Transactions</NavLink></li>
          <li><NavLink to="/budget">Budget</NavLink></li>
          <li><NavLink to="/habits">Habits</NavLink></li>
        </ul>
      </nav>
    </aside>
  );
}

export default Sidebar;
