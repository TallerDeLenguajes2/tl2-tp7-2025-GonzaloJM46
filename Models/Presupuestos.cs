namespace TiendaApi.Models
{
    public class Presupuesto
    {
        public int IdPresupuesto { get; set; }
        public string NombreDestinatario { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<PresupuestoDetalle> Detalle { get; set; }

        public double MontoPresupuesto()
        {
            double total = 0;
            foreach (var item in Detalle)
            {
                total += item.Producto.Precio * item.Cantidad;
            }
            return total;
        }
    }

    
}