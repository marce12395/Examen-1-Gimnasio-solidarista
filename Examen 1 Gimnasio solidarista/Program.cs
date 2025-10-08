using System;

// membresías
const int BASICA = 1;
const int PREMIUM = 2;

// precios de membresías
const int PRECIOBASICA = 5000;
const int PRECIOPREMIUM = 10000;

// Vector de nombres de membresías 
string[] membresias = { "Basica", "Premium" };

// Tamaño de la transacciones 
int tam = 6;

// Matriz de transacciones tipo monto  y estado
int[,] transacciones = new int[tam, 3];
int totalTransacciones = 0;

// Muestra el catálogo de membresías con precios
void mostrarCatalogo()
{
    Console.WriteLine("Catálogo de Membresias");
    Console.WriteLine($"La membresia basica tiene un costo de: {PRECIOBASICA}");
    Console.WriteLine($"La membresia premium tiene un costo de: {PRECIOPREMIUM}");
}

// Registra una nueva transaccion 
void registrarMatricula()
{
    if (totalTransacciones >= tam)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("No se pueden registrar mas transacciones");
        Console.ForegroundColor = ConsoleColor.White;
        return;
    }

    mostrarCatalogo();
    Console.Write("Seleccione el tipo de membresia (1=Basica, 2=Premium): ");
    int tipoUsuario = int.Parse(Console.ReadLine());

    int tipo = tipoUsuario - 1; // Se resta ya que el vector empieza en 0

    int monto;
    if (tipoUsuario == BASICA)
    {
        monto = PRECIOBASICA;
    }
    else
    {
        monto = PRECIOPREMIUM;
    }

    Console.Write("Ingrese el estado de la transaccion (0=Cancelado, 1=Activo, 2=Finalizado): ");
    int estado = int.Parse(Console.ReadLine());

    transacciones[totalTransacciones, 0] = tipo;
    transacciones[totalTransacciones, 1] = monto;
    transacciones[totalTransacciones, 2] = estado;

    totalTransacciones++;

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Transacción registrada correctamente.");
    Console.ForegroundColor = ConsoleColor.White;
}

// Muestra todas las transacciones registradas
void mostrarTransacciones()
{
    Console.WriteLine("Transacciones Registradas");
    for (int i = 0; i < totalTransacciones; i++)
    {
        int tipo = transacciones[i, 0];
        int monto = transacciones[i, 1];
        int estado = transacciones[i, 2];

        string estados; // escribe el estado 
        if (estado == 0)
        {
            estados = "Cancelado";
        }
        else if (estado == 1)
        {
            estados = "Activo";
        }
        else
        {
            estados = "Finalizado";
        }

        Console.WriteLine($"{i + 1}: {membresias[tipo]}, Monto: {monto}, Estado: {estados}");
    }
}

// Menú principal
void menu()
{
    int opcion;
    do
    {
        Console.WriteLine("Menú Principal del Gimnasio Solidarista ");
        Console.WriteLine("1. Ver membresías disponibles");
        Console.WriteLine("2. Registrar matricula");
        Console.WriteLine("3. Ver todas las transacciones");
        Console.WriteLine("4. Salir");
        Console.Write("Seleccione una opción: ");
        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                mostrarCatalogo();
                break;
            case 2:
                registrarMatricula();
                break;
            case 3:
                mostrarTransacciones();
                break;
            case 4:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Gracias por usar el sistema.");
                Console.ForegroundColor = ConsoleColor.White;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opción invalida.");
                Console.ForegroundColor = ConsoleColor.White;
                break;
        }

    } while (opcion != 4);
}

// Inicia el programa
menu();
