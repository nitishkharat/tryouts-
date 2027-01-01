

import { useState } from "react";

function Parent() {

    const [message, setMessage] = useState("");

    const handleChildClick = (data: string) => {
        setMessage(data);
    };

    return (
        <div>
            <h2>Parent Component</h2>

            <Child onSend={handleChildClick} />

            <p>Message from Child: {message}</p>
        </div>
    );
}

function Child({ onSend }: {
    onSend: (data: string) => void
}) {

    return (
        <button onClick={() => onSend("Hello Parent!")}>
            Send Message
        </button>
    );
}

export default Parent;