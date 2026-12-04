import { useState } from "react"; 


function HabitSummary() {
  const [habits, setHabits] = useState([
    { id: 1, name: "Morning Run", completed: true },
    { id: 2, name: "Reading", completed: false },
    { id: 3, name: "Drink Water", completed: true },
    { id: 4, name: "Learning React", completed: true },
    { id: 5, name: "Journal", completed: false },
  ]);

  const completedHabits = habits.filter(
    (habit) => habit.completed
  );

  const totalHabits = habits.length;
  const completedCount = completedHabits.length;

  const progress = totalHabits > 0
    ? (completedCount / totalHabits) * 100
    : 0;

  const toggleHabit = (id) => {
    setHabits((prevHabits) =>
      prevHabits.map((habit) =>
        habit.id === id
          ? { ...habit, completed: !habit.completed }
          : habit
      )
    );
  };

  return (
    <section className="habit-summary">
      <h2>Habit Summary</h2>
      <p className="habit-completed">{`Completed Habits: ${completedCount} / ${totalHabits}`}</p>
      <progress className="habit-progress" value={completedCount} max={totalHabits}></progress>
      <p className="habit-progress-text">{`Progress: ${progress.toFixed(2)}%`}</p>
      <ul>
        {habits.map((habit) => (
          <li key={habit.id}>
            <label>
              <input
                type="checkbox"
                checked={habit.completed}
                onChange={() => toggleHabit(habit.id)}
              />
            </label>
            <span className="habit-name">{habit.name}</span>
            <span className={`habit-status ${habit.completed ? "habit-completed" : "habit-incomplete"}`}>
              {habit.completed ? "Completed" : "Incomplete"}
            </span>          
          </li>
        ))}
      </ul>
    </section>
  );
}

export default HabitSummary;