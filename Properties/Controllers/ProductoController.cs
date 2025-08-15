using ASP.NET_6_CORE_WEB_API_REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace ASP.NET_6_CORE_WEB_API_REST.Properties.Controllers
{
    // Especifica la ruta base para todas las acciones dentro de este controlador.
    [Route("api/[controller]")]
    // Este controlador es un controlador de API y que debe aplicar comportamientos específicos de API.
    [ApiController]
    public class ProductoController : ControllerBase
    {

        // Inyectar la configuración en el controlador
        private readonly IConfiguration _configuration;

        // Instanciar la fábrica de conexiones
        private readonly SqlConnectionFactory _connectionFactory;

        // Constructor que recibe la configuración
        public ProductoController(IConfiguration configuration)
        {
            // Almacenar la configuración
            _configuration = configuration;
            // Crear una instancia de SqlConnectionFactory
            _connectionFactory = new SqlConnectionFactory(configuration);
        }

        // Restringe el acceso a las API, requiere autorización.
        [Authorize]
        // Método HTTP GET para obtener todos los productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetAllProducto()
        {
            // Lista para almacenar los objetos Producto recuperados de la base de datos.
            List<Producto> Productos = new();

            try
            {
                // Utilizar la fábrica de conexiones para obtener una conexión
                using var connection = _connectionFactory.CreateConnection();
                // Crear un comando asociado a la conexión
                using (var command = connection.CreateCommand())
                {
                    // Definir la consulta SQL para seleccionar todos los registros de la tabla Producto.
                    command.CommandText = "SELECT * FROM Producto";
                    // Ejecutar la consulta y obtener un lector de datos
                    using var reader = command.ExecuteReader();
                    // Recorrer cada fila del resultado y crear un objeto Producto para cada uno.
                    while (reader.Read())
                    {
                        Productos.Add(new Producto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Codigo_Barras = Convert.ToString(reader["Codigo_Barras"]),
                            Nombre = Convert.ToString(reader["Nombre"]),
                            Marca = Convert.ToString(reader["Marca"]),
                            Categoria = Convert.ToString(reader["Categoria"]),
                            Precio = Convert.ToString(reader["Precio"])
                        });
                    }
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                // Manejo de errores: Puedes registrar el error, devolver un mensaje de error específico, etc.
                return StatusCode(500, $"Error en la conexión a la base de datos: {ex.Message}");
            }

            // Devolver la lista de productos como resultado de la acción HTTP.
            return Productos;
        }

        // Método HTTP GET para obtener un producto por su Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(long id)
        {
            // Crear una instancia de Producto para almacenar la información del producto
            Producto ProductoObj = new();

            try
            {
                // Utilizar la fábrica de conexiones para obtener una conexión
                using var connection = _connectionFactory.CreateConnection();
                // Crear un comando asociado a la conexión
                using var command = connection.CreateCommand();

                // Crear la consulta SQL para seleccionar un producto por su ID
                command.CommandText = "SELECT * FROM Producto where Id=" + id;
                // Ejecutar la consulta y obtener un lector de datos
                using var reader = command.ExecuteReader();
                // Recorrer cada fila del resultado y crear un objeto Producto para cada uno.
                while (reader.Read())
                {
                    // Crear un nuevo objeto Producto y asignar los valores desde el lector de datos
                    ProductoObj = new Producto
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Codigo_Barras = Convert.ToString(reader["Codigo_Barras"]),
                        Nombre = Convert.ToString(reader["Nombre"]),
                        Marca = Convert.ToString(reader["Marca"]),
                        Categoria = Convert.ToString(reader["Categoria"]),
                        Precio = Convert.ToString(reader["Precio"])
                    };
                }

                // Cerrar la conexión después de obtener los datos
                connection.Close();
            }
            catch (Exception ex)
            {
                // Manejo de errores: Puedes registrar el error, devolver un mensaje de error específico, etc.
                return StatusCode(500, $"Error en la conexión a la base de datos: {ex.Message}");
            }

            // Verificar si el objeto Producto está vacío y devolver una respuesta NotFound si es así
            if (ProductoObj == null)
            {
                return NotFound();
            }

            // Devolver el objeto Producto como resultado exitoso de la solicitud
            return ProductoObj;
        }

        // Método HTTP PUT para actualizar un producto por su Id
        [HttpPut("{id}")]
        public async Task<ActionResult<Producto>> PutProducto(long id, Producto ProductoModel)
        {
            // Definir la consulta SQL para actualizar la información del producto en la base de datos.
            string query = "UPDATE Producto SET Codigo_Barras = @Codigo_Barras, Nombre = @Nombre," +
                    "Marca=@Marca," +
                    "Categoria=@Categoria,Precio=@Precio Where Id =@Id";

            // Verificar si el ID proporcionado en la ruta coincide con el ID del modelo del producto.
            if (id != ProductoModel.Id)
            {
                return BadRequest(); // Si no coinciden, devuelve un error de solicitud incorrecta.
            }
            Producto Producto = new Producto();
            // Verificar si el modelo del producto es válido según las reglas definidas en el modelo.
            if (ModelState.IsValid)
            {
                try
                {
                    // Utilizar la fábrica de conexiones para obtener una conexión
                    using var connection = _connectionFactory.CreateConnection();
                    // Crear un comando asociado a la conexión
                    using var cmd = new SqlCommand(query, (SqlConnection)connection); // Aquí se asigna la conexión al comando.

                    // Agregar parámetros a la consulta para evitar la inyección de SQL.
                    cmd.Parameters.AddWithValue("@Codigo_Barras", ProductoModel.Codigo_Barras);
                    cmd.Parameters.AddWithValue("@Nombre", ProductoModel.Nombre);
                    cmd.Parameters.AddWithValue("@Marca", ProductoModel.Marca);
                    cmd.Parameters.AddWithValue("@Categoria", ProductoModel.Categoria);
                    cmd.Parameters.AddWithValue("@Precio", ProductoModel.Precio);
                    cmd.Parameters.AddWithValue("@Id", ProductoModel.Id);

                    // Ejecutar la consulta y obtener el número de filas afectadas.
                    int i = cmd.ExecuteNonQuery();

                    // Si se actualizaron filas en la base de datos, obtener el producto actualizado y devolverlo.
                    if (i > 0)
                    {
                        return NoContent(); // Reutilizar el método GET para obtener y devolver el producto actualizado.
                    }

                    // Cerrar la conexión a la base de datos.
                    connection.Close();
                }
                catch (Exception ex)
                {
                    // Manejo de errores: Puedes registrar el error, devolver un mensaje de error específico, etc.
                    return StatusCode(500, $"Error en la conexión a la base de datos: {ex.Message}");
                }
            }

            // Si el modelo no es válido, devolver un error de solicitud incorrecta con el estado del modelo.
            return BadRequest(ModelState);
        }

        // Método HTTP POST para agregar un nuevo producto
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto ProductoModel)
        {
            // Insertar datos del producto en la base de datos
            string query = "insert into Producto values (@Codigo_Barras, @Nombre, @Marca, @Categoria, @Precio)";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Utilizar la fábrica de conexiones para obtener una conexión
                using var connection = _connectionFactory.CreateConnection();
                // Crear un comando asociado a la conexión
                using var cmd = new SqlCommand(query, (SqlConnection)connection); // Aquí se asigna la conexión al comando.

                cmd.Parameters.AddWithValue("@Codigo_Barras", ProductoModel.Codigo_Barras);
                cmd.Parameters.AddWithValue("@Nombre", ProductoModel.Nombre);
                cmd.Parameters.AddWithValue("@Marca", ProductoModel.Marca);
                cmd.Parameters.AddWithValue("@Categoria", ProductoModel.Categoria);
                cmd.Parameters.AddWithValue("@Precio", ProductoModel.Precio);

                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    return Ok();
                }
                connection.Close();
            }
            catch (Exception ex)
            {
                // Manejo de errores: Puedes registrar el error, devolver un mensaje de error específico, etc.
                return StatusCode(500, $"Error en la conexión a la base de datos: {ex.Message}");
            }

            return BadRequest();
        }

        // Método HTTP DELETE para eliminar un producto por su Id
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(long id)
        {
            // Consulta SQL para eliminar un registro de la tabla "Producto" basado en el ID proporcionado.
            string query = "Delete FROM Producto where Id='" + id + "'";
            // Utilizar la fábrica de conexiones para obtener una conexión
            using var connection = _connectionFactory.CreateConnection();
            // Crear un comando asociado a la conexión
            using var cmd = new SqlCommand(query, (SqlConnection)connection); // Aquí se asigna la conexión al comando.
            // Ejecutar la consulta y obtener el número de filas afectadas.
            int i = cmd.ExecuteNonQuery();

            // Verificar si al menos una fila fue afectada.
            if (i > 0)
            {
                // Si hay filas afectadas, devuelve un resultado exitoso sin contenido (código 204 No Content).
                return NoContent();
            }

            // Cierra la conexión.
            connection.Close();

            // Si no se pudo eliminar el registro, devuelve un resultado de error (código 400 Bad Request).
            return BadRequest();
        }
    }
}
