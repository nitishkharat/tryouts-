import { useState } from "react";
import StudentDashboard from "./Components/StudentDashboard";
import Timer from "./Components/Timer";
import Counter from "./Components/Counter";
import Welcome from "./Components/Welcome";

function App() {
  const [visible, setVisible] = useState(true);
  const [showTimer, setShowTimer] = useState(true);

  return (
    <div>
      <h1>React Lifecycle Learning</h1>

      <Welcome />

      <hr />

      <h2>Counter Example</h2>
      <Counter />

      <hr />

      <h2>Student Dashboard</h2>
      <button onClick={() => setVisible((previous) => !previous)}>
        Show / Hide Dashboard
      </button>
      {visible && <StudentDashboard />}

      <hr />

      <h2>Timer Example</h2>
      <button onClick={() => setShowTimer((previous) => !previous)}>
        Show / Hide Timer
      </button>
      {showTimer && <Timer />}
    </div>
  );
}

export default App;
