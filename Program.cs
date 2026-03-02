using System;

namespace control_iterativo;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===Registro de calificaciones===");

        int[] calificaciones = { 72, 85, 91, 60, 43, 78, 95, 55, 88, 67 };

        // 2. Ascendente: imprime posición y calificación
        Console.WriteLine("\nListado ascendente:");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
        }

        // 3. Descendente: desde última hasta la primera
        Console.WriteLine("\nListado descendente:");
        for (int i = calificaciones.Length - 1; i >= 0; i--)
        {
            Console.WriteLine($"Estudiante {i + 1}: {calificaciones[i]}");
        }

        // 4. foreach para suma y promedio
        int suma = 0;
        foreach (int nota in calificaciones)
        {
            suma += nota;
        }
        double promedio = (double)suma / calificaciones.Length;
        Console.WriteLine($"\nSuma total: {suma}");
        Console.WriteLine($"Promedio: {promedio:F2}");

        // 5. for con incremento de 2 para índices pares
        Console.WriteLine("\nÍndices pares:");
        for (int i = 0; i < calificaciones.Length; i += 2)
        {
            Console.WriteLine($"Posición par: {calificaciones[i]}");
        }

        // 1. Sistema de acceso con while
        int intentos = 0;
        string clave = "sena2025";
        bool acceso = false;

        while (intentos < 3 && !acceso)
        {
            Console.Write("Ingrese la clave: ");
            string entrada = Console.ReadLine();
            if (entrada == clave)
            {
                acceso = true;
                break;
            }
            intentos++;
        }

        if (acceso)
            Console.WriteLine("Acceso concedido.");
        else
            Console.WriteLine("Acceso bloqueado.");

        // 2. Menú con do-while
        int opcion;
        do
        {
            Console.WriteLine("\n1. Ver promedio del grupo");
            Console.WriteLine("2. Ver calificación más alta");
            Console.WriteLine("3. Salir");
            Console.Write("Selecciona una opción: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out opcion))
                opcion = -1;

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Promedio: {promedio:F2}");
                    break;
                case 2:
                    int max = calificaciones[0];
                    for (int j = 1; j < calificaciones.Length; j++)
                        if (calificaciones[j] > max)
                            max = calificaciones[j];
                    Console.WriteLine($"Calificación más alta: {max}");
                    break;
                case 3:
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }
        } while (opcion != 3);

        // ---------- Nuevas tareas con break y continue ----------

        // 1. for con break para primera calificación reprobatoria (<60)
        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 60)
            {
                Console.WriteLine($"Primera calificación reprobatoria {i + 1}: {calificaciones[i]}");
                break;
            }
        }

        // 2. foreach con continue para solo aprobatorias (>=60)
        int contadorAprobados = 0;
        Console.WriteLine("\nCalificaciones aprobadas:");
        foreach (int nota in calificaciones)
        {
            if (nota < 60)
                continue;
            Console.WriteLine(nota);
            contadorAprobados++;
        }
        Console.WriteLine($"Estudiantes aprobados: {contadorAprobados}");

        // 3. for con break y continue combinados
        Console.WriteLine("\nProcesando calificaciones con break/continue:");
        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 70)
                continue; // saltar menores a 70
            if (calificaciones[i] >= 95)
            {
                Console.WriteLine("Se encontró calificación >= 95, deteniendo recorrido.");
                break;
            }
            Console.WriteLine($"Calificación procesada: {calificaciones[i]}");
        }
    }
}