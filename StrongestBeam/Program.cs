using StrongestBeam;

Console.WriteLine("PRUEBAS DE VIGAS");
Console.WriteLine("Ingrese la Prueba (por ejemplo %===*)");
Console.WriteLine("Escriba 'exit' para salir.\n");

int testNumber = 1;

while (true)
{
    Console.Write($"Prueba {testNumber}: ");
    string input = Console.ReadLine();

    if (input == null)
        continue;

    if (input.ToLower() == "exit")
        break;

    try
    {
        var beam = new Beam(input);
        Console.WriteLine($"{beam.ToString()}");
        testNumber++; 
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.Message}");
        testNumber++; 
    }

    Console.WriteLine();
}

