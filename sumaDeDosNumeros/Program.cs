using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Programa para sumar dos números");

        // Pedir el primer número
        Console.Write("Ingrese el primer número: ");
        string input1 = Console.ReadLine();
        int numero1 = int.Parse(input1);

        // Pedir el segundo número
        Console.Write("Ingrese el segundo número: ");
        string input2 = Console.ReadLine();
        int numero2 = int.Parse(input2);

        // Sumar los números
        int suma = numero1 + numero2;

        // Mostrar el resultado
        Console.WriteLine($"La suma de {numero1} y {numero2} es: {suma}");

        // Pausa para que el usuario vea el resultado
        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
