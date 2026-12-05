import "../styles/pages/transactions.css";

import TransactionSummary from "../components/TransactionSummary";
import TransactionList from "../components/TransactionList";


 const formatter = new Intl.NumberFormat("id-ID", {
   style: "currency",
   currency: "IDR",
   minimumFractionDigits: 0,
   maximumFractionDigits: 0,
 });
function Transactions() {
  return (
    <div className="transactions-page">
      <h1>Transactions</h1>
      <p>Manage your income and expenses.</p>

      <div className="transaction-summary-container">
        <TransactionSummary
          title="Total Income"
          amount={formatter.format(8500000)}
        />

        <TransactionSummary
          title="Total Expenses"
          amount={formatter.format(3250000)}
        />
        <TransactionList />
      </div>
    </div>
  );
}

export default Transactions;