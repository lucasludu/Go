using Domain.Commons;
using Domain.Enums;

namespace Domain.Entities
{
    public class DriverDocument : BaseEntity
    {
        public Guid DriverId { get; private set; }
        public DocumentTypeEnum Type { get; private set; }
        public string Number { get; private set; } // DNI, Registro, Seguro
        public bool IsVerified { get; private set; }
        public DateTime ExpirationDate { get; private set; }

        public Driver Driver { get; private set; }

        public DriverDocument(Guid driverId, DocumentTypeEnum type, string number, DateTime expirationDate)
        {
            DriverId = driverId;
            Type = type;
            Number = number;
            ExpirationDate = expirationDate;

            IsVerified = false; // por defecto
        }

        protected DriverDocument() { }



        // Verificar documento
        public void Verify()
        {
            IsVerified = true;
        }

        // Actualizar datos del documento (si el conductor se equivocó al subirlo)
        public void UpdateDocumentDetails(DocumentTypeEnum type, string number, DateTime expirationDate)
        {
            Type = type;
            Number = number;
            ExpirationDate = expirationDate;
            IsVerified = false; // Al cambiar datos, pierde la verificación y requiere revisión nueva
        }

    }
}
