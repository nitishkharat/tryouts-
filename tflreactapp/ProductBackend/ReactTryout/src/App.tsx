
import { useEffect, useState } from 'react';

interface Product {
    id: number;
    name: string;
    price: number;
    category: string;
}

function App() {
    const [products, setProducts] = useState<Product[]>([]);

    useEffect(() => {
        fetch('http://localhost:5174/api/Product')
            .then(response => {
                if (!response.ok) {
                    throw new Error(`Backend returned ${response.status}`);
                }
                return response.json();
            })
            .then((data: Product[]) => setProducts(data))
            .catch(error => console.error('Error loading products:', error));
    }, []);

    return (
        <div>
            <h1>Product List</h1>

            {products.map(product => (
                <div key={product.id}>
                    <h3>{product.name}</h3>
                    <p>Price: ₹{product.price}</p>
                    <p>Category: {product.category}</p>
                </div>
            ))}
        </div>
    );
}

export default App;