namespace VeterinariaCitas.Consola.Dominio;

public sealed class Gato : Mascota
{
    private const double FactorDosis = 0.90;
    private string _raza = null!;

    public Gato(string nombre, double peso, string sexo, int edad, string propietario,
        EstadoPaciente estadoPaciente, string raza, bool esEsterilizado)
        : base(nombre, peso, sexo, edad, propietario, estadoPaciente)
    {
        Raza = raza;
        EsEsterilizado = esEsterilizado;
    }

    public string Raza
    {
        get => _raza;
        set => _raza = ValidarTexto(value, nameof(Raza));
    }

    public bool EsEsterilizado { get; set; }

    public override double CalcularDosis(double dosisPorKg)
    {
        return base.CalcularDosis(dosisPorKg) * FactorDosis;
    }

    public override string MostrarInformacion()
    {
        string esterilizado = EsEsterilizado ? "Sí" : "No";
        return $"{base.MostrarInformacion()} | Especie: Gato | " +
               $"Raza: {Raza} | Esterilizado: {esterilizado}";
    }
}
