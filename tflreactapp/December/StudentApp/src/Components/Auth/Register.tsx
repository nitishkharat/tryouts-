

import { useState, type FormEvent } from 'react';

import AuthService from "../../Services/AuthServices";



function Register(){

    const [username, setUsername] = useState('');

    const [name, setName] = useState ('');

    const [email, setEmail] =useState('');
    const[password, setPassword] = useState('');

    const handleRegister = (event: FormEvent<HTMLFormElement>) => {
        event.preventDefault();
    
         if (!username.trim() || !name.trim() || !email.trim() || !password.trim())
        {
            alert("Please fill in all fields");
            return;
        }


         let newUser= {
        "id": 4,
        "firstName": "Chitra",
        "lastName": "Patil",
        "username": "chitra",
        "password": "test"
    }

        AuthService.register(newUser).then((success: boolean) => {
            if (success) {
                console.log("Registration successful");
                alert("Registration successful!");
            } else {
                alert("Registration failed!");
            }
        });
    };

    return (
        <div>
            <h1>Registration Form</h1>
            <form onSubmit={handleRegister}>
                <div>
                    <label>Username: </label>
                    <input type="text" value={username} onChange={(e) => setUsername(e.target.value)} placeholder="Enter Username" />
                </div>
                <br />
                <div>
                    <label>Name: </label>
                    <input type="text" value={name} onChange={(e) => setName(e.target.value)} placeholder="Enter your Name" />
                </div>
                <br />
                <div>
                    <label>Email: </label>
                    <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} placeholder="Enter Email" />
                </div>
                <br />
                <div>
                    <label>Password: </label>
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Enter Password" />
                </div>
                <br />
                <button type="submit">  Register </button>
            </form>
            <br/>
            <hr />
        </div>
    );
}

export default Register;

    
