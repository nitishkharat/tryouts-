
import React, { createContext } from 'react';

import ChildA from './Components/ChildA';

const data = createContext();

function App() {

    const student = {
        name: "Nitish",
        gender: "Male",
        age: 45,
        city: "Pune"
    };

    return (
        <>
            <data.Provider value={student}>
                <ChildA />
            </data.Provider>
        </>
    );
}

export default App;
export { data };
