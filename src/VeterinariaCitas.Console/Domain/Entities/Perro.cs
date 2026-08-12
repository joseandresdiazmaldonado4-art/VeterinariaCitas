namespace VeterinariaCitas.Console.Domain.Entities;

public sealed class Perro : Mascota
{
    private string _raza = null!;
    private string _tamaño = null!;

    public Perro(string nombre, int edad, decimal pesoKg, string nombrePropietario,
        string raza, string tamaño)
        : base(nombre, edad, pesoKg, nombrePropietario)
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

    public override decimal CalcularDosis(decimal dosisBaseMgPorKg)
    {
        return base.CalcularDosis(dosisBaseMgPorKg);
    }

    public override string MostrarInformacion()
    {
        return $"{base.MostrarInformacion()} | Especie: Perro | " +
               $"Raza: {Raza} | Tamaño: {Tamaño}";
    }

    private static string ValidarTexto(string valor, string nombreParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("El valor no puede estar vacío.", nombreParametro);
        }

        return valor.Trim();
    }
}
