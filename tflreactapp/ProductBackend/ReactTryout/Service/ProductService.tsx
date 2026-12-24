
export interface Product {
    id: number;
    name: string;
    price: number;
    category: string;
}

class ProductsService {

    getAllProducts(): Promise<Product[]> {
        return fetch("http://localhost:5174/api/Product")
            .then(async response => {
                if (!response.ok) {
                    throw new Error(`Failed to load products: ${response.status}`);
                }

                return await response.json() as Product[];
            });
    }

    insertProduct(): boolean{
        const product = {
            name: "laptop",
            price: 100,
            category: "Category A"
        };

    fetch("http://localhost:5174/api/Product", {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(product)
    })

    .then(response => response.json())
    .then(data => console.log("Product Added:", data))
    .catch(error => console.error(error));
        return false;
    }

    updateProduct():boolean{
        
        return false;
    }
    deleteProduct():any{
        return false;

    }
}

export default new  ProductsService();