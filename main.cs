// Clases.cs
using System;

public class MiembroDeLaComunidad
{
    public string Nombre { get; set; }
    public string Cedula { get; set; }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre}, Cédula: {Cedula}");
    }
}

public class Empleado : MiembroDeLaComunidad
{
    public string Cargo { get; set; }
}

public class Docente : Empleado
{
    public string Materia { get; set; }
}

public class Administrativo : Empleado
{
    public string Departamento { get; set; }
}

public class Administrador : Docente
{
    public string AreaAdministrada { get; set; }
}

public class Maestro : Docente
{
    public string Nivel { get; set; }
}

public class Estudiante : MiembroDeLaComunidad
{
    public string Matricula { get; set; }
}

public class ExAlumno : MiembroDeLaComunidad
{
    public int AñoGraduacion { get; set; }
}

class Program
{
    static void Main()
    {
        Maestro m = new Maestro();
        m.Nombre = "Ana";
        m.Cedula = "001-0000000-1";
        m.Cargo = "Docente";
        m.Materia = "Matemática";
        m.Nivel = "Secundario";

        m.MostrarDatos();
        Console.WriteLine($"Cargo: {m.Cargo}, Materia: {m.Materia}, Nivel: {m.Nivel}");

        Estudiante e = new Estudiante { Nombre = "Luis", Cedula = "002-0000000-2", Matricula = "2026-001" };
        e.MostrarDatos();
        Console.WriteLine($"Matrícula: {e.Matricula}");
    }
}

