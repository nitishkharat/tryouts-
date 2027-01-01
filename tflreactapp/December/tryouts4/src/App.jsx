import React, { useCallback, useState } from "react";
import Child from "./Components/Child.jsx";

function App() {

  const [add, setAdd] = useState(0);
  const [count, setCount] = useState(0);

  const learning = useCallback(() => {
    console.log("Learning useCallback");
  },[]);

  return (
    <div>
      <h1>Learning useCallback</h1>

      <Child learning = {learning}/>

      <h1>{add}</h1>
      

      <button onClick={() => setAdd(add + 1)}> Addition</button>
     <h1></h1>
      <button onClick={() => setCount(count + 1)}>increment</button>
    </div>
  );
}

export default App;