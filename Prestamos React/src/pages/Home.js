import { useState, useEffect } from "react";
import { PrestamoFormulario } from "../components/PrestamoFormulario";
import { PrestamoLista } from "../components/PrestamoLista";
import { guardarPrestamo, getPrestamos } from "../api/PrestamoServicio";

export const Home = () => {
    const [prestamos, setPrestamos] = useState([]);

    useEffect(() =>{
        setPrestamos(getPrestamos());
    },[]);

    const handleNuevoPrestamo = (prestamo) => {
        guardarPrestamo(prestamo);
        setPrestamos(getPrestamos());
    }

    return(
        <div>
            <h1>Solicitar Préstamo</h1>
            <PrestamoFormulario onSubmit={handleNuevoPrestamo}/>
            <PrestamoLista prestamos={prestamos}/>
        </div>
    );
};