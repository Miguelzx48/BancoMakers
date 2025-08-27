import './App.css';
import { AuthProvider } from './auth/authContext';
import {BrowserRouter as Router, Routes, Route} from "react-router-dom"

import { Login } from './components/Login';
import { Home } from './pages/Home';


function App() {
  return (
    <AuthProvider>
      <Router>
        <Routes>
          <Route path="/login" element={<Login/>}/>
          <Route
            path="/"
            element={
              <Home/>
              // <ProtectedRoute  tipoUsuario="usuario">
                
              // </ProtectedRoute>
            }
          />
          {/* <Route
            path="/admin"
            element={
              <ProtectedRoute tipoUsuario="admin">
                <Admin/>
              </ProtectedRoute>
            }
          /> */}
          <Route path="*" element={<h2>404 - Página no encontrada</h2>} />
        </Routes>
      </Router>
    </AuthProvider>
  );
}

export default App;
