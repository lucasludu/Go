namespace Application.Constants
{
    public static class DriverEndpointMessages
    {
        public const string Created = "El conductor ha sido registrado exitosamente.";
        public const string Updated = "El conductor ha sido modificado exitosamente.";
        public const string EmailAlreadyExists = "El correo electrónico proporcionado ya se encuentra registrado.";
        public const string PhoneAlreadyExists = "El número de teléfono ya está asociado a otro conductor.";
        public const string VehicleAdded = "El vehículo se agregó correctamente.";
        public const string VehicleRemoved = "El vehículo ha sido eliminado correctamente.";
        public const string VehicleNotFound = "El vehículo solicitado no existe o no pertenece a este conductor.";
        public const string DocumentUploaded = "El documento se cargó correctamente.";
        public const string DocumentVerified = "El documento ha sido verificado correctamente.";
        public const string DocumentNotFound = "El documento solicitado no existe o no pertenece a este conductor.";
        public const string AvailabilityUpdated = "El estado de disponibilidad del conductor ha sido actualizado.";
        public const string LocationUpdated = "La ubicación del conductor ha sido actualizada.";
        public const string NotFound = "Conductor no encontrado.";
        public const string FetchedCurrent = "Conductor actual obtenido correctamente.";
        public const string CannotBeAvailable = "Solo los conductores activos y aprobados pueden estar disponibles.";
        public const string Deactivated = "El conductor ha sido desactivado correctamente.";
        public const string ApprovalUpdated = "El estado de aprobación del conductor ha sido actualizado.";
    }
}
