import "../styles/pages/transactions.css";
import { useState } from "react";
import TransactionSummary from "../components/TransactionSummary";
import TransactionList from "../components/TransactionList";

 const formatter = new Intl.NumberFormat("id-ID", {
   style: "currency",
   currency: "IDR",
   minimumFractionDigits: 0,
   maximumFractionDigits: 0,
 });

  const initialTransactions = [
    {
      id: 1,
      title: "Monthly Salary",
      category: "Income",
      date: "2026-12-01",
      amount: 7000000,
      type: "income",
    },
    {
      id: 2,
      title: "Grocery Shopping",
      category: "Food",
      date: "2026-12-02",
      amount: 350000,
      type: "expense",
    },
    {
      id: 3,
      title: "Electricity Bill",
      category: "Utilities",
      date: "2026-12-03",
      amount: 250000,
      type: "expense",
    },
  ];


function Transactions() {
  const [transactions, setTransactions] = useState(initialTransactions);
  const [editingId, setEditingId] = useState(null);

  const totalIncome = transactions.reduce(
    (total, transaction) => {
      return transaction.type === "income"
        ? total + transaction.amount
        : total;
    },
    0
  );

  const totalExpenses = transactions.reduce(
    (total, transaction) => {
      return transaction.type === "expense"
        ? total + transaction.amount
        : total;
    },
    0
  );  

  const handleDelete = (id) => {
    setTransactions((prevTransactions) =>
      prevTransactions.filter(
        (transaction) => transaction.id !== id
      )
    );
  };

  const handleEdit = (id, updatedTransaction) => {
    setTransactions((prevTransactions) =>
      prevTransactions.map((transaction) =>
        transaction.id === id ? { ...transaction, ...updatedTransaction } : transaction
      )
    );
  };
  
  function handleAddTransaction(newTransaction) {
    setTransactions((prevTransactions) => [
      ...prevTransactions,
      newTransaction,
    ]);
  }

  return (
    <div className="transactions-page">
      <h1>Transactions</h1>
      <p>Manage your income and expenses.</p>

      <div className="transaction-summary-container">
        <TransactionSummary
          title="Total Income"
          amount={formatter.format(totalIncome)}
        />

        <TransactionSummary
          title="Total Expenses"
          amount={formatter.format(totalExpenses)}
        />
      </div>

      <TransactionList
        transactions={transactions}
        onAddTransaction={handleAddTransaction}
        onDelete={handleDelete}
        onEdit={handleEdit}
        editingId={editingId}
        setEditingId={setEditingId}
      />
    </div>
  );
}


export default Transactions;