namespace VeterinariaCitas.Console.Domain.Entities;

public sealed class Ave : Mascota
{
    private const decimal FactorAjusteDosis = 0.50m;
    private double _envergaduraAlas;

    public Ave(string nombre, int edad, decimal pesoKg, string nombrePropietario,
        double envergaduraAlas, bool puedeVolar)
        : base(nombre, edad, pesoKg, nombrePropietario)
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

    public override decimal CalcularDosis(decimal dosisBaseMgPorKg)
    {
        return base.CalcularDosis(dosisBaseMgPorKg) * FactorAjusteDosis;
    }

    public override string MostrarInformacion()
    {
        string puedeVolar = PuedeVolar ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Ave | " +
               $"Envergadura: {EnvergaduraAlas:F2} cm | Puede volar: {puedeVolar}";
    }
}
