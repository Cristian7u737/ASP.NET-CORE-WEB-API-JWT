namespace ASP.NET_6_CORE_WEB_API_REST.Models
{
    public class ResultadoAPIModel
    {
        private string _mensaje;
        private List<Producto> _lista;
        private Producto _objeto;

        //Propiedades
        public string mensaje
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _mensaje;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _mensaje = value;
            }
        }
        
        //Propiedades
        public List<Producto> lista
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _lista;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _lista = value;
            }
        }
        //Propiedades
        public Producto objeto
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _objeto;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _objeto = value;
            }
        }

    }
}
