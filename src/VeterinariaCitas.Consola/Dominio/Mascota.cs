using System.Security.Cryptography;

namespace VeterinariaCitas.Consola.Dominio;

public abstract class Mascota
{
    private const int LongitudCodigo = 8;
    private const string CaracteresPermitidos = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private string _nombre = null!;
    private double _peso;
    private string _sexo = null!;
    private int _edad;
    private string _propietario = null!;
    private readonly string _codigoUnico;
    private EstadoPaciente _estadoPaciente;

    protected Mascota(
        string nombre,
        double peso,
        string sexo,
        int edad,
        string propietario,
        EstadoPaciente estadoPaciente)
    {
        _codigoUnico = GenerarCodigoUnico();
        Nombre = nombre;
        Peso = peso;
        Sexo = sexo;
        Edad = edad;
        Propietario = propietario;
        _estadoPaciente = estadoPaciente;
    }

    public string Nombre
    {
        get => _nombre;
        set => _nombre = ValidarTexto(value, nameof(Nombre));
    }

    public double Peso
    {
        get => _peso;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Peso),
                    "El peso debe ser mayor que cero.");
            }

            _peso = value;
        }
    }

    public string Sexo
    {
        get => _sexo;
        set => _sexo = ValidarTexto(value, nameof(Sexo));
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

    public string Propietario
    {
        get => _propietario;
        set => _propietario = ValidarTexto(value, nameof(Propietario));
    }

    public string CodigoUnico => _codigoUnico;

    public EstadoPaciente EstadoPaciente => _estadoPaciente;

    public virtual double CalcularDosis(double dosisPorKg)
    {
        if (dosisPorKg <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dosisPorKg),
                "La dosis por kilogramo debe ser mayor que cero.");
        }

        return Peso * dosisPorKg;
    }

    public virtual void CambiarEstado()
    {
        _estadoPaciente = _estadoPaciente == EstadoPaciente.Sano
            ? EstadoPaciente.Enfermo
            : EstadoPaciente.Sano;
    }

    public virtual string MostrarInformacion()
    {
        return $"Código: {CodigoUnico} | Nombre: {Nombre} | Peso: {Peso:F2} kg | " +
               $"Sexo: {Sexo} | Edad: {Edad} | Propietario: {Propietario} | " +
               $"Estado: {EstadoPaciente}";
    }

    protected static string ValidarTexto(string valor, string nombreParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException(
                "El valor no puede estar vacío.",
                nombreParametro);
        }

        return valor.Trim();
    }

    private static string GenerarCodigoUnico()
    {
        Span<char> codigo = stackalloc char[LongitudCodigo];

        for (int indice = 0; indice < codigo.Length; indice++)
        {
            int posicion = RandomNumberGenerator.GetInt32(CaracteresPermitidos.Length);
            codigo[indice] = CaracteresPermitidos[posicion];
        }

        return new string(codigo);
    }
}
