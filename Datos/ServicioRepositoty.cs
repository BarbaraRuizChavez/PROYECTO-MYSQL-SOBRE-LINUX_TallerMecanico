using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using TallerMecanico.Modelos;

namespace TallerMecanico.Datos
{
    // Repositorio para realizar operaciones CRUD sobre la tabla Servicios.
    // Implementa borrado lógico mediante la columna 'activo'.
    public class ServicioRepository
    {
        private Conexion conexion = new Conexion();

        // Obtiene todos los servicios activos.
        // Retorna: Lista de objetos Servicio con los datos de cada servicio activo.
        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> lista = new List<Servicio>();

            using (var con = conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"SELECT 
                                    clave_servicio,
                                    nombre,
                                    descripcion,
                                    costo_base,
                                    tiempo_estimado
                                 FROM Servicios
                                 WHERE activo = 1";  

                using (var cmd = new MySqlCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Servicio servicio = new Servicio
                        {
                            ClaveServicio = reader.GetInt32("clave_servicio"),
                            Nombre = reader.GetString("nombre"),
                            Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion"))
                                            ? ""
                                            : reader.GetString("descripcion"),
                            CostoBase = reader.GetDecimal("costo_base"),
                            TiempoEstimado = reader.GetDecimal("tiempo_estimado")
                        };

                        lista.Add(servicio);
                    }
                }
            }

            return lista;
        }

        // Agrega un nuevo servicio a la base de datos.
        // Parámetros:
        //   servicio: Objeto Servicio con los datos a insertar.
        // La columna 'activo' se establece en 1 por defecto en la base de datos.
        public void Agregar(Servicio servicio)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"INSERT INTO Servicios
                                (nombre, descripcion, costo_base, tiempo_estimado)
                                VALUES (@nombre, @descripcion, @costo, @tiempo)";

                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = servicio.Nombre;
                    cmd.Parameters.Add("@descripcion", MySqlDbType.VarChar).Value = servicio.Descripcion ?? "";
                    cmd.Parameters.Add("@costo", MySqlDbType.Decimal).Value = servicio.CostoBase;
                    cmd.Parameters.Add("@tiempo", MySqlDbType.Decimal).Value = servicio.TiempoEstimado;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Modifica un servicio existente (solo si está activo).
        // Parámetros:
        //   servicio: Objeto Servicio con los datos actualizados.
        public void Modificar(Servicio servicio)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"UPDATE Servicios
                                 SET nombre = @nombre,
                                     descripcion = @descripcion,
                                     costo_base = @costo,
                                     tiempo_estimado = @tiempo
                                 WHERE clave_servicio = @id AND activo = 1"; 

                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = servicio.ClaveServicio;
                    cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = servicio.Nombre;
                    cmd.Parameters.Add("@descripcion", MySqlDbType.VarChar).Value = servicio.Descripcion ?? "";
                    cmd.Parameters.Add("@costo", MySqlDbType.Decimal).Value = servicio.CostoBase;
                    cmd.Parameters.Add("@tiempo", MySqlDbType.Decimal).Value = servicio.TiempoEstimado;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Realiza borrado lógico de un servicio.
        // Parámetros:
        //   id: Identificador del servicio a desactivar.
        public void Eliminar(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();

                string query = "UPDATE Servicios SET activo = 0 WHERE clave_servicio = @id AND activo = 1";

                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtiene un servicio específico por su ID, solo si está activo.
        // Parámetros:
        //   id: Identificador del servicio buscado.
        // Retorna: Un objeto Servicio si existe y está activo; de lo contrario, null.
        public Servicio ObtenerPorId(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"SELECT 
                                    clave_servicio,
                                    nombre,
                                    descripcion,
                                    costo_base,
                                    tiempo_estimado
                                 FROM Servicios
                                 WHERE clave_servicio = @id AND activo = 1";

                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Servicio
                            {
                                ClaveServicio = reader.GetInt32("clave_servicio"),
                                Nombre = reader.GetString("nombre"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion"))
                                                ? ""
                                                : reader.GetString("descripcion"),
                                CostoBase = reader.GetDecimal("costo_base"),
                                TiempoEstimado = reader.GetDecimal("tiempo_estimado")
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
