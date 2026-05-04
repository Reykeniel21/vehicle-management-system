namespace MyApp{
class VehiculoPesado : Vehiculo
{
    public double Peso;

    public  VehiculoPesado( string placa, string marca, string modelo, string color, double peso)
        //LLama al constructor vehiculo
        : base(placa,marca,modelo,color)
        {
            Peso=peso;
        }

    public override void VerDetalles()
    {
        Console.WriteLine($"Registro del vehiculo: {Placa}, {Marca}, {Modelo}, {Color}, {Peso}");
    }
}
}
