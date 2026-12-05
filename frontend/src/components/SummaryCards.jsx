import { Wallet, TrendingUp, TrendingDown } from "lucide-react";
import "../styles/components/summary-cards.css";

function SummaryCards() {
  return (
    <div className="summary-cards">
      <article className="summary-card balance">
        <Wallet size={24} />
        <span>Total Balance</span>
        <p>Rp 5.000.000</p>
      </article>

      <article className="summary-card income">
        <TrendingUp size={24} />
        <span>Income</span>
        <p>Rp 8.000.000</p>
      </article>

      <article className="summary-card expenses">
        <TrendingDown size={24} />
        <span>Expenses</span>
        <p>Rp 3.000.000</p>
      </article>
    </div>
  );
}

export default SummaryCards;