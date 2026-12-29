import { useEffect, useState } from 'react';
import { getProducts } from '../Services/ProductService';

function Products() {

    const [products, setProducts] = useState<any[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {

        getProducts()
            .then(data => setProducts(data))
            .catch(error => console.error(error))
            .finally(() => setLoading(false));

    }, []);

    if (loading) {
        return <p>Loading products...</p>;
    }

    return (
        <div>
            <h2>Product Catalog</h2>

            {products.map(product => (
                <p key={product.id}>
                    {product.name} - ₹{product.price}
                </p>
            ))}
        </div>
    );
}

export default Products;