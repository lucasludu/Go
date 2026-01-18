using Domain.Commons;
using Domain.Events._drivers;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Driver : BaseEntity
    {
        public Guid UserId { get; set; }

        // 1. IDENTIDAD
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }

        // 2. ESTADOS ADMINISTRATIVOS
        public bool IsActive { get; private set; }    // True = Puede loguearse. False = Baneado/Borrado lógico.
        public bool IsApproved { get; private set; }  // True = Admin revisó documentos y dio el OK.

        // 3. ESTADO OPERATIVO
        public bool IsAvailable { get; private set; } // True = "En línea" esperando viajes.
        public Location? CurrentLocation { get; private set; } // Dónde está ahora mismo (null si está offline)

        // 4. REPUTACIÓN (Lo último que agregamos)
        public double RatingAverage { get; private set; } // Promedio (ej. 4.8)
        public int RatingCount { get; private set; }      // Cantidad de votos (ej. 150)


        // 5. RELACIONES (Colecciones encapsuladas)
        // Usamos backing fields para que nadie pueda hacer driver.Vehicles.Add() desde fuera
        private readonly List<Vehicle> _vehicles = new();
        public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();


        private readonly List<DriverDocument> _documents = new();
        public IReadOnlyCollection<DriverDocument> Documents => _documents.AsReadOnly();



        // --- CONSTRUCTOR ---
        public Driver(Guid id, string fullName, string email, string phoneNumber)
        {
            Id = id; // De BaseEntity
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;

            // Valores por defecto al nacer
            IsActive = true;       // Nace activo
            IsApproved = false;    // Nace NO aprobado hasta revisar docs
            IsAvailable = false;   // Nace desconectado
            RatingAverage = 5.0;   // O 0.0, según tu política (Uber suele dar 5.0 al novato)
            RatingCount = 0;
        }

        // Entity Framework Core necesita este constructor vacío para leer de la BD.
        protected Driver() { }



        // MÉTODOS DE COMPORTAMIENTO

        public void AddDocument(DriverDocument document)
        {
            // Ya no hace falta verificar null, el constructor lo garantizó.
            _documents.Add(document);
        }

        public void AddVehicle(Vehicle document)
        {
            // Ya no hace falta verificar null, el constructor lo garantizó.
            _vehicles.Add(document);
        }

        public void UpdateProfile(string fullName, string email, string phoneNumber)
        {
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            // El UpdatedAt se actualiza solo gracias al Interceptor
        }

        // Método para actualizar ubicación
        public void UpdateLocation(Location location, bool isAvailable)
        {
            if (!IsApproved) 
                throw new Exception("No puedes conectarte si no estás aprobado.");

            CurrentLocation = location;
            IsAvailable = isAvailable;
        }

        // Método para aprobar/desaprobar
        public void SetApprovalStatus(bool isApproved)
        {
            IsApproved = isApproved;

            // Si te desaprueban, automáticamente te desconectan
            if (!isApproved) IsAvailable = false;
        }

        // Método para disponibilidad
        public void SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
        }

        // Método para Borrado de la clase vehiculo
        public void RemoveVehicle(Vehicle vehicle)
        {
            // OPC.A: Borrado Fisico
            //Vehicles.Remove(vehicle);

            // OPS.B: Borrado Lógico
            var existingVehicle = Vehicles.FirstOrDefault(v => v.Id == vehicle.Id);
            if(existingVehicle != null)
            {
                existingVehicle.SetActiveStatus(false);
            }
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new Exception("El conductor ya se encuentra desactivado.");

            // Regla de Negocio: Si te damos de baja, te desconectamos y bloqueamos.
            IsActive = false;
            IsAvailable = false;
            IsApproved = false; // Opcional: revocamos aprobación para obligar revisión si vuelve.
        }

        public void ReceiveRating(int stars)
        {
            if (stars < 1 || stars > 5)
                throw new ArgumentException("Las estrellas deben ser entre 1 y 5");

            // Fórmula de Promedio Incremental:
            // NuevoPromedio = ((PromedioViejo * CantidadVieja) + NuevaNota) / (CantidadVieja + 1)

            var currentTotalScorage = RatingAverage * RatingCount;
            currentTotalScorage += stars;

            RatingCount++;
            RatingAverage = Math.Round(currentTotalScorage / RatingCount, 2);
        }

    }
}
