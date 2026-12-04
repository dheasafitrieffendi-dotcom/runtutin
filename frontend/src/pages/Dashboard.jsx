
import SummaryCards from "../components/SummaryCards";
import MonthlyOverview from "../components/MonthlyOverview";
import RecentTransactions from "../components/RecentTransactions";
import HabitSummary from "../components/HabitSummary";

function Dashboard() {
  return (
    <>
      <h1>Dashboard</h1>
      <SummaryCards />
      <MonthlyOverview />
      <RecentTransactions />
      <HabitSummary />
    </>
  );
}

export default Dashboard;
