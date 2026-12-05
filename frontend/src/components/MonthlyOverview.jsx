
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from "recharts";
import "../styles/components/monthly-overview.css";

const monthlyData = [
  { month: "Jul", income: 7, expenses: 4 },
  { month: "Aug", income: 8, expenses: 5 },
  { month: "Sep", income: 9, expenses: 6 },
  { month: "Oct", income: 7, expenses: 3 },
  { month: "Nov", income: 10, expenses: 5 },
  { month: "Dec", income: 8, expenses: 3 },
];

function MonthlyOverview() {
  return (
    <section className="monthly-overview">
      <h2>Monthly Overview</h2>

      <div className="chart-container">
        <ResponsiveContainer width="100%" height="100%">
          <BarChart data={monthlyData}>
            <CartesianGrid strokeDasharray="3 3" />

            <XAxis dataKey="month" />

            <YAxis tickFormatter={(value) => `${value} jt`} />

            <Tooltip />

            <Legend />

            <Bar
              dataKey="income"
              name="Income"
              fill="#B9CDBB"
              radius={[5, 5, 0, 0]}
            />

            <Bar
              dataKey="expenses"
              name="Expenses"
              fill="#D9A5B3"
              radius={[5, 5, 0, 0]}
            />
          </BarChart>
        </ResponsiveContainer>
      </div>
    </section>
  );
}

export default MonthlyOverview;
