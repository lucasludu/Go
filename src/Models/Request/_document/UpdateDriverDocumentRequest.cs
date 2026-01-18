using Domain.Enums;

namespace Models.Request._document
{
    public class UpdateDriverDocumentRequest
    {
        public DocumentTypeEnum Type { get; set; }

        // Número del documento
        public string Number { get; set; }

        // Fecha de vencimiento
        public DateTime ExpirationDate { get; set; }

    }
}
