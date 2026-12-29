class AuthService {

    getAllUsers(): Promise<[]>{
        return fetch("http://localhost:5124/auth/users")
            .then(response => {
                return response.json();
            });
    }


    authenticate(data: { username: string; password: string }): Promise<boolean> {
       
        const payload = {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(data)
        };

        return fetch("http://localhost:5275/auth/authenticate", payload)
            .then(async response => {
            if (!response.ok) {
                return false;
            }
            return true;
        });
    }

    register(newUser: any): Promise<boolean> {
     let payload={
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(newUser)
    };

    return fetch("http://localhost:5275/auth/register", payload)
            .then(async response => {
            if (!response.ok) {
                return false;
            }
            return true;
        });
    }
}


export default new AuthService();