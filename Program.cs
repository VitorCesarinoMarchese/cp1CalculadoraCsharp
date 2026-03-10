bool IsOperationValid(string operation)
{
    string[] validOperations = { "1", "2", "3", "4", "5" };
    foreach (string o in validOperations)
    {
        if (o == operation)
        {
            return true;
        }
    }
    return false;
}

double Calculator(int numberOne, int numberTwo, string operation)
{
    switch (operation)
    {
        case "1":
            return numberOne + numberTwo;
        case "2":
            return numberOne - numberTwo;
        case "3":
            return numberOne * numberTwo;
        case "4":
            if (numberTwo == 0)
            {
                Console.WriteLine("Divisão por zero é inválida, tente novamente.");
                return 0;
            }
            return numberOne / numberTwo;
        default:
            return 0;
    }
}

while (true)
{
    Console.WriteLine("Calculadora (Adição / Subtração / Multiplicação / Divisão)");
    Console.WriteLine("Escolha uma operação: ");
    Console.WriteLine("1- Adição");
    Console.WriteLine("2- Subtração");
    Console.WriteLine("3- Multiplicação");
    Console.WriteLine("4- Divisão");
    Console.WriteLine("5- Sair");
    var operationChoosed = Console.ReadLine();

    if (operationChoosed == null || !IsOperationValid(operationChoosed))
    {
        Console.WriteLine("Operação inválida, digite um número válido.");
        continue;
    }
    else if (operationChoosed == "5")
    {
        Console.WriteLine("Programa finalizado!");
        break;
    }

    Console.WriteLine("Número 1: ");
    int numberOne = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Número 2: ");
    int numberTwo = Convert.ToInt32(Console.ReadLine());

    double result = Calculator(numberOne, numberTwo, operationChoosed);
    Console.WriteLine($"O resultado final é {result}");
}
