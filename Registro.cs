namespace MyApp
{
    class Registro
    {
        public Vehiculo vehiculo;
        public DateTime HoraEntrada;
        public DateTime HoraSalida;
        public double CostoTotal;

        public Registro(Vehiculo v, DateTime Entrada)
        {
            vehiculo = v;
            HoraEntrada = Entrada;
        }

        public void CerrarRegistro(DateTime Salida)
        {
            HoraSalida=Salida;
        }

        public void CalcularCosto(double tarifaXHora)
        {
            double horas = (HoraSalida - HoraEntrada).TotalHours;
            CostoTotal = horas * tarifaXHora;
        }

        public void VerInformacion()
        {
            Console.WriteLine($"Vehiculo: {vehiculo.Placa}, {vehiculo.Marca}, {vehiculo.Modelo}, {vehiculo.Color}");
            Console.WriteLine($"Hora de entrada: {HoraEntrada}");
            Console.WriteLine($"Hora de salida: {HoraSalida}");
            Console.WriteLine($"Costo total: ${CostoTotal}");
        }
    }
}