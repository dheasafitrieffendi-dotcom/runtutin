import "../styles/components/recent-transactions.css";

const transactions = [
        {
            id: 1,
            name: "Monthly Salary",
            category: "Income",
            date: "04 Dec 2026",
            amount: 7000000,
            type: "income",
        },
        {
            id: 2,
            name: "Grocery Shopping",
            category: "Groceries",
            date: "03 Dec 2026",
            amount: 350000,
            type: "expense",
        },
        {
            id: 3,
            name: "Internet Bill",
            category: "Utilities",
            date: "02 Dec 2026",
            amount: 300000,
            type: "expense",
        },
        {
            id: 4,
            name: "Freelance Project",
            category: "Additional Income",
            date: "01 Dec 2026",
            amount: 1500000,
            type: "income",
        },
      ];

function RecentTransactions() {
  return (
    <section className="recent-transactions">
      <h2>Recent Transactions</h2>
      <ul>
        {transactions.map((transaction) => (
          <li key={transaction.id}>
            <span className="transaction-name">{transaction.name}</span>
            <span className="transaction-category">{transaction.category}</span>
            <span className="transaction-date">{transaction.date}</span>
            <span className="transaction-amount">{`Rp ${transaction.amount.toLocaleString("id-ID")}`}</span>
          </li>
        ))}
      </ul>
    </section>
  );
}

export default RecentTransactions;