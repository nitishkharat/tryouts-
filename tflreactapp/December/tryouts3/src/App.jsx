import { useState } from "react";
import StudentDashboard from "./Components/StudentDashboard";
import Timer from "./Components/Timer";
import Student from "./Components/Student";

function App() {

    const [visible, setVisible] = useState(true);

    return (
        <div>

            <button onClick={() => setVisible(prev => !prev)}>
                Show / Hide Dashboard
            </button>
            <Timer/>
            <Student/>
            {visible && <StudentDashboard />}

        </div>
    );
}

export default App;