
// import React, { useState } from "react";

// // Parent Component
// function ParentComponent() {

//   const [name, setName] = useState("");

//   const receiveName = (childName: string) => {
//     setName(childName);
//   };

//   return (
//     <div>
//       <h2>Parent Component</h2>

//       <p>Child sent: {name}</p>

//       <ChildComponent sendData={receiveName} />
//     </div>
//   );
// }

// // Child Component
// type ChildProps = {
//   sendData: (name: string) => void;
// };

// function ChildComponent({ sendData }: ChildProps) {

//   const [input, setInput] = useState("");

//   return (
//     <div>
//       <h3>Child Component</h3>

//       <input
//         value={input}
//         onChange={(e) => setInput(e.target.value)}
//       />

//       <button onClick={() => sendData(input)}>
//         Send to Parent
//       </button>
//     </div>
//   );
// }

// export default ParentComponent;





import { useState } from "react";

function ParentComponent() {

  const [count, setCount] = useState(0);

  const increment = () => { setCount(count + 1); };

  return (
    <>
      <h2>Parent Count: {count}</h2>

      <ChildComponent onIncrement={increment} />
    </>
  );
}

type ChildProps = { onIncrement: () => void; };

function ChildComponent({ onIncrement }: ChildProps) {

  return (
    <button onClick={onIncrement}>
      Increment Parent Count
    </button>
  );
}


export default ParentComponent;