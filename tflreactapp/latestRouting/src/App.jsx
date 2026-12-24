
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';

import Home from './Home';
import About from './About';
import Login from './Login';

function App() {

    return (
        <BrowserRouter>

            <nav>
                <Link to="/">Home</Link> |
                <Link to="/about">About</Link> |
                <Link to="/login">Login</Link>
            </nav>

            <Routes>

                <Route path="/" element={<Home />} />

                <Route path="/about" element={<About />} />

                <Route path="/login" element={<Login />} />

            </Routes>

        </BrowserRouter>
    );
}

export default App;
