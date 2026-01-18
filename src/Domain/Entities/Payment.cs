using Domain.Commons;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid TripId { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; }
        public DateTime TransactionDate { get; private set; }

        // Para guardar el ID que nos devuelva MercadoPago/Stripe en el futuro
        public string? ExternalTransactionId { get; private set; }

        // Relación
        public Trip Trip { get; private set; }


        public Payment(Guid tripId, decimal amount, PaymentMethod method)
        {
            TripId = tripId;
            Amount = amount;
            Method = method;
            Status = PaymentStatus.Pending;
            TransactionDate = DateTime.UtcNow;
        }

        protected Payment() { }


        // --- COMPORTAMIENTOS ---

        public void CompletePayment(string externalId)
        {
            Status = PaymentStatus.Completed;
            ExternalTransactionId = externalId;
        }

        public void FailPayment()
        {
            Status = PaymentStatus.Failed;
        }
    }
}
