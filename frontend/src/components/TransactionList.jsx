import "../styles/components/transaction-list.css";
import {useState} from "react";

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



function TransactionList() {
  const [filter, setFilter] = useState("all");
  const [search, setSearch] = useState("");
  const [transactions, setTransactions] = useState(initialTransactions);
  const filteredTransactions = transactions.filter((transaction) => {
    const matchesFilter =
      filter === "all" || transaction.type === filter;

    const matchesSearch =
      transaction.title.toLowerCase().includes(search.toLowerCase()) ||
      transaction.category.toLowerCase().includes(search.toLowerCase());

    return matchesFilter && matchesSearch;
  });

  const [title, setTitle] = useState("");
  const [amount, setAmount] = useState("");
  const [category, setCategory] = useState("Food");
  const [type, setType] = useState("expense");
  const [date, setDate] = useState("");

  function handleSubmit(e) {
    e.preventDefault();

    const newTransaction = {
      id: Date.now(),
      title: title,
      category: category,
      date: date,
      amount: Number(amount),
      type: type,
    };

    setTransactions((prevTransactions) => [
      ...prevTransactions,
      newTransaction,
    ]
    );

    setTitle("");
    setAmount("");
    setCategory("Food");
    setType("expense");
    setDate("");
  }

    return (
      <>
      <form onSubmit={handleSubmit} className="transaction-form">
        <h2>Add New Transaction</h2>

        <div>
          <label>Transaction Name</label>
          <input
            type="text"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="e.g. Grocery Shopping"
            required
          />
        </div>

        <div>
          <label>Amount</label>
          <input
            type="number"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            placeholder="Enter amount"
            min="1"
            required
          />
        </div>

        <div>
          <label>Category</label>
          <select
            value={category}
            onChange={(e) => setCategory(e.target.value)}
          >
            <option value="Food">Food</option>
            <option value="Transportation">Transportation</option>
            <option value="Utilities">Utilities</option>
            <option value="Shopping">Shopping</option>
            <option value="Salary">Salary</option>
            <option value="Other">Other</option>
          </select>
        </div>

        <div>
          <label>Type</label>
          <select
            value={type}
            onChange={(e) => setType(e.target.value)}
          >
            <option value="income">Income</option>
            <option value="expense">Expense</option>
          </select>
        </div>

        <div>
          <label>Date</label>
          <input
            type="date"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            required
          />
        </div>

        <button type="submit">Add Transaction</button>
      </form>

        <div className="transaction-filter">
          <button onClick={() => setFilter("all")}>All</button>
          <button onClick={() => setFilter("income")}>Income</button>
          <button onClick={() => setFilter("expense")}>Expense</button>
          <input
            type="text"
            placeholder="Search transactions..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <div className="transaction-list">
        {filteredTransactions.length === 0 ? (
          <div className="empty-state">
            <h3>No transactions found</h3>
            <p>Try adjusting your search or filter.</p>
          </div>
        ) : (
          filteredTransactions.map((transaction) => (
          <div key={transaction.id} className="transaction-item">
            <p>{transaction.title}</p>
            <p>{transaction.category}</p>
            <p>{transaction.date}</p>
            <p>{formatter.format(transaction.amount)}</p>
          </div>
        ))
        )}
        </div>
      </>
    )
}

export default TransactionList;