import { useState } from "react";

function SelectStudent({ onDataChange }) {
  return (
    <button type="button" onClick={() => onDataChange("React Student")}>
      Select Student
    </button>
  );
}

function StudentDetails({ studentName }) {
  return <p>Selected Student: {studentName}</p>;
}

function App() {
  const [studentName, setStudentName] = useState("");
  const welcomeMessage = "Welcome to Transflower";

  return (
    <main>
      <h1>{welcomeMessage}</h1>
      <section>
        <h2>Student Dashboard</h2>
        <SelectStudent onDataChange={setStudentName} />
        <StudentDetails studentName={studentName} />
      </section>
    </main>
  );
}

export default App;
