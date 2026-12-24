import { Navigate, Route, Routes } from 'react-router-dom';
import Login from './Components/Auth/Login';
import Register from './Components/Auth/Register';
import Counter from './Components/Catalog/Counter';
import Products from './Components/Catalog/Products';
import Customers from './Components/CRM/Customers';
import ProductDetails from './Components/Catalog/ProductDetails';
import ProductEdit from './Components/Catalog/ProductEdit';
import AddToCart from './Components/ShoppingCart/AddToCart';


function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="/login" element={<Login/>} />
      <Route path="/register" element={<Register />} />
      <Route path="/counter" element={<Counter />} />

      <Route path="/products/" element={<Products/>}>
        <Route path="edit" element={<ProductEdit/>}/>
        <Route path="addtocart" element={<AddToCart/>}/>
        <Route path="details" element={<ProductDetails/>}/>
      </Route>

      <Route path="/customers" element={<Customers/>}/>

      
    </Routes>
  );
}

export default AppRoutes;