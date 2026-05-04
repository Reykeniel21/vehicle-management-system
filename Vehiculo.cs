namespace MyApp
{
    class Vehiculo
    {
        public string Placa;
        public string Marca;
        public string Modelo;
        public string Color;
        
        public  Vehiculo( string placa, string marca, string modelo, string color)
        {
            Placa=placa;
            Marca=marca;
            Modelo=modelo;
            Color=color;
        }

        public virtual void VerDetalles()
        {
            Console.WriteLine($"Registro del vehiculo: {Placa}, {Marca}, {Modelo}, {Color}");
        }
    }
}