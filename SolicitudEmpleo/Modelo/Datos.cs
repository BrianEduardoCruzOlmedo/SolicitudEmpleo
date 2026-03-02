using System.ComponentModel.DataAnnotations;

namespace SolicitudEmpleo.Modelo
{
    public class Datos
    {
        public Head head { get; set; }
        public Datos_Personales datos_Personales { get; set; }
        public Documentacion documentacion { get; set; }
        public Estado_de_Salud_y_Habitos_Personales estado_De_Salud { get; set; }
        public Datos_Familiares datos_Familiares { get; set; }
        public Escolaridad escolaridad { get; set; }

    }
    public class Head
    {
        public string Puesto_que_Solicita { get; set; }
        public string Fecha_de_Solicitud { get; set; }
        public string Sueldo_Mensual_Deseado { get; set; }
        public string Sueldo_Mensual_Aprobado { get; set; }
        public string Fecha_de_Contratacion { get; set; }

        public IFormFile FotoFile { get; set; }
        public string Foto { get; set; }
    }
    public class Datos_Personales
    {
        public string Nombres { get; set; }
        public string Apellido_Paterno { get; set; }
        public string Apellido_Materno { get; set; }
        public int Edad { get; set; }
        public string Sexo { get; set; }
        public string Domicilio { get; set; }
        public string Colonia { get; set; }
        public string Codigo_Postal { get; set; }
        public string Alcaldia_o_Muncipio { get; set; }
        public double Peso { get; set; }
        public double Estatura { get; set; }
        public string Lugar_de_Nacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public DateOnly Fecha_de_Nacimiento { get; set; }
        public int Telefono { get; set; }
        public int Telefono_Celular { get; set; }
        public string Vive_con { get; set; }
        public string Estado_Civil { get; set; }
        public string Correo_Electronico { get; set; }
        public Personas_que_dependan_de_usted Personas_que_dependan_de_usted { get; set; }
        public string? Facebook { get; set; }
        public string? Twitter { get; set; }
        public string? Instagram { get; set; }

    }
    public class Documentacion
    {
        public string CURP { get; set; }
        public string AFORE { get; set; }
        public string RFC { get; set; }
        public string NSS { get; set; }
        public string Cartilla_Militar_No { get; set; }
        public string Pasaporte_No { get; set; }
        public bool Licencia_de_Conducir { get; set; }
        public string? Tipo_de_Licencia { get; set; }
        public string? Numero_de_Licencia { get; set; }
        public DateOnly Vigencia_de_Licencia { get; set; }
        [Display(Name = "Siendo extranjero, ¿Que documentos le permite trabajar en el pais?")]
        public string Documentos { get; set; }

    }
    public class Estado_de_Salud_y_Habitos_Personales
    {
        public string Estado_Actual { get; set; } // Bueno, Regular, Malo
        public bool Padece_Enfermedad_Cronica { get; set; }
        public string? Explique_Enfermedad { get; set; }
        public string? Deporte_que_Practica { get; set; }
        public string? Pertenencia_Club_Social { get; set; }
        public string? Pasatiempo_Favorito { get; set; }
        public string? Meta_en_la_Vida { get; set; }
    }
    public class Datos_Familiares
    {
        public List<Familiar> Integrantes { get; set; } = new();
    }
    public class Escolaridad
    {
        public List<GradoEscolar> Historial { get; set; } = new();
        public string Estudio_Actual_Escuela { get; set; }
        public string Horario { get; set; }
        public string Curso_o_Carrera { get; set; }
        public string Grado { get; set; }
    }

    public class GradoEscolar
    {
        public string Nivel { get; set; } // Primaria, Secundaria, etc.
        public string Nombre_Escuela { get; set; }
        public string Direccion { get; set; }
        public string Fecha_Inicio_Fin { get; set; }
        public int Anios { get; set; }
        public string Titulo_Recibido { get; set; }
    }
    public class Familiar
    {
        public string Parentesco { get; set; } // Padre, Madre, Esposa
        public string Nombre { get; set; }
        public bool Vive { get; set; }
        public bool Finado { get; set; }
        public int Edad { get; set; }
        public string Domicilio { get; set; }
        public string Ocupacion { get; set; }
    }
    public enum Estado_de_Salud
    {
        Bueno,
        Regular,
        Malo
    }
    public class Personas_que_dependan_de_usted
    {
        public bool Hijos { get; set; }
        public bool Conyuge { get; set; }
        public bool Padres { get; set; }
        public bool Otros { get; set; }
    }
    public enum Sexo
    {
        Masculino,
        Femenino,
    }
    public enum Vive_con
    {
        Sus_padres,
        Su_Familia,
        Parientes,
        Solo
    }
    public enum EstadoCivil
    {
        Soltero,
        Casado,
        Otro,
    }

}