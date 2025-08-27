export const PrestamoLista = ({prestamos}) => (
    <div>
        <h2>Solicitudes de préstamo</h2>
        <ul>
            {prestamos.map((prestamo, i) =>
                <li key={i}>
                    <p>Cantidad: {prestamo.cantidad} - Plazo: {prestamo.plazo} - Estado: {prestamo.estado}</p>                    
                </li>
            )}
        </ul>
    </div>
);