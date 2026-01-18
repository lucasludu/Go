using MediatR;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Commons
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }


        //Lista de eventos que ocurrieron en esta entidad
        private readonly List<IDomainEvent> _domainEvents = new();

        // No se guarda en la base de datos
        [NotMapped] public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents() 
        { 
            _domainEvents.Clear(); 
        }


    }

    public interface IDomainEvent : INotification { }

}
