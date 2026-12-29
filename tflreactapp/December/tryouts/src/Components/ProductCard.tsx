
interface Product {
    id: number;
    name: string;
    price: number;
}

interface Props {
    product: Product;
}

function ProductCard({ product }: Props) {

    return (
        <div>
            <h3>{product.name}</h3>
            <p>Price: ₹{product.price}</p>
        </div>
    );
}

export default ProductCard;