

import { useEffect, useState } from 'react';
import ProductsService from '../../Services/ProductService';

interface Product {
  name: string;
}

function ProductList() {
    
  const [products, setProducts] = useState<Product[]>([]);
  //fetch rest api data

  useEffect(()=>{
      ProductsService.getAllProducts().then((data: Product[])=>{
      setProducts(data);
    })
  },[]);

  return (
    <>
    <div>
        <h2>App Products from REST API</h2>
         <p> count= {products.length}</p>
        {products.map((product: Product) => (<p key={product.name}>{product.name}</p>))}
    </div>
    </>
  )
}

export default ProductList;