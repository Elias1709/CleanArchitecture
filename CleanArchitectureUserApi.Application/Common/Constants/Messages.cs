using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureUserApi.Application.Common.Constants
{
    public static class Messages
    {
        public const string ResourceCreated = "Registro creado correctamente.";

        public const string ResourceNoCreated = "No se pudo realizar el registro.";

        public const string ResourceUpdated = "Registro actualizado correctamente.";

        public const string ResourceDeleted = "Registro eliminado correctamente.";

        public const string ResourceFound = "Registro obtenido correctamente.";

        public const string ResourcesFound = "Registros obtenidos correctamente.";

        public const string ResourceNotFound = "Registro no encontrado.";

        public const string InvalidCredentials = "Credenciales inválidas.";

        public const string LoginSuccess = "Inicio de sesión exitoso.";        

        public const string RoleAssigned = "Rol asignado correctamente.";

        public const string RoleNoAssigned = "No fue posible asignar el rol.";

        public const string RoleRemoved = "Rol eliminado correctamente.";

        public const string RoleNoRemoved = "No fue posible eliminar el rol.";

        public const string Unauthorized = "No se proporcionó un token válido.";

        public const string Forbidden = "No tiene permisos para acceder a este recurso.";

        public const string ValidationError = "Los datos enviados no son válidos.";

        public const string ResourceAlreadyExists = "El registro ya existe.";

        public const string OperationSuccessful = "Operación realizada correctamente.";

        public const string InternalServerError = "Ha ocurrido un error interno.";

        public const string ResourceHasDependencies = "No es posible eliminar el registro porque tiene información asociada.";
    }
}
