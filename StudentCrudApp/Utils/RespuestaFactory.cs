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

        public static Respuesta<T> FailAction<T>(string action, string fieldName) => new()
        {
            Titulo = "Error",
            Mensaje = $"Ocurrio un error al {action} el {fieldName}",
            Status = 400,
            Contenido = default
        };

        public static Respuesta<T> FailStudentNotFound<T>(int id) => new()
        {
            Titulo = "Error",
            Mensaje = $"No se encontro al estudiante con la ID: {id}",
            Status = 404,
            Contenido = default
        };

        public static Respuesta<T> FailIdNotFound<T>(int id, string fieldName) => new()
        {
            Titulo = "Error",
            Mensaje = $"No se encontro el {fieldName} con la ID: {id}",
            Status = 404,
            Contenido = default
        };

    }

}
