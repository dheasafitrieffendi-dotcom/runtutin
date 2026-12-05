function TransactionSummary({ title, amount }) {
  return (
    <div className="transaction-summary">
      <p>{title}</p>
      <h2>{amount}</h2>
    </div>
  );
}

export default TransactionSummary;