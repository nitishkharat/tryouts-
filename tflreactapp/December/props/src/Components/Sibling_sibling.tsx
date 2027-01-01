

import { useState } from "react";

function Parent() {

    const [data, setData] = useState("");

    return (
        <div>
            <h2>Student Dashboard</h2>

            <ChildA onDataChange={setData} />

            <ChildB data={data} />
        </div>
    );
}

function ChildA({
    onDataChange
}: {
    onDataChange: (value: string) => void
}) {

    return (
        <button onClick={() => onDataChange("React Student")}>
            Select Student
        </button>
    );
}

function ChildB({ data }: { data: string }) {

    return <p>Selected Student: {data}</p>;
}

export default Parent;