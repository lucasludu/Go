namespace Models.Request._driver
{
    public class UpdateDriverLocationRequest
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; }
        public bool IsAvailable { get; set; }
    }
}
