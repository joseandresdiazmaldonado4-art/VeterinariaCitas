namespace VeterinariaCitas.Consola.Dominio;

public sealed class Tortuga : Mascota
{
    private const double FactorDosis = 0.80;
    private string _tipoCaparazon = null!;

    public Tortuga(string nombre, double peso, string sexo, int edad, string propietario,
        EstadoPaciente estadoPaciente, string tipoCaparazon, bool esAcuatica)
        : base(nombre, peso, sexo, edad, propietario, estadoPaciente)
    {
        TipoCaparazon = tipoCaparazon;
        EsAcuatica = esAcuatica;
    }

    public string TipoCaparazon
    {
        get => _tipoCaparazon;
        set => _tipoCaparazon = ValidarTexto(value, nameof(TipoCaparazon));
    }

    public bool EsAcuatica { get; set; }

    public override double CalcularDosis(double dosisPorKg)
    {
        return base.CalcularDosis(dosisPorKg) * FactorDosis;
    }

    public override string MostrarInformacion()
    {
        string acuatica = EsAcuatica ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Tortuga | " +
               $"Caparazón: {TipoCaparazon} | Acuática: {acuatica}";
    }
}
