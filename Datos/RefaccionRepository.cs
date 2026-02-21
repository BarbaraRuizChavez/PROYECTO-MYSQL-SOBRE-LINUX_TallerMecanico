using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace TallerMecanico.Datos
{
    // Repositorio para operaciones CRUD sobre la tabla Refacciones.
    // Implementa borrado lógico mediante la columna 'activo'.
    public class RefaccionRepository
    {
        private Conexion conexion = new Conexion();

        // Obtiene todas las refacciones activas (activo = 1).
        // Retorna: Lista de objetos Refaccion con los datos de cada registro activo.
        public List<Refaccion> ObtenerTodos()
        {
            var lista = new List<Refaccion>();

            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                string query = "SELECT * FROM Refacciones WHERE activo = 1";
                using (var cmd = new MySqlCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Refaccion
                        {
                            CodigoRefaccion = reader.GetInt32("codigo_refaccion"),
                            Nombre = reader.GetString("nombre"),
                            Marca = reader.GetString("marca"),
                            PrecioUnitario = reader.GetDecimal("precio_unitario"),
                            StockActual = reader.GetInt32("stock_actual"),
                            StockMinimo = reader.GetInt32("stock_minimo"),
                            Proveedor = reader.IsDBNull(reader.GetOrdinal("proveedor"))
                                        ? ""
                                        : reader.GetString("proveedor")
                        });
                    }
                }
            }
            return lista;
        }

        // Agrega una nueva refacción a la base de datos.
        // Parámetros:
        //   r: Objeto Refaccion con los datos a insertar.
        // La columna 'activo' se establece en 1 por defecto en la base de datos.
        public void Agregar(Refaccion r)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                string query = @"INSERT INTO Refacciones
                                 (nombre, marca, precio_unitario, stock_actual, stock_minimo, proveedor)
                                 VALUES (@nombre, @marca, @precio, @stockA, @stockM, @proveedor)";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = r.Nombre;
                    cmd.Parameters.Add("@marca", MySqlDbType.VarChar).Value = r.Marca;
                    cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = r.PrecioUnitario;
                    cmd.Parameters.Add("@stockA", MySqlDbType.Int32).Value = r.StockActual;
                    cmd.Parameters.Add("@stockM", MySqlDbType.Int32).Value = r.StockMinimo;
                    cmd.Parameters.Add("@proveedor", MySqlDbType.VarChar).Value = r.Proveedor ?? "";

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Modifica una refacción existente, siempre que esté activa.
        // Parámetros:
        //   r: Objeto Refaccion con los datos actualizados.
        public void Modificar(Refaccion r)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                string query = @"UPDATE Refacciones SET
                                 nombre = @nombre,
                                 marca = @marca,
                                 precio_unitario = @precio,
                                 stock_actual = @stockA,
                                 stock_minimo = @stockM,
                                 proveedor = @proveedor
                                 WHERE codigo_refaccion = @id AND activo = 1"; // solo si está activo
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = r.CodigoRefaccion;
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = r.Nombre;
                    cmd.Parameters.Add("@marca", MySqlDbType.VarChar).Value = r.Marca;
                    cmd.Parameters.Add("@precio", MySqlDbType.Decimal).Value = r.PrecioUnitario;
                    cmd.Parameters.Add("@stockA", MySqlDbType.Int32).Value = r.StockActual;
                    cmd.Parameters.Add("@stockM", MySqlDbType.Int32).Value = r.StockMinimo;
                    cmd.Parameters.Add("@proveedor", MySqlDbType.VarChar).Value = r.Proveedor ?? "";

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Realiza un borrado lógico de una refacción (establece activo = 0).
        // Parámetros:
        //   id: Identificador de la refacción a desactivar.
        public void Eliminar(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                string query = "UPDATE Refacciones SET activo = 0 WHERE codigo_refaccion = @id AND activo = 1";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtiene una refacción específica por su ID, solo si está activa.
        // Parámetros:
        //   id: Identificador de la refacción buscada.
        // Retorna: Un objeto Refaccion si existe y está activa; de lo contrario, null.
        public Refaccion ObtenerPorId(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                string query = "SELECT * FROM Refacciones WHERE codigo_refaccion = @id AND activo = 1";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Refaccion
                            {
                                CodigoRefaccion = reader.GetInt32("codigo_refaccion"),
                                Nombre = reader.GetString("nombre"),
                                Marca = reader.GetString("marca"),
                                PrecioUnitario = reader.GetDecimal("precio_unitario"),
                                StockActual = reader.GetInt32("stock_actual"),
                                StockMinimo = reader.GetInt32("stock_minimo"),
                                Proveedor = reader.IsDBNull(reader.GetOrdinal("proveedor"))
                                            ? ""
                                            : reader.GetString("proveedor")
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}