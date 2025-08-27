import { useState } from "react";
import { useNavigate } from 'react-router-dom';
import { useAuth } from "../auth/authContext";

export const Login = () => {
    const [formulario, setFormulario] = useState({ email: '', password: '' });
    const [error, setError] = useState('');
    const { login } = useAuth();
    const navigate = useNavigate();

    const handleChange = (e) => {
        setFormulario({ ...formulario, [e.target.name]: e.target.value });
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        const success = login(formulario);

        if (success)
            navigate('/')
        else
            setError('Credenciales no validas');
    };

    return (
        <div>
            <h2>Iniciar Sesión</h2>
            <h5>Ingrese sus credenciales</h5>        
             <form onSubmit={handleSubmit} className="login-form">
                <input
                    type="text"
                    name="email"
                    placeholder="correo"
                    value={formulario.email}
                    onChange={handleChange}
                    required
                />
                <input
                    type="password"
                    name="password"
                    placeholder="Contraseña"
                    value={formulario.password}
                    onChange={handleChange}
                    required
                />

                {error && <p className="error">{error}</p>}
                <button class="" type="submit"> Entrar</button>
            </form> 
        </div>
    );
};