//-Ejercicio Numero 6-Johann Martinez arango
//-Se ingresa usuario y contraseña. Si el usuario es UPN y la clave Olivos, mostrar bienvenido al sistema,sino usuario o clave incorrecta 
//=========================================================================================//
//========================================================================================//

using System;

class Exercises
{
    static void Main(string[] args)
    {
        // ENTRADA
        Console.WriteLine("Ingrese su usuario");
        string user = Console.ReadLine();

        Console.WriteLine("Ingrese su clave");
        string password = Console.ReadLine();

        // PROCESO
        if (user == "UPN" && password == "olivos")
        {
            Console.WriteLine("Bienvenido al sistema");
        }
        else
        {
            Console.WriteLine("El usuario o clave que ingreso es incorrecto");
        }
    }
}












