using ASP.NET_6_CORE_WEB_API_REST.Models;
using Newtonsoft.Json;
using System;
using System.Net.Http.Headers;
using System.Text;
namespace ASP.NET_6_CORE_WEB_API_REST.Servicios
{
    public class Servicio_API : IServicio_API
    {
        private static string _usuario;
        private static string _clave;
        private static string _baseUrl;
        private static string _token;

        // obtener datos de appsetings.json
        // constructor
        public Servicio_API()
        {
            // obteniendo todo el archivo appsetings
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            // obtener el valor para cada una de las variables
            _usuario = builder.GetSection("API_Settings: usuario").Value;
            _clave = builder.GetSection("API_Settings: clave").Value;
            _baseUrl = builder.GetSection("API_Settings: baseUrl").Value;
        }
        // primer api para autenticar al usuario
        public async Task Autenticar()
        {
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl); // Base url de nuestra API
            var credenciales = new UsuarioModel() { usuario = _usuario, clave = _clave }; // crear credenciales con referencia al modelo
            var content = new StringContent(JsonConvert.SerializeObject(credenciales), Encoding.UTF8, "application/json"); // crear el conetenido para pasarle al API de autenticación  
            var response = await cliente.PostAsync("/api/Autenticacion/Validar", content); // valida nuestro usuario con el contenido que se le pasa
            var json_response = await response.Content.ReadAsStringAsync(); // obtener el json de respuesta 

            var resultado = JsonConvert.DeserializeObject<ResultadoCredencialModels>(json_response); // obtener el resultado -> Token 
            _token = resultado.token; // guardar el token en una variable

        }
        // api que permite 
        public async Task<List<Producto>> Lista()
        {
            List<Producto> lista = new List<Producto>(); // nuevo objeto 
            await Autenticar();
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token); // pasando por cabecera el token de validación para que nos permita ejecutar el api de Lista
            var response = await cliente.GetAsync("/api/Producto/Lista");
            // validacion de la respuesta 
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync(); // obtener el json de la respuesta
                var resultado = JsonConvert.DeserializeObject<ResultadoAPIModel>(json_respuesta); // obtener el resultado -> Token
                lista = resultado.lista;
            }
            return lista;
        }

        public async Task<Producto> Obtener(int Id)
        {
            Producto objeto = new Producto(); // nuevo objeto 
            await Autenticar();
             
            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token); // pasando por cabecera el token de validación para que nos permita ejecutar el api de Lista
            var response = await cliente.GetAsync($"/api/Producto/Obtener/{Id}");
            // validacion de la respuesta 
            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync(); // obtener el json de la respuesta
                var resultado = JsonConvert.DeserializeObject<ResultadoAPIModel>(json_respuesta); // obtener el resultado -> Token
                objeto = resultado.objeto;
            }
            return objeto;
        }

        public async Task<bool> Guardar(Producto objeto)
        {
            bool respuesta = false;
            await Autenticar();

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token); // pasando por cabecera el token de validación para que nos permita ejecutar el api de Lista

            // cuerpo del body
            var content = new StringContent(JsonConvert.SerializeObject(objeto), Encoding.UTF8, "application/json"); // crear el conetenido para pasarle al cuerpo del Api

            var response = await cliente.PostAsync("/api/Producto/Guardar/", content);
            // validacion de la respuesta 
            if (response.IsSuccessStatusCode)
            {
                respuesta = true;
            }
            return respuesta;
        }

        public async Task<bool> Editar(Producto objeto)
        {
            bool respuesta = false;
            await Autenticar();

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token); // pasando por cabecera el token de validación para que nos permita ejecutar el api de Lista

            // cuerpo del body
            var content = new StringContent(JsonConvert.SerializeObject(objeto), Encoding.UTF8, "application/json"); // crear el conetenido para pasarle al cuerpo del Api

            var response = await cliente.PutAsync("/api/Producto/Editar/", content);
            // validacion de la respuesta 
            if (response.IsSuccessStatusCode)
            {
                respuesta = true;
            }
            return respuesta;
        }

        public async Task<bool> Eliminar(int Id)
        {
            bool respuesta = false;
            await Autenticar();

            var cliente = new HttpClient();
            cliente.BaseAddress = new Uri(_baseUrl);
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token); // pasando por cabecera el token de validación para que nos permita ejecutar el api de Lista

           var response = await cliente.DeleteAsync($"/api/Producto/Eliminar/{Id}");
            // validacion de la respuesta 
            if (response.IsSuccessStatusCode)
            {
                respuesta = true;
            }
            return respuesta;
        }


    }
}
