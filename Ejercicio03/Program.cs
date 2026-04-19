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
        else if (valor < 0)
        {
            Console.Clear();
            Console.WriteLine($"Por favor, ingresa un número positivo.");
            esValido = false;
        }
    } while (!esValido);
    return valor;
}

int filas = ValidacionEntradas("Ingrese la cantidad de filas (1-10): ", 1, 10);
int columnas = ValidacionEntradas("Ingrese la cantidad de columnas (1-10): ", 1, 10);   

int[,] matrizSuma = new int[filas, columnas];

for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        matrizSuma[i, j] = ValidacionEntradas($"Ingrese el valor para la posición [{i + 1}, {j + 1}]: ", int.MinValue, int.MaxValue);
    }
}


Console.Clear();

int suma = 0;

for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        suma += matrizSuma[i, j];
    }
}
Console.WriteLine($"Suma total de todos los elementos de la matriz: {suma}");

Console.ReadKey();