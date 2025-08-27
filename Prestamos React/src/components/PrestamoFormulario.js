import {  useState } from "react";

export const PrestamoFormulario = ({onSubmit}) => {
    const [cantidad, setCantidad] = useState('');    
    const [plazo, setPlazo] = useState('');    
    const [errors, setErrors] = useState({});

    const validate = () => {
        const errs = {};
        if(!cantidad || cantidad <= 0) errs.cantidad = "cantidad no valida";
        if(!plazo || plazo <= 0) errs.plazo = "valor del plazo no valido";
        return errs;
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        const errs = validate();
        if(Object.keys(errs).length > 0) return setErrors(errs);

        onSubmit({cantidad, plazo});
        setCantidad('');
        setPlazo('');
    };

    return(
        <form onSubmit={handleSubmit} className="form">
            <input 
                type="number"
                placeholder="Cantidad del prestamo"
                value={cantidad}
                onChange={e =>  setCantidad(e.target.value)}
            />
            {errors.cantidad && <span>{errors.cantidad}</span>}
            <input 
                type="number"
                placeholder="Plazo del prestamo"
                value={plazo}
                onChange={e =>  setPlazo(e.target.value)}
            />
            {errors.plazo && <span>{errors.plazo}</span>}
            <button type="submit">Solicitar préstamo</button>
        </form>
    );
};