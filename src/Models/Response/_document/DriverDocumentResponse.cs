namespace Models.Response._document
{
    public class DriverDocumentResponse
    {
        public Guid Id { get; set; }
        public string Type { get; set; } 
        public string Number { get; set; } 
        public bool IsVerified { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
