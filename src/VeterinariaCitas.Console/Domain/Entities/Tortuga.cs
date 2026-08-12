namespace VeterinariaCitas.Console.Domain.Entities;

public sealed class Tortuga : Mascota
{
    private const decimal FactorAjusteDosis = 0.80m;
    private string _tipoCaparazon = null!;

    public Tortuga(string nombre, int edad, decimal pesoKg, string nombrePropietario,
        string tipoCaparazon, bool esAcuatica)
        : base(nombre, edad, pesoKg, nombrePropietario)
    {
        TipoCaparazon = tipoCaparazon;
        EsAcuatica = esAcuatica;
    }

    public string TipoCaparazon
    {
        get => _tipoCaparazon;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "El tipo de caparazón no puede estar vacío.",
                    nameof(TipoCaparazon));
            }

            _tipoCaparazon = value.Trim();
        }
    }

    public bool EsAcuatica { get; set; }

    public override decimal CalcularDosis(decimal dosisBaseMgPorKg)
    {
        return base.CalcularDosis(dosisBaseMgPorKg) * FactorAjusteDosis;
    }

    public override string MostrarInformacion()
    {
        string acuatica = EsAcuatica ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Tortuga | " +
               $"Caparazón: {TipoCaparazon} | Acuática: {acuatica}";
    }
}
