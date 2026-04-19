static int ValidacionEntradas(string mensaje, int min, int max)
{
    int valor;
    bool esValido;
    do
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine();
        esValido = int.TryParse(entrada, out valor) && valor >= min && valor <= max;
        if (!esValido)
        {
            Console.Clear();
            Console.WriteLine($"Por favor, ingresa un número.");
        }
        else if (valor< 0)
        {
            Console.Clear();
            Console.WriteLine("Por favor, ingresa un número positivo.");
        }
    } while (!esValido);
    return valor;
}

int filas = ValidacionEntradas("Ingrese la cantidad de filas (1-10): ", 1, 10);
int columnas = ValidacionEntradas("Ingrese la cantidad de columnas (1-10): ", 1, 10);

int mayor = 0;
for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        Console.Write($"Ingrese el valor para la posición [{i + 1}, {j + 1}]: ");
        int valor = ValidacionEntradas("", int.MinValue, int.MaxValue);
        if (i == 0 && j == 0)
        {
             mayor = valor;
        }
        else
        {
            if (valor > mayor)
            {
                mayor = valor;
            }
        }
    }
}

Console.WriteLine($"El numero mayor es {mayor}");