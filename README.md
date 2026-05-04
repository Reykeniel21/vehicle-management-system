# Vehicle Management System (C# OOP)

## Description
This project is a console-based Vehicle Management System developed in C#.  
It simulates the registration, tracking, and cost calculation of vehicles in a parking lot using Object-Oriented Programming (OOP) principles.

## Features
- Register different types of vehicles:
  - Standard Vehicle
  - Heavy Vehicle
  - Electric Vehicle
- Track entry and exit times using DateTime
- Calculate parking cost based on time and hourly rate
- Display detailed information for each vehicle and its record

## Technologies Used
- C#
- .NET Console Application
- Object-Oriented Programming (OOP)

## OOP Concepts Applied
- Encapsulation: Classes manage their own data  
- Inheritance:  
  - Vehiculo (Base Class)  
  - VehiculoPesado (Subclass)  
  - VehiculoElectrico (Subclass)  
- Polymorphism: Method overriding (VerDetalles)  
- Abstraction: Organized class structure  

## Project Structure
/PROYECTO  
│── Program.cs  
│── Vehiculo.cs  
│── VehiculoPesado.cs  
│── VehiculoElectrico.cs  
│── Registro.cs  

## How It Works
1. User enters vehicle information  
2. A vehicle object is created  
3. A record is generated with entry time  
4. Exit time is simulated  
5. Cost is calculated  
6. Information is displayed  

## Example Flow
Enter vehicle data → Create vehicle → Register entry → Close record → Calculate cost → Display info  

## Example Code
```csharp
Vehiculo vehiculo1 = new Vehiculo("ABC-123", "Toyota", "Corolla", "Azul");

Registro registro1 = new Registro(vehiculo1, DateTime.Now);

registro1.CerrarRegistro(DateTime.Now.AddHours(2));

registro1.CalcularCosto(9.0);

registro1.VerInformacion();