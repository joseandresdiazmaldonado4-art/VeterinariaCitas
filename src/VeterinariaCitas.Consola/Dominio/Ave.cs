namespace VeterinariaCitas.Consola.Dominio;

public sealed class Ave : Mascota
{
    private const double FactorDosis = 0.50;
    private double _envergaduraAlas;

    public Ave(string nombre, double peso, string sexo, int edad, string propietario,
        EstadoPaciente estadoPaciente, double envergaduraAlas, bool puedeVolar)
        : base(nombre, peso, sexo, edad, propietario, estadoPaciente)
    {
        EnvergaduraAlas = envergaduraAlas;
        PuedeVolar = puedeVolar;
    }

    public double EnvergaduraAlas
    {
        get => _envergaduraAlas;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(EnvergaduraAlas),
                    "La envergadura debe ser mayor que cero.");
            }

            _envergaduraAlas = value;
        }
    }

    public bool PuedeVolar { get; set; }

    public override double CalcularDosis(double dosisPorKg)
    {
        return base.CalcularDosis(dosisPorKg) * FactorDosis;
    }

    public override string MostrarInformacion()
    {
        string puedeVolar = PuedeVolar ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Ave | " +
               $"Envergadura: {EnvergaduraAlas:F2} cm | Puede volar: {puedeVolar}";
    }
}
