using ASP.NET_6_CORE_WEB_API_REST.Models;

namespace ASP.NET_6_CORE_WEB_API_REST.Servicios
{
    // Declaración de un espacio de nombres llamado ASP.NET_6_CORE_WEB_API_REST.Servicios
    public interface IServicio_API
    {
        // Declaración de una interfaz llamada IServicio_API
        // Esta interfaz define los métodos que deben ser implementados por las clases que la utilicen.

        // Declaración del primer método llamado Lista
        // Este método devuelve una tarea (Task) que representa una lista de objetos de tipo Producto
        Task<List<Producto>> Lista();

        // Declaración del segundo método llamado Obtener
        // Este método toma un parámetro de tipo entero (Id) y devuelve una tarea que representa un objeto Producto
        Task<Producto> Obtener(int Id);

        // Declaración del tercer método llamado Guardar
        // Este método toma un parámetro de tipo Producto y devuelve una tarea que representa un valor booleano
        Task<bool> Guardar(Producto objeto);

        // Declaración del cuarto método llamado Editar
        // Este método toma un parámetro de tipo Producto y devuelve una tarea que representa un valor booleano
        Task<bool> Editar(Producto objeto);

        // Declaración del quinto método llamado Eliminar
        // Este método toma un parámetro de tipo entero (Id) y devuelve una tarea que representa un valor booleano
        Task<bool> Eliminar(int Id);
    }
}
