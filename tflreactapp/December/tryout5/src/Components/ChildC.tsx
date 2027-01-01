
import React, { useContext } from "react";
import { data } from "../App";

function ChildC() {

    const student = useContext(data);

    return (
        <>
            <h1>Hello, my name is {student.name}</h1>
            <h2>Gender: {student.gender}</h2>
            <h2>Age: {student.age}</h2>
            <h2>City: {student.city}</h2>
        </>
    );
}

export default ChildC;
