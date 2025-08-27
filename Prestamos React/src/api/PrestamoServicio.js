const STORAGE_KEY = 'prestamos'

export const getPrestamos = () => {
    return JSON.parse(localStorage.getItem(STORAGE_KEY)) || []
};

export const guardarPrestamo = (prestamo) => {
    const prestamos = getPrestamos();
    prestamos.push({...prestamo, estado: 'pendiente'});
    localStorage.setItem(STORAGE_KEY, JSON.stringify(prestamos));
};