import Student from "./Student";

function Props() {

    const student ={
        name:"nitu",
        age:'34',
        course:"mca",
        city:"jalna"

    };

    return (
        <div>
            <h1> hello welcome props</h1>
                <Student data={student}/>

        </div>
    );
}

export default Props;
