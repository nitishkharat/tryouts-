
import {React,memo}from "react";

function Child({learning}){
 console.log("child components")
 return (
    <>
    <button onClick={learning}>Learning usecallback</button>
    </>
 )   
}

export default memo(Child);