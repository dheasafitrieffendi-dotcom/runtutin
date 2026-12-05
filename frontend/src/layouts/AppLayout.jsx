import { Outlet } from "react-router-dom";
import Sidebar from "../components/Sidebar";
import "../styles/layout/app-layout.css";

function AppLayout() {
  return (
    <div className="app-layout">
      <Sidebar />

      <main className="main-content">
        <Outlet />
      </main>
    </div>
  );
}

export default AppLayout;
