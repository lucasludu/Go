using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications._drivers
{
    public class DriverByEmailOrPhoneNumberSpec : Specification<Driver>
    {
        public DriverByEmailOrPhoneNumberSpec(string email, string phone)
        {
            Query
                .Where(d => d.Email == email || d.PhoneNumber == phone)
                .AsNoTracking();
        }
    }
}
