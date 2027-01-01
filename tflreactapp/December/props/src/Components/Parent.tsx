// import {React} from "react";


import Child from './Child';


function Parent() {
    const message = "Welcome to Transflower";

    return <Child message={message} />;
}

export default Parent;