using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.EntityFrameworkCore; // Necesario para DbUpdateException

namespace InstitutoBackend.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var problemDetails = new ProblemDetails
            {
                Instance = context.HttpContext.Request.Path,
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = context.Exception.Message
            };

            // 1. Capturamos el error de "Datos incompletos/desconocidos" (El que tienes ahora)
            if (context.Exception is InvalidOperationException && 
                context.Exception.Message.Contains("foreign key") || 
                context.Exception.Message.Contains("principal entity"))
            {
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Datos de relación inválidos o incompletos";
                problemDetails.Detail = "Estás intentando crear una relación sin proporcionar los IDs necesarios o con objetos inconsistentes.";
            }

            // 2. Capturamos errores de base de datos (IDs duplicados, claves foráneas inexistentes)
            if (context.Exception is DbUpdateException)
            {
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Error de integridad en la base de datos";
                problemDetails.Detail = "No se pudo guardar: comprueba que los IDs existen y no están duplicados.";
            }

            context.Result = new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status
            };
            context.ExceptionHandled = true;
        }
    }
}