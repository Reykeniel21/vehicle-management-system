using System;
//using System.Globalization;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //Vehiculo vehiculo1 = new Vehiculo(placa1, marca1, modelo1, color1);
            Console.WriteLine("=====================================");
            Console.WriteLine("==Ingrese los datos de los vehiculo==");
            Console.WriteLine("=====================================");

            Console.Write("Placa del vehiculo (XXX-XXX): ");
            string placa1 = Console.ReadLine() ??"";

            Console.Write("Marca del vehiculo: ");
            string marca1 = Console.ReadLine() ??"";

            Console.Write("Modelo del vehiculo: ");
            string modelo1 = Console.ReadLine()??"";

            Console.Write("Color del vehiculo: ");
            string color1 = Console.ReadLine()??"";

            Vehiculo vehiculo1 = new Vehiculo(placa1, marca1, modelo1, color1);
            vehiculo1.VerDetalles();
            Console.WriteLine("=====================================");

            Registro registro1 = new Registro(vehiculo1, DateTime.Now);
            registro1.CerrarRegistro(DateTime.Now.AddHours(2));
            registro1.CalcularCosto(9.0);
            registro1.VerInformacion();


            Console.WriteLine("=====================================");
            Console.WriteLine("Ingrese los dato del vehiculo pesado.");
            Console.WriteLine("=====================================");
            
            Console.Write("Placa del vehiculo (XXX-XXX): ");
            string placa2 = Console.ReadLine() ??"";

            Console.Write("Marca del vehiculo: ");
            string marca2 = Console.ReadLine() ??"";

            Console.Write("Modelo del vehiculo: ");
            string modelo2 = Console.ReadLine()??"";

            Console.Write("Color del vehiculo: ");
            string color2 = Console.ReadLine()??"";

            Console.WriteLine("Peso del vehiculo en libras: ");
            double peso2 = double.Parse(Console.ReadLine());

            Console.WriteLine("=====================================");

            VehiculoPesado vehiculoPesado2 = new VehiculoPesado(placa2, marca2, modelo2, color2, peso2);
            vehiculoPesado2.VerDetalles();

            Registro registro2 = new Registro(vehiculoPesado2, DateTime.Now);
            registro2.CerrarRegistro(DateTime.Now.AddHours(7));
            registro2.CalcularCosto(18.0);
            registro2.VerInformacion();

            
            Console.WriteLine("=====================================");
            Console.WriteLine("Ingrese los dato del Vehiculo Electrico.");
            Console.WriteLine("=====================================");


            Console.Write("Placa del vehiculo (XXX-XXX): ");
            string placa3 = Console.ReadLine() ??"";

            Console.Write("Marca del vehiculo: ");
            string marca3 = Console.ReadLine() ??"";

            Console.Write("Modelo del vehiculo: ");
            string modelo3 = Console.ReadLine()??"";

            Console.Write("Color del vehiculo: ");
            string color3 = Console.ReadLine()??"";

            Console.WriteLine("Millas de autonomia del vehiculo: ");
            int autonomia3 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("=====================================");
            
            VehiculoElectrico vehiculoElectrico3 = new VehiculoElectrico(placa3, marca3, modelo3, color3, autonomia3);
            vehiculoElectrico3.VerDetalles();

            Registro registro3 = new Registro(vehiculoElectrico3, DateTime.Now);
            registro3.CerrarRegistro(DateTime.Now.AddHours(3));
            registro3.CalcularCosto(6.0);
            registro3.VerInformacion();

            Console.WriteLine("=====================================");



        }
    }
}


