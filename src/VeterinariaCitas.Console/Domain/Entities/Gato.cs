namespace VeterinariaCitas.Console.Domain.Entities;

public sealed class Gato : Mascota
{
    private const decimal FactorAjusteDosis = 0.90m;
    private string _raza = null!;

    public Gato(string nombre, int edad, decimal pesoKg, string nombrePropietario,
        string raza, bool esEsterilizado)
        : base(nombre, edad, pesoKg, nombrePropietario)
    {
        Raza = raza;
        EsEsterilizado = esEsterilizado;
    }

    public string Raza
    {
        get => _raza;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La raza no puede estar vacía.", nameof(Raza));
            }

            _raza = value.Trim();
        }
    }

    public bool EsEsterilizado { get; set; }

    public override decimal CalcularDosis(decimal dosisBaseMgPorKg)
    {
        return base.CalcularDosis(dosisBaseMgPorKg) * FactorAjusteDosis;
    }

    public override string MostrarInformacion()
    {
        string esterilizado = EsEsterilizado ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Gato | " +
               $"Raza: {Raza} | Esterilizado: {esterilizado}";
    }
}
