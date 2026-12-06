import "../styles/components/transaction-list.css";
import { Edit, Trash } from "lucide-react";
import { useState } from "react";


const formatter = new Intl.NumberFormat("id-ID", {
  style: "currency",
  currency: "IDR",
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
}); 


function TransactionList({ transactions, onAddTransaction, onDelete, onEdit, editingId, setEditingId }) {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [filter, setFilter] = useState("all");
  const [search, setSearch] = useState("");
  
  const handleSelectEdit = (id) => {
    const selectedTransaction = transactions.find(
      (transaction) => transaction.id === id
    );

    if (!selectedTransaction) return;

    setEditingId(id);
    setTitle(selectedTransaction.title);
    setAmount(String(selectedTransaction.amount));
    setCategory(selectedTransaction.category);
    setType(selectedTransaction.type);
    setDate(selectedTransaction.date);
  };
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
    const transactionData = { ...newTransaction };

  if (editingId !== null) {
    onEdit(editingId, transactionData);
    setEditingId(null);
  } else {
    const newTransaction = {
      id: Date.now(),
      ...transactionData,
    };

    onAddTransaction(newTransaction);
  }
    setTitle("");
    setAmount("");
    setCategory("Food");
    setType("expense");
    setDate("");
  }
    return (
      <>
    {isModalOpen && (
      <div className="modal-overlay">
        <div className="modal-content">
          <button type="button" onClick={() => setIsModalOpen(false)} className="modal-close-button">X</button>
          <form onSubmit={handleSubmit} className="transaction-form">
            {editingId !== null ? (
              <h2>Edit Transaction</h2>
            ) : (
              <h2>Add New Transaction</h2>
            )}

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
            <button type="submit">{editingId !== null ? "Update Transaction" : "Add Transaction"}</button>
          </form>
        </div>
      </div>
    )}

        <div className="transaction-filter">
          <button
              className={filter === "all" ? "active" : ""}
              onClick={() => setFilter("all")}
            >
              All
            </button>

            <button
              className={filter === "income" ? "active" : ""}
              onClick={() => setFilter("income")}
            >
              Income
            </button>

            <button
              className={filter === "expense" ? "active" : ""}
              onClick={() => setFilter("expense")}
            >
              Expense
            </button>

            <input
              type="text"
              placeholder="Search transactions..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />

            <button
              className="add-transaction-button"
              onClick={() => setIsModalOpen(true)}
            >
              Add Transaction
            </button>
        </div>
        <div className="transaction-list">
        {filteredTransactions.length === 0 ? (
      <div className="empty-state">
        <h3>No transactions found</h3>
        <p>Try adjusting your search or filter.</p>
      </div>
    ) : (
    <div className="transaction-table">
      <div className="transaction-table-header">
        <div>Transaction</div>
        <div>Category</div>
        <div>Date</div>
        <div className="amount-column">Amount</div>
        <div className="action-column"> Actions</div>
      </div>

      {filteredTransactions.length === 0 ? (
        <div className="empty-state">
          <h3>No transactions found</h3>
          <p>Try adjusting your search or filter.</p>
        </div>
      ) : (
        filteredTransactions.map((transaction) => (
          <div key={transaction.id} className="transaction-item">
            <div className="transaction-title">
              {transaction.title}
            </div>

            <div>
              <span className="transaction-category">
                {transaction.category}
              </span>
            </div>

            <div className="transaction-date">
              {new Date(transaction.date + "T00:00:00").toLocaleDateString(
                "id-ID",
                {
                  day: "2-digit",
                  month: "short",
                  year: "numeric",
                }
              )}
            </div>

            <div className={`transaction-amount ${transaction.type}`}>
              {transaction.type === "income" ? "+" : "-"}
              {formatter.format(transaction.amount)}
            </div>
            <div className="action-column">
              <button onClick={() => setIsModalOpen(true) || handleSelectEdit(transaction.id)}><Edit size={16} /></button>
              <button onClick={() => onDelete(transaction.id)}><Trash size={16} /></button>
            </div>
          </div>
        ))
      )}
    </div>
    )}
        </div>
      </>
    )
}

export default TransactionList;