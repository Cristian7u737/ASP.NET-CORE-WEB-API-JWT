namespace ASP.NET_6_CORE_WEB_API_REST.Models
{
    public class Producto
    {
        // Atributos del modelo 
        private int _Id;
        private string _Codigo_Barras;
        private string _Nombre;
        private string _Marca;
        private string _Categoria;
        private string _Precio; 

        //Propiedades
        public int Id 
        { 
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Id;  
            } 

            set //Encapsulación nivel cerrado- Privado
            { 
            _Id = value;
            }
        }

        public string Codigo_Barras
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Codigo_Barras;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _Codigo_Barras = value;
            }
        }
        public string Nombre
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Nombre;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _Nombre = value;
            }
        }
        public string Marca
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Marca;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _Marca = value;
            }
        }
        public string Categoria
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Categoria;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _Categoria = value;
            }
        }
        public string Precio
        {
            get
            { //Encapsulación nivel abierto, por defecto es publico porque la propiedad es publico.
                return _Precio;
            }

            set //Encapsulación nivel cerrado- Privado
            {
                _Precio = value;
            }
        }

    }
}
