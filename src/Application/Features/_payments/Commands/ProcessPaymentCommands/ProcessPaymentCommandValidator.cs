using FluentValidation;

namespace Application.Features._payments.Commands.ProcessPaymentCommands
{
    public class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
    {
        public ProcessPaymentCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty();
            RuleFor(x => x.Method)
                .IsInEnum();
        }
    }
}
