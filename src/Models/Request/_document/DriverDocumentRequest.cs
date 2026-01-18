using Domain.Enums;

namespace Models.Request._document
{
    public class DriverDocumentRequest
    {
        public DocumentTypeEnum Type { get; set; } // DNI, Registro, Seguro
        public string Number { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
