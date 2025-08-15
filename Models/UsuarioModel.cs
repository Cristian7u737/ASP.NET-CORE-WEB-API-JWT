using System.Security.Cryptography;

namespace ASP.NET_6_CORE_WEB_API_REST.Models
{
    public class UsuarioModel
    {
        private string _usuario;
        private string _clave;

        //Propiedades
        public string usuario
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _usuario;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _usuario = value;
            }
        }
        
        //Propiedades
        public string clave
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _clave;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _clave = value;
            }
        }
    }
}
