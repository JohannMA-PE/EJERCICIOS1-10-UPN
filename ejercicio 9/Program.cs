sing System;

class Program
{
    static void Main()
    {
        // Pedir los 3 números
        Console.Write("Número 1: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Número 2: ");
        double n2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Número 3: ");
        double n3 = Convert.ToDouble(Console.ReadLine());

        // Calcular mayor, menor y central
        double mayor = n1;
        if (n2 > mayor) mayor = n2;
        if (n3 > mayor) mayor = n3;

        double menor = n1;
        if (n2 < menor) menor = n2;
        if (n3 < menor) menor = n3;

        double central = n1 + n2 + n3 - mayor - menor;

        // Mostrar menú
        Console.WriteLine("\n1 - Mayor");
        Console.WriteLine("2 - Central");
        Console.WriteLine("3 - Menor");
        Console.Write("Elige: ");

        int opcion = Convert.ToInt32(Console.ReadLine());

        // Mostrar resultado
        if (opcion == 1)
            Console.WriteLine("Mayor: " + mayor);
        else if (opcion == 2)
            Console.WriteLine("Central: " + central);
        else if (opcion == 3)
            Console.WriteLine("Menor: " + menor);
        else
            Console.WriteLine("Opción incorrecta");

        Console.ReadKey();
    }
}
