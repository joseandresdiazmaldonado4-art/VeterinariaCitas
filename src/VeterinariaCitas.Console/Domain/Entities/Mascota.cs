using System.Security.Cryptography;

namespace VeterinariaCitas.Console.Domain.Entities;

public abstract class Mascota
{
    private const int LongitudCodigo = 8;
    private const string CaracteresPermitidos = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private string _nombre = null!;
    private int _edad;
    private decimal _pesoKg;
    private string _nombrePropietario = null!;

    protected Mascota(string nombre, int edad, decimal pesoKg, string nombrePropietario)
    {
        Codigo = GenerarCodigo();
        Nombre = nombre;
        Edad = edad;
        PesoKg = pesoKg;
        NombrePropietario = nombrePropietario;
    }

    public string Codigo { get; }

    public string Nombre
    {
        get => _nombre;
        set => _nombre = ValidarTexto(value, nameof(Nombre));
    }

    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Edad),
                    "La edad no puede ser negativa.");
            }

            _edad = value;
        }
    }

    public decimal PesoKg
    {
        get => _pesoKg;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(PesoKg),
                    "El peso debe ser mayor que cero.");
            }

            _pesoKg = value;
        }
    }

    public string NombrePropietario
    {
        get => _nombrePropietario;
        set => _nombrePropietario = ValidarTexto(value, nameof(NombrePropietario));
    }

    public virtual decimal CalcularDosis(decimal dosisBaseMgPorKg)
    {
        if (dosisBaseMgPorKg <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dosisBaseMgPorKg),
                "La dosis base debe ser mayor que cero.");
        }

        return dosisBaseMgPorKg * PesoKg;
    }

    public virtual string MostrarInformacion()
    {
        return $"Código: {Codigo} | Nombre: {Nombre} | " +
               $"Edad: {Edad} | Peso: {PesoKg:F2} kg | " +
               $"Propietario: {NombrePropietario}";
    }

    private static string GenerarCodigo()
    {
        Span<char> codigo = stackalloc char[LongitudCodigo];

        for (int indice = 0; indice < codigo.Length; indice++)
        {
            int posicion = RandomNumberGenerator.GetInt32(CaracteresPermitidos.Length);
            codigo[indice] = CaracteresPermitidos[posicion];
        }

        return new string(codigo);
    }

    private static string ValidarTexto(string valor, string nombreParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException(
                "El valor no puede estar vacío.",
                nombreParametro);
        }

        return valor.Trim();
    }
}
