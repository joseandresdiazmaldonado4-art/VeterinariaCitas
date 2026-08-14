# Sistema de administración veterinaria

Aplicación de consola desarrollada en C# para registrar pacientes de una veterinaria, consultar su información, actualizar su estado clínico y calcular dosis de medicamentos según la especie.

## Funcionalidades

- Registro de perros, gatos, aves y tortugas.
- Generación automática de códigos alfanuméricos de ocho caracteres.
- Consulta de pacientes registrados.
- Cambio de estado entre sano y enfermo.
- Cálculo polimórfico de dosis por especie.
- Validación de entradas de consola.
- Manejo controlado de excepciones.

## Principios de programación orientada a objetos

- Abstracción mediante la clase base `Mascota`.
- Encapsulamiento mediante campos privados y propiedades validadas.
- Herencia en las clases `Perro`, `Gato`, `Ave` y `Tortuga`.
- Polimorfismo mediante la sobrescritura de `CalcularDosis` y `MostrarInformacion`.

## Estructura

```text
VeterinariaCitas/
├── src/
│   └── VeterinariaCitas.Consola/
│       ├── Dominio/
│       │   ├── EstadoPaciente.cs
│       │   ├── Mascota.cs
│       │   ├── Perro.cs
│       │   ├── Gato.cs
│       │   ├── Ave.cs
│       │   └── Tortuga.cs
│       ├── Program.cs
│       └── VeterinariaCitas.Consola.csproj
├── .gitignore
├── README.md
└── VeterinariaCitas.slnx
```

## Requisitos

- .NET SDK 10.0 o posterior.
- Git para el control de versiones.

## Compilación y ejecución

```powershell
dotnet restore
dotnet build
dotnet run --project src/VeterinariaCitas.Consola/VeterinariaCitas.Consola.csproj
```

## Factores de ajuste de dosis

| Especie | Factor |
| --- | ---: |
| Perro | 100 % |
| Gato | 90 % |
| Ave | 50 % |
| Tortuga | 80 % |

La dosis total se calcula multiplicando el peso del paciente por la dosis recomendada en mg/kg y aplicando el factor correspondiente a su especie.

## Autor

José Andrés Díaz Maldonado
