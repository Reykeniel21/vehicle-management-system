namespace MyApp{
    class VehiculoElectrico : Vehiculo
    {
        public int Autonomia;

        public  VehiculoElectrico( string placa, string marca, string modelo, string color, int autonomia)
            //LLama al constructor vehiculo
            : base(placa,marca,modelo,color)
            {
                Autonomia = autonomia;
            }

        public override void VerDetalles()
        {
            Console.WriteLine($"Registro del vehiculo: {Placa}, {Marca}, {Modelo}, {Color}, {Autonomia}");
        }
    }
}
