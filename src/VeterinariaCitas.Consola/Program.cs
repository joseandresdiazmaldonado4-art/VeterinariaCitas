using System.Globalization;
using VeterinariaCitas.Consola.Dominio;

namespace VeterinariaCitas.Consola;

internal static class Program
{
    private static readonly List<Mascota> Pacientes = [];

    private static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            int opcion = LeerEntero("Seleccione una opción: ", 1, 5);

            try
            {
                switch (opcion)
                {
                    case 1:
                        RegistrarPaciente();
                        break;
                    case 2:
                        ListarPacientes();
                        break;
                    case 3:
                        CambiarEstadoPaciente();
                        break;
                    case 4:
                        CalcularDosis();
                        break;
                    case 5:
                        continuar = false;
                        Console.WriteLine("Programa finalizado.");
                        break;
                }
            }
            catch (Exception excepcion) when (
                excepcion is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine($"No fue posible completar la operación: {excepcion.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("SISTEMA DE ADMINISTRACIÓN VETERINARIA");
        Console.WriteLine("1. Registrar paciente");
        Console.WriteLine("2. Consultar pacientes");
        Console.WriteLine("3. Cambiar estado del paciente");
        Console.WriteLine("4. Calcular dosis de medicamento");
        Console.WriteLine("5. Salir");
    }

    private static void RegistrarPaciente()
    {
        Console.WriteLine("Tipos de mascota");
        Console.WriteLine("1. Perro");
        Console.WriteLine("2. Gato");
        Console.WriteLine("3. Ave");
        Console.WriteLine("4. Tortuga");

        int tipo = LeerEntero("Seleccione el tipo de mascota: ", 1, 4);
        string nombre = LeerTexto("Nombre: ");
        double peso = LeerDoublePositivo("Peso en kilogramos: ");
        string sexo = LeerTexto("Sexo: ");
        int edad = LeerEntero("Edad: ", 0);
        string propietario = LeerTexto("Propietario: ");
        EstadoPaciente estado = LeerEstado();

        Mascota paciente = tipo switch
        {
            1 => new Perro(
                nombre,
                peso,
                sexo,
                edad,
                propietario,
                estado,
                LeerTexto("Raza: "),
                LeerTexto("Tamaño: ")),
            2 => new Gato(
                nombre,
                peso,
                sexo,
                edad,
                propietario,
                estado,
                LeerTexto("Raza: "),
                LeerBooleano("¿Está esterilizado?")),
            3 => new Ave(
                nombre,
                peso,
                sexo,
                edad,
                propietario,
                estado,
                LeerDoublePositivo("Envergadura de alas en centímetros: "),
                LeerBooleano("¿Puede volar?")),
            4 => new Tortuga(
                nombre,
                peso,
                sexo,
                edad,
                propietario,
                estado,
                LeerTexto("Tipo de caparazón: "),
                LeerBooleano("¿Es acuática?")),
            _ => throw new InvalidOperationException("Tipo de mascota no válido.")
        };

        Pacientes.Add(paciente);
        Console.WriteLine($"Paciente registrado con el código {paciente.CodigoUnico}.");
    }

    private static void ListarPacientes()
    {
        if (Pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        foreach (Mascota paciente in Pacientes)
        {
            Console.WriteLine(paciente.MostrarInformacion());
        }
    }

    private static void CambiarEstadoPaciente()
    {
        Mascota paciente = BuscarPaciente();
        paciente.CambiarEstado();
        Console.WriteLine($"Nuevo estado de {paciente.Nombre}: {paciente.EstadoPaciente}.");
    }

    private static void CalcularDosis()
    {
        Mascota paciente = BuscarPaciente();
        double dosisPorKg = LeerDoublePositivo("Dosis recomendada en mg/kg: ");
        double dosisTotal = paciente.CalcularDosis(dosisPorKg);

        Console.WriteLine($"Dosis calculada para {paciente.Nombre}: {dosisTotal:F2} mg.");
    }

    private static Mascota BuscarPaciente()
    {
        string codigo = LeerTexto("Código único del paciente: ");
        Mascota? paciente = Pacientes.FirstOrDefault(
            elemento => elemento.CodigoUnico.Equals(
                codigo,
                StringComparison.OrdinalIgnoreCase));

        return paciente ?? throw new InvalidOperationException(
            "No se encontró un paciente con ese código.");
    }

    private static EstadoPaciente LeerEstado()
    {
        Console.WriteLine("Estado del paciente");
        Console.WriteLine("1. Sano");
        Console.WriteLine("2. Enfermo");

        return LeerEntero("Seleccione el estado: ", 1, 2) == 1
            ? EstadoPaciente.Sano
            : EstadoPaciente.Enfermo;
    }

    private static bool LeerBooleano(string mensaje)
    {
        Console.WriteLine(mensaje);
        Console.WriteLine("1. Sí");
        Console.WriteLine("2. No");
        return LeerEntero("Seleccione una opción: ", 1, 2) == 1;
    }

    private static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? valor = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                return valor.Trim();
            }

            Console.WriteLine("El valor no puede estar vacío.");
        }
    }

    private static int LeerEntero(string mensaje, int minimo, int? maximo = null)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            bool esValido = int.TryParse(entrada, out int valor) &&
                            valor >= minimo &&
                            (!maximo.HasValue || valor <= maximo.Value);

            if (esValido)
            {
                return valor;
            }

            string rango = maximo.HasValue
                ? $"entre {minimo} y {maximo.Value}"
                : $"mayor o igual que {minimo}";

            Console.WriteLine($"Ingrese un número entero {rango}.");
        }
    }

    private static double LeerDoublePositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            bool esValido = double.TryParse(
                entrada,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double valor);

            if (!esValido && entrada is not null)
            {
                esValido = double.TryParse(
                    entrada.Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out valor);
            }

            if (esValido && valor > 0)
            {
                return valor;
            }

            Console.WriteLine("Ingrese un número mayor que cero.");
        }
    }
}
