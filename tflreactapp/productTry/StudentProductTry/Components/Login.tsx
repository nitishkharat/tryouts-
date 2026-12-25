

import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";

import "./Login.css";

function Login() {
  const navigate = useNavigate();

  const [StudentId, setStudentId] = useState("");
  const [password, setPassword] = useState("");

  const handleLogin = (e) => {
    e.preventDefault();

    if (StudentId === "" || password === "") {
      alert("Please enter Student ID and password");
      return;
    }

    // Temporary frontend login
    navigate("/dashboard");
  };

  return (
    <div className="login-container">
      <div className="login-card">

        <h2>Student Login</h2>
        <p>Welcome back! Please login to continue.</p>

        <form onSubmit={handleLogin}>

          <label>Student ID</label>
          <input
            type="text"
            placeholder="Enter your Student ID"
            value={StudentId}
            onChange={(e) => setStudentId(e.target.value)}
          />

          <label>Password</label>
          <input
            type="password"
            placeholder="Enter your password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />

          <button type="submit">Login</button>

        </form>

        <p className="login-link">
          Don't have an account?
          <Link to="/register"> Register</Link>
        </p>

      </div>
    </div>
  );
}

export default Login;