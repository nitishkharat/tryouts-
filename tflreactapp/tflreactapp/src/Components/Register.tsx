

import React, { useState } from 'react';


function Register() {
    const [username, setUsername] = useState('');
    const [userpassword, setPassword] = useState('');

    const[ userEmail, setEmail] = useState('');


    const handleRegister  = (event) => {

        event.preventDefault();

        if (username === "Nitish" && userpassword === "0206") {
            alert( "register successfully");
        }

        else{
            alert("Invalid username and password!");
        }
    };


    return (
         <div>
            <h1>Register Form</h1>
            <form onSubmit={handleRegister}>
                <div>
                    <label>Username:</label>
                    <input type="text"  value={username} onChange={(e) => setUsername(e.target.value)}  placeholder="Enter username"  />
                </div>
                <br />
                <div>
                    <label>Password:</label>
                    <input  type="password"   value={userpassword} onChange={(e) => setPassword(e.target.value)} placeholder="Enter password"   />
                </div>
                <div>
                    <label> Email:</label>
                    <input type="text" value={userEmail} onChange={(e) => setEmail(e.target.value)} placeholder="Enter email"/>

                </div>
                <br />
                <button type="submit">  regiester </button>
            </form>
        </div>    
        );
}

export default Register;