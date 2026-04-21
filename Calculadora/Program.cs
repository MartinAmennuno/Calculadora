// Menu opciones
void Menu()
{
    Console.WriteLine("\t CALCULADORA");
    Console.WriteLine("--------------------------------");
    Console.WriteLine("¿Que operacion deseas realizar?\n");
    Console.WriteLine("1 - Sumar");
    Console.WriteLine("2 - Restar");
    Console.WriteLine("3 - Multiplicar");
    Console.WriteLine("4 - Dividir\n");

}
void Operacion()

{
    do
    {
        Menu();
        string? operacionElejida = Console.ReadLine();
        switch (operacionElejida)
        {
            case "1":
                Console.WriteLine("Ingresa un numero para sumar");
                string? NumeroSuma1 = Console.ReadLine();
                Console.WriteLine("Ingresa el segundo numero para sumar");
                string? NumeroSuma2 = Console.ReadLine();
                if (string.IsNullOrEmpty(NumeroSuma1) || string.IsNullOrEmpty(NumeroSuma2))
                {
                    Console.WriteLine("Error: No se ingresaron ambos números.");
                    break;
                }
                double numSuma1 = double.Parse(NumeroSuma1);
                double numSuma2 = double.Parse(NumeroSuma2);
                double resultadoSuma = numSuma1 + numSuma2;
                string ResFinalSuma = resultadoSuma.ToString();
                Console.WriteLine($"Tu suma es {ResFinalSuma}");
                break;

            case "2":
                Console.WriteLine("Ingresa un numero para restar");
                string? NumeroResta1 = Console.ReadLine();
                Console.WriteLine("Ingresa el segundo numero para restar");
                string? NumeroResta2 = Console.ReadLine();
                if (string.IsNullOrEmpty(NumeroResta1) || string.IsNullOrEmpty(NumeroResta2))
                {
                    Console.WriteLine("Error: No se ingresaron ambos números.");
                    break;
                }
                double numResta1 = double.Parse(NumeroResta1);
                double numResta2 = double.Parse(NumeroResta2);
                double resultadoResta = numResta1 - numResta2;
                string ResFinalResta = resultadoResta.ToString();
                Console.WriteLine($"Tu resta es {ResFinalResta}");
                break;

            case "3":
                Console.WriteLine("Ingresa un numero para multiplicar");
                string? NumeroMulti1 = Console.ReadLine();
                Console.WriteLine("Ingresa el segundo numero para multiplicar");
                string? NumeroMulti2 = Console.ReadLine();
                if (string.IsNullOrEmpty(NumeroMulti1) || string.IsNullOrEmpty(NumeroMulti2))
                {
                    Console.WriteLine("Error: No se ingresaron ambos números.");
                    break;
                }
                double numMulti1 = double.Parse(NumeroMulti1);
                double numMulti2 = double.Parse(NumeroMulti2);
                double resultadoMulti = numMulti1 * numMulti2;
                string ResFinalMulti = resultadoMulti.ToString();
                Console.WriteLine($"Tu multiplicacion es {ResFinalMulti}");
                break;

            case "4":
                Console.WriteLine("Ingresa un numero para dividir");
                string? NumeroDivision1 = Console.ReadLine();
                Console.WriteLine("Ingresa el segundo numero para dividir");
                string? NumeroDivision2 = Console.ReadLine();
                if (string.IsNullOrEmpty(NumeroDivision1) || string.IsNullOrEmpty(NumeroDivision2))
                {
                    Console.WriteLine("Error: No se ingresaron ambos números.");
                    break;
                }
                double numDivision1 = double.Parse(NumeroDivision1);
                double numDivision2 = double.Parse(NumeroDivision2);

                if (numDivision2 != 0)
                {
                    double resultadoDivision = numDivision1 / numDivision2;
                    string ResFinalDivision = resultadoDivision.ToString("F2");
                    Console.WriteLine($"Tu division es {ResFinalDivision}");
                    break;
                }
                else
                {
                    Console.WriteLine("Error: No se puede dividir por cero.");
                }
                break;
            default:
                Console.WriteLine("Esa no es una opcion valida");
                break;

        }
        Console.Write("Deseas continuar? S/N: ");
    }
    while (Console.ReadLine().ToUpper() == "S");
        Console.WriteLine("Adios!");
        Console.WriteLine("Presiona una tecla para salir...");
        Console.ReadKey();
    
}
Operacion();
