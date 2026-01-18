using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using System.Net.NetworkInformation;

namespace Application.Features._payments.Commands.ProcessPaymentCommands
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, Response<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        // En el futuro, aquí inyectarías un IPaymentGatewayService (Stripe/MP)

        public ProcessPaymentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<Guid>> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            // 1. Obtener el Viaje
            var trip = await _unitOfWork.TripRepositoryAsync.GetByIdAsync(request.TripId, cancellationToken);

            if (trip == null)
                return Response<Guid>.FailResponse("Viaje no encontrado.");

            if (trip.Status != TripStatusEnum.Completed)
                return Response<Guid>.FailResponse("El viaje debe estar finalizado para poder cobrarlo.");

            if (trip.FinalPrice == null || trip.FinalPrice <= 0)
                return Response<Guid>.FailResponse("El viaje no tiene un monto válido para cobrar.");

            // 2. IDEMPOTENCIA (Evitar doble cobro)
            // Buscamos si ya existe un pago 'Completed' para este viaje
            // (Nota: Necesitarías un método GetByTripId o usar Specification)
            // Aquí lo simulo con una lógica genérica:
            /* var existingPayment = await _unitOfWork.PaymentRepositoryAsync
                   .FirstOrDefaultAsync(new PaymentByTripSpec(trip.Id));
               
               if (existingPayment != null && existingPayment.Status == PaymentStatus.Completed)
                   return Response<Guid>.FailResponse("Este viaje ya ha sido pagado.");
            */

            // 3. Crear la intención de pago
            var payment = new Payment(trip.Id, trip.FinalPrice.Value, request.Method);

            try
            {
                // 4. SIMULACIÓN DE GATEWAY (MercadoPago / Stripe)
                // Aquí llamarías a: await _paymentGateway.ChargeAsync(cardToken, amount);

                bool bankTransactionSuccess = true; // Simulamos éxito
                string bankTransactionId = Guid.NewGuid().ToString(); // ID ficticio del banco

                if (bankTransactionSuccess)
                {
                    payment.CompletePayment(bankTransactionId);

                    // Guardamos
                    // Nota: Asegúrate de agregar PaymentRepositoryAsync a tu IUnitOfWork
                    await _unitOfWork.PaymentRepositoryAsync.AddAsync(payment, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    return Response<Guid>.SuccessResponse(payment.Id, "Pago procesado exitosamente.");
                }
                else
                {
                    payment.FailPayment();
                    await _unitOfWork.PaymentRepositoryAsync.AddAsync(payment, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    return Response<Guid>.FailResponse("El banco rechazó la transacción.");
                }
            }
            catch (Exception ex)
            {
                return Response<Guid>.FailResponse($"Error en pasarela de pagos: {ex.Message}");
            }
        }
    }
}
