
import { useEffect, useState } from 'react';
import type { Product } from '../../Service/ProductService';
import ProductsService from '../../Service/ProductService';

function ProductData() {

    const [products, setProducts] = useState<Product[]>([]);
    const [error, setError] = useState('');

    useEffect(() => {

        ProductsService.getAllProducts()
            .then(data => {
                setProducts(data);
            })
            .catch((fetchError: unknown) => {
                setError(fetchError instanceof Error
                    ? fetchError.message
                    : 'Failed to load products');
            });

    }, []);

    return (
        <div>
            <h2>Product Data</h2>

            {error && <p>{error}</p>}

            <table border={1} cellPadding={10}>
                <thead>
                    <tr>
                        <th>Id</th>
                        <th>Name</th>
                        <th>Price</th>
                        <th>Category</th>
                    </tr>
                </thead>

                <tbody>
                    {products.map(product => (
                        <tr key={product.id}>
                            <td>{product.id}</td>
                            <td>{product.name}</td>
                            <td>{product.price}</td>
                            <td>{product.category}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

export default ProductData;
