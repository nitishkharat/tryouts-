import Props from "./Props";

// const name="Nitu";
// const age=20;
// const city="New York";
// const course="Computer Science";

// function Student(props:any){

//     return (
//         <div>
//             <h1> Hello welcome student</h1>

//             <h2>{props.name}</h2>
//             <p>{props.age}</p>
//             <p>{props.city}</p>
//             <p>{props.course}</p>

//         </div>

// )}

// export default Student;

type  StudentProps={
// just create a simple object for storing all properties 
    data: {
    name:string;
    age:number;
    city:string;
    course:string;
};
};


function Student(props:StudentProps){

    return(
        <div>

            <h1>Hello welcome student</h1>
            <h2>{props.data.name}</h2>
            <p>{props.data.age}</p>
            <p>{props.data.city}</p>
            <p>{props.data.course}</p>
        </div>

    )
}
export default Student;