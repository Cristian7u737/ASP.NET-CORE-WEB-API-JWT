namespace ASP.NET_6_CORE_WEB_API_REST.Models
{
    public class ResultadoCredencialModels
    {
        private string _token;

        //Propiedades
        public string token
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _token;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _token = value;
            }
        }
    }
}
