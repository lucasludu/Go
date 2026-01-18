using Domain.Commons;
using Domain.Entities;

namespace Domain.Events._drivers
{
    public class DriverCreatedEvent : IDomainEvent
    {

        public Driver Driver { get; }
        public DriverCreatedEvent(Driver driver)
        {
            Driver = driver;
        }
        
    }
}
