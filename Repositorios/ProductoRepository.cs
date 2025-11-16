namespace MiProyecto.Repositorios
{
    using Microsoft.Data.Sqlite;
    using TiendaApi.Models;
    public class ProductoRepository
    {
        private string ConnectionString = @"Data source = Tienda_final.db;Cache = Shared";
        public void CrearProducto(Producto nuevoProducto)
        {
            string query = @"INSERT INTO Productos (Descripcion, Precio, idProducto) VALUES (@Descripcion, @Precio, @idProducto)";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@idProducto", nuevoProducto.IdProducto);
                command.Parameters.AddWithValue("@Descripcion", nuevoProducto.Descripcion);
                command.Parameters.AddWithValue("@Precio", nuevoProducto.Precio);
                command.ExecuteNonQuery();
            }
        }
        public void Modificar(int idProducto, Producto producto)
        {
            string query = @"UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @id";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                command.Parameters.AddWithValue("@Precio", producto.Precio);
                command.Parameters.AddWithValue("@id", idProducto);
                command.ExecuteNonQuery();
            }
        }
        public List<Producto> ListarProductos()
        {
            List<Producto> listaProductos = new List<Producto>();
            string query = @"SELECT * FROM Productos";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Producto productoNuevo = new Producto();
                        productoNuevo.IdProducto = Convert.ToInt32(reader["idProducto"]);
                        productoNuevo.Precio = Convert.ToInt32(reader["Precio"]);
                        productoNuevo.Descripcion = reader["Descripcion"].ToString();
                        listaProductos.Add(productoNuevo);
                    }
                }
            }
            return listaProductos;
        }
        public Producto GetDetallesProducto(int idProducto)
        {
            Producto producto = new Producto();
            string query = @"SELECT * FROM Productos WHERE idProducto = @id";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                SqliteCommand command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@id", idProducto);
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        producto.Descripcion = reader["Descripcion"].ToString();
                        producto.IdProducto = Convert.ToInt32(reader["idProducto"]);
                        producto.Precio = Convert.ToInt32(reader["Precio"]);
                    }
                }
            }
            return producto;
        }
        public bool EliminarProductoPorId(int idProducto)
        {
            string query1 = @"DELETE FROM PresupuestosDetalle WHERE idProducto = @idProd";
            string query2 = @"DELETE FROM Productos WHERE idProducto = @idProd";

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        SqliteCommand command1 = new SqliteCommand(query1, connection, transaction);
                        SqliteCommand command2 = new SqliteCommand(query2, connection, transaction);
                        command1.Parameters.AddWithValue("@idProd", idProducto);
                        command2.Parameters.AddWithValue("@idProd", idProducto);
                        command1.ExecuteNonQuery();
                        int filasAfectadas = command2.ExecuteNonQuery();
                        transaction.Commit();
                        if (filasAfectadas > 0)
                            return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"error en el eliminar producto cuya id es {idProducto}, error: {ex.Message}");
                        return false;
                    }
                }

            }
            return false;
        }
    }
}