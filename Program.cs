// Registro de Mantenimiento — Proyecto de portafolio
// Registra mantenimientos preventivos y correctivos de equipos de cómputo
// (fecha, equipo, tipo, descripción y técnico) y guarda el historial
// en un archivo CSV para consultarlo después.
// Autor: Luis Mario Medina Bucio (sosirojos-star)
// Lenguaje: C# (.NET 8). Sin dependencias externas.

const string ArchivoCsv = "mantenimientos.csv";
const char Separador = ';';

if (!File.Exists(ArchivoCsv))
{
    File.WriteAllText(ArchivoCsv, "Fecha;Equipo;Tipo;Descripcion;Tecnico" + Environment.NewLine);
}

while (true)
{
    Console.Clear();
    Console.WriteLine("============================================");
    Console.WriteLine("   REGISTRO DE MANTENIMIENTOS - Versión 1.0");
    Console.WriteLine("============================================");
    Console.WriteLine("1. Registrar mantenimiento");
    Console.WriteLine("2. Ver historial completo");
    Console.WriteLine("3. Buscar mantenimientos por equipo");
    Console.WriteLine("4. Salir");
    Console.WriteLine("--------------------------------------------");
    Console.Write("Elige una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            RegistrarMantenimiento();
            break;
        case "2":
            MostrarHistorial(null);
            break;
        case "3":
            BuscarPorEquipo();
            break;
        case "4":
            Console.WriteLine("Saliendo... ¡Gracias!");
            return;
        default:
            Console.WriteLine("Opción no válida. Presiona Enter para continuar.");
            Console.ReadLine();
            break;
    }
}

void RegistrarMantenimiento()
{
    Console.Clear();
    Console.WriteLine("===== REGISTRAR MANTENIMIENTO =====");
    Console.WriteLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
    Console.WriteLine();

    Console.Write("Equipo (ej. PC-Recepción, Laptop-05): ");
    string equipo = PedirTexto("el nombre del equipo");

    Console.WriteLine("Tipo de mantenimiento:");
    Console.WriteLine("  1. Preventivo (limpieza, revisión, actualización)");
    Console.WriteLine("  2. Correctivo (reparación de una falla)");
    Console.Write("Elige 1 o 2: ");
    string tipo = Console.ReadLine() == "2" ? "Correctivo" : "Preventivo";

    Console.Write("Descripción del trabajo realizado: ");
    string descripcion = PedirTexto("la descripción del trabajo");

    Console.Write("Técnico que realizó el mantenimiento: ");
    string tecnico = PedirTexto("el nombre del técnico");

    string linea = string.Join(Separador,
        DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        Limpiar(equipo),
        tipo,
        Limpiar(descripcion),
        Limpiar(tecnico));

    File.AppendAllText(ArchivoCsv, linea + Environment.NewLine);

    Console.WriteLine();
    Console.WriteLine("Mantenimiento registrado correctamente.");
    Console.WriteLine("Presiona Enter para volver al menú...");
    Console.ReadLine();
}

void MostrarHistorial(string? filtroEquipo)
{
    Console.Clear();
    Console.WriteLine("===== HISTORIAL DE MANTENIMIENTOS =====");
    Console.WriteLine();

    string[] lineas = File.ReadAllLines(ArchivoCsv);
    var registros = lineas.Skip(1).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();

    if (!string.IsNullOrWhiteSpace(filtroEquipo))
    {
        registros = registros
            .Where(l => l.Split(Separador).Length > 1
                && l.Split(Separador)[1].Contains(filtroEquipo, StringComparison.OrdinalIgnoreCase))
            .ToList();
        Console.WriteLine($"Filtro por equipo: {filtroEquipo}");
        Console.WriteLine();
    }

    if (registros.Count == 0)
    {
        Console.WriteLine("No hay mantenimientos registrados.");
    }
    else
    {
        Console.WriteLine($"Total de registros: {registros.Count}");
        Console.WriteLine(new string('-', 70));
        int numero = 1;
        foreach (string registro in registros)
        {
            string[] campos = registro.Split(Separador);
            if (campos.Length < 5)
            {
                continue;
            }

            Console.WriteLine($"{numero}. [{campos[0]}] {campos[1]} - {campos[2]}");
            Console.WriteLine($"   Trabajo: {campos[3]}");
            Console.WriteLine($"   Técnico: {campos[4]}");
            Console.WriteLine();
            numero++;
        }
    }

    Console.WriteLine("Presiona Enter para volver al menú...");
    Console.ReadLine();
}

void BuscarPorEquipo()
{
    Console.Clear();
    Console.WriteLine("===== BUSCAR POR EQUIPO =====");
    Console.Write("Escribe el nombre del equipo (o parte de él): ");
    string? filtro = Console.ReadLine();
    MostrarHistorial(filtro);
}

string PedirTexto(string queFalta)
{
    while (true)
    {
        string? texto = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto.Trim();
        }

        Console.Write($"No puede estar vacío. Escribe {queFalta}: ");
    }
}

string Limpiar(string texto) => texto.Replace(Separador, ',').Replace(Environment.NewLine, " ").Trim();
