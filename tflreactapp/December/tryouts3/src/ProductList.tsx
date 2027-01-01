
import { useEffect, useState } from "react";

type Product = {
  id: number;
  name: string;
  price: number;
};

function ProductList() {

  const [products, setProducts] = useState<Product[]>([]);

  const [loading, setLoading] = useState(true);

  const [error, setError] = useState("");

  useEffect(() => {

    async function fetchProducts() {

      try {

        const response = await fetch(
          "http://localhost:5124/api/products"
        );

        if (!response.ok) {
          throw new Error("Unable to fetch products");
        }

        const data: Product[] = await response.json();

        setProducts(data);

      } catch (err) {

        setError(
          err instanceof Error
            ? err.message
            : "Something went wrong"
        );

      } finally {

        setLoading(false);
      }
    }

    fetchProducts();

  }, []);

  if (loading) {
    return <p>Loading products...</p>;
  }

  if (error) {
    return <p>{error}</p>;
  }

  return (
    <div>
      <h2>Product Catalog</h2>

      {products.map(product => (
        <div key={product.id}>
          <h3>{product.name}</h3>
          <p>Price: ₹{product.price}</p>
        </div>
      ))}
    </div>
  );
}

export default ProductList;