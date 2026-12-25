
import { Link, useNavigate } from "react-router-dom";
// import "../styles/Dashboard.css";

function Dashboard() {
  const navigate = useNavigate();

  const handleLogout = () => {
    navigate("/login");
  };

  return (
    <div className="dashboard-container">

      <nav className="dashboard-navbar">
        <h2>Student Portal</h2>

        <button onClick={handleLogout}>
          Logout
        </button>
      </nav>

      <div className="dashboard-content">

        <h1>Welcome Student!</h1>

        <p>
          Welcome to your Student Management Portal.
        </p>

        <div className="dashboard-cards">

          <div className="dashboard-card">
            <h3>My Profile</h3>
            <p>View your student information.</p>
          </div>

          <div className="dashboard-card">
            <h3>My Courses</h3>
            <p>View your enrolled courses.</p>
          </div>

          <div className="dashboard-card">
            <h3>My Results</h3>
            <p>Check your academic results.</p>
          </div>

        </div>

        <Link to="/login">Back to Login</Link>

      </div>

    </div>
  );
}

export default Dashboard;