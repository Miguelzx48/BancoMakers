import { createContext, useContext, useState } from "react";

const AuthContext = createContext();

const fakeUsers = [
    {email : 'usuario@gmail.com', password: 'usuario123', tipoUsuario : 'usuario'},
    {email: 'admin@gmail.com', password:'admin123', tipoUsuario:'admin'}
];

export const AuthProvider = ({children}) => {
    const [usuario, setUsuario] = useState(()=> JSON.parse(localStorage.getItem('usuario'))|| null);

     const login = ({email, password}) => {
        const existeUsuario = fakeUsers.find(usuario => usuario.email === email && usuario.password === password);
        
        if(!existeUsuario) return false;

        const token = btoa(JSON.stringify({email, tipoUsuario: existeUsuario.tipoUsuario}))
        const informacionUsuario = {...existeUsuario, token};
        localStorage.setItem('usuario', JSON.stringify(informacionUsuario));
        setUsuario(informacionUsuario);
        return true;
    }
    

    return (        
        <AuthContext.Provider value={{usuario, login}}>
            {children}
        </AuthContext.Provider>
    )
};

export const useAuth = () => useContext(AuthContext);