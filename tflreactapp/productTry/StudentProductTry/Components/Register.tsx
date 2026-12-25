
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";

import { addStudent } from "../Services/StudentService";
import type { Student as StudentData } from "../Services/StudentService";

function Register() {

  const navigate = useNavigate();

  const [student, setStudent] = useState({
    name: "",
    age: "",
    course: "",
    city: ""
  });

  // Handle input changes
  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {

    const { name, value } = e.target;
       setStudent({
      ...student,
      [name]: value
    });
  };

  // Register student
  const handleRegister = async (e: React.FormEvent<HTMLFormElement>) => {e.preventDefault();

    if (!student.name || !student.age || !student.course || !student.city) {
      alert("Please fill all fields");
      return;
    }

    const studentData: StudentData = {
      studentName: student.name,  
      age: Number(student.age),
      course: student.course,
      city: student.city
    };

    try {

      console.log("Sending student data:", studentData);

      const result = await addStudent(studentData);

      console.log("Backend response:", result);

      alert("Registration successful!");

      navigate("/login");

    } catch (error) {

      console.log("Registration error:", error);

      alert("Registration failed!");

    }
  };

  return (
    <div className="register-container">

      <div className="register-card">

        <h2>Student Registration</h2>

        <p>Create your student account</p>

        <form onSubmit={handleRegister}>

          <label>Student Name</label>

          <input
            type="text"
            name="name"
            placeholder="Enter your name"
            value={student.name}
            onChange={handleChange}
          />

          <label>Age</label>

          <input
            type="number"
            name="age"
            placeholder="Enter your age"
            value={student.age}
            onChange={handleChange}
          />

          <label>City</label>

          <input type="text" name="city" placeholder="Enter your city"value={student.city}
          onChange={handleChange}/>

          <label>Course</label>

          <select name="course" value={student.course} onChange={handleChange}
          >

            <option value="">Select Course</option>
            <option value="MCA">MCA</option>
            <option value="BCA">BCA</option>
            <option value="BTech">BTech</option>

          </select>

          <button type="submit">
            Register
          </button>

        </form>

        <p>
          Already have an account?
          <Link to="/login"> Login</Link>
        </p>

      </div>

    </div>
  );
}

export default Register;
