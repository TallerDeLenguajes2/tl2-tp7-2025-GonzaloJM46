namespace MiProyecto.Repositorios
{
    using Microsoft.Data.Sqlite;
    using SQLitePCL;
    using TiendaApi.Models;

    public class PresupuestoRepository
    {
        private string ConnectionString = @"Data source = Tienda_final.db;Cache = Shared";
        public void CrearPresupuesto(Presupuesto presupuesto)
        {
            string query = @"INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@nombre, @fecha)";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@nombre", presupuesto.NombreDestinatario);
                command.Parameters.AddWithValue("@fecha", presupuesto.FechaCreacion);
                command.ExecuteNonQuery();
            }
        }
        public List<Presupuesto> ListarPresupuestos()
        {
            string query = @"SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos";
            List<Presupuesto> listaPresupuestos = new List<Presupuesto>();

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Presupuesto presupuestoNuevo = new Presupuesto();
                        presupuestoNuevo.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);
                        presupuestoNuevo.NombreDestinatario = reader["NombreDestinatario"].ToString();
                        presupuestoNuevo.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                        listaPresupuestos.Add(presupuestoNuevo);
                    }
                }
            }
            return listaPresupuestos;
        }
        public Presupuesto GetPresupuestoPorId(int idPresupuesto)
        {
            Presupuesto presupuesto = null;
            string query = @"SELECT Pr.idPresupuesto, Pr.NombreDestinatario, Pr.FechaCreacion, PR.idProducto, PR.Descripcion, PR.Precio, PD.Cantidad
            FROM Presupuestos Pr 
            LEFT JOIN PresupuestosDetalle PD USING(idPresupuesto)
            LEFT JOIN Productos PR USING(idProducto)
            WHERE idPresupuesto = @id";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@id", idPresupuesto);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (presupuesto == null)
                        {
                            presupuesto = new Presupuesto();
                            presupuesto.Detalle = new List<PresupuestoDetalle>();
                            presupuesto.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);
                            presupuesto.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                            presupuesto.NombreDestinatario = reader["NombreDestinatario"].ToString();
                        }
                        if (!reader.IsDBNull(reader.GetOrdinal("idProducto")))
                        {
                            Producto producto = new Producto();
                            producto.Descripcion = reader["Descripcion"].ToString();
                            producto.IdProducto = Convert.ToInt32(reader["idProducto"]);
                            producto.Precio = Convert.ToInt32(reader["Precio"]);
                            PresupuestoDetalle detalle = new PresupuestoDetalle();
                            detalle.Cantidad = Convert.ToInt32(reader["Cantidad"]);
                            detalle.Producto = producto;
                            presupuesto.Detalle.Add(detalle);
                        }
                    }
                }
            }
            return presupuesto;
        }
        public void AgregarProductoAPresupuesto(int idPresupuesto, int idProducto, int cantidad)
        {
            string query = @"INSERT INTO PresupuestosDetalle(idPresupuesto, idProducto, Cantidad) VALUES(@idPresup, @idProd, @cant)";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@idPresup", idPresupuesto);
                command.Parameters.AddWithValue("@idProd", idProducto);
                command.Parameters.AddWithValue("@cant", cantidad);
                command.ExecuteNonQuery();
            }
        }
        public bool EliminarPresupuestoPorId(int presupuestoId)
        {
            string query1 = @"DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @idPresup";
            string query2 = @"DELETE FROM Presupuestos WHERE idPresupuesto = @idPresup";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        SqliteCommand command1 = new SqliteCommand(query1, connection, transaction);
                        SqliteCommand command2 = new SqliteCommand(query2, connection, transaction);
                        command1.Parameters.AddWithValue("@idPresup", presupuestoId);
                        command2.Parameters.AddWithValue("@idPresup", presupuestoId);
                        command1.ExecuteNonQuery();
                        int filasAfectadas = command2.ExecuteNonQuery();
                        transaction.Commit();
                        if (filasAfectadas > 0)
                            return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"error al eliminar el presupuesto cuya id es {presupuestoId}, error: {ex.Message}");
                        return false;
                    }
                }

            }
            return false;
        }
    }
}