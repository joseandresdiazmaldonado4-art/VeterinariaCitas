namespace VeterinariaCitas.Consola.Dominio;

public sealed class Perro : Mascota
{
    private string _raza = null!;
    private string _tamaño = null!;

    public Perro(string nombre, double peso, string sexo, int edad, string propietario,
        EstadoPaciente estadoPaciente, string raza, string tamaño)
        : base(nombre, peso, sexo, edad, propietario, estadoPaciente)
    {
        Raza = raza;
        Tamaño = tamaño;
    }

    public string Raza
    {
        get => _raza;
        set => _raza = ValidarTexto(value, nameof(Raza));
    }

    public string Tamaño
    {
        get => _tamaño;
        set => _tamaño = ValidarTexto(value, nameof(Tamaño));
    }

    public override double CalcularDosis(double dosisPorKg)
    {
        return base.CalcularDosis(dosisPorKg);
    }

    public override string MostrarInformacion()
    {
        return $"{base.MostrarInformacion()} | Especie: Perro | " +
               $"Raza: {Raza} | Tamaño: {Tamaño}";
    }
}
