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
    } while (!esValido);
    return valor;
}
int filas = ValidacionEntradas("Ingrese la cantidad de filas (1-10): ", 1, 10);
int columnas = ValidacionEntradas("Ingrese la cantidad de columnas (1-10): ", 1, 10);

int[,] matriz = new int[filas, columnas];

for (int i = 0; i < filas; i++)
{
    for (int j = 0; j < columnas; j++)
    {
        matriz[i, j] = ValidacionEntradas($"Ingrese el valor para la posición [{i + 1}, {j + 1}]: ", int.MinValue, int.MaxValue);
    }
}
Console.Clear();

int filaSeleccionada = ValidacionEntradas("Matriz llenada\n¿Qué fila desea recorrer?: ", 0, (filas) -1);

for (int i = 0;i <= filaSeleccionada; i++)
{
    if (i == filaSeleccionada)
    {
        for (int j = 0; j < columnas; j++)
        {
            Console.Write($"{matriz[i, j],5} ");
        }
    }
}