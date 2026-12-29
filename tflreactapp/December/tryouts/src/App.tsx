import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Products from './Services/Products';
import ChieldToParent from './Components/ChieldToParent';

function App() {

    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<Products />} />
                <Route path="/products" element={<Products />} />
                <Route path="/ChieldToParent" element={<ChieldToParent />} />
                <Route path="/child-to-parent" element={<ChieldToParent />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;