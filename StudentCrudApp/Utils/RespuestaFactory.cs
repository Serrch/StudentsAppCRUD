using StudentCrudApp.Models;

namespace StudentCrudApp.Utils
{
    public static class RespuestaFactory
    {
        public static Respuesta<T> Ok<T>(string mensaje, T contenido) => new()
        {
            Titulo = "Éxito",
            Mensaje = mensaje,
            Status = 200,
            Contenido = contenido
        };

        public static Respuesta<object> Ok(string mensaje) => new()
        {
            Titulo = "Éxito",
            Mensaje = mensaje,
            Status = 200,
            Contenido = null
        };

        public static Respuesta<T> Fail<T>(string mensaje, int status) => new()
        {
            Titulo = "Error",
            Mensaje = mensaje,
            Status = status,
            Contenido = default
        };

        public static Respuesta<object> Fail(string mensaje, int status) => new()
        {
            Titulo = "Error",
            Mensaje = mensaje,
            Status = status,
            Contenido = null
        };

        public static Respuesta<T> FailAction<T>(string action, string fieldName, int status) => new()
        {
            Titulo = "Error",
            Mensaje = $"Error al {action} en {fieldName}",
            Status = status,
            Contenido = default
        };

        public static Respuesta<object> FailAction(string action, string fieldName, int status) => new()
        {
            Titulo = "Error",
            Mensaje = $"Error al {action} en {fieldName}",
            Status = status,
            Contenido = null
        };


    }
    public class VoidResult { }

}
