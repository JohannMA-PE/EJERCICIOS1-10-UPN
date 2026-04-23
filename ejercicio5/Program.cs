//-Ejercicio Numero 5-Johann Martinez arango
//-Al ingresar un numero. Determinar si corresponde a unidad,decena,centena o unidad de millar.
//=========================================================================================//
//========================================================================================//

using System;

class Exercises
{
    static void Main(string[]args)
    {
        
        //ENTRADA
       
           Console.WriteLine(" Ingrese un numero: ");
          int num = int.Parse(Console.ReadLine());

         //PROCESO

         if(num>0 && num<=9)
        {
            Console.WriteLine("Usted ingreso un numero que se considera unidad");
        }
        else
        {
            if(num>9 && num<=99)
            {
                Console.WriteLine("Usted ingreso un numero que se considera decena");
            }
            else
            {
                if(num>99 && num <=999)
                {
                    Console.WriteLine("Usted ingreso un numero que se considera centena");

                }
                else
                {
                    if(num>999 && num <=9999)
                    {
                        Console.WriteLine("Usted ingreso un numero que se considera unidad de millar");

                    }//SALIDA
                    else
                    {
                        Console.WriteLine("Usted ingreso un numero fuera del rango de unidad de millar");
                    }
                }
            }   
        }

        






    }
}