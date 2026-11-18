using MediatR;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SovereignStore.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // 1. If there are no FluentValidation validators registered for this request, move to the next pipeline step
            if (!_validators.Any())
            {
                return await next();
            }

            // 2. Create the validation context with the incoming request
            var context = new ValidationContext<TRequest>(request);

            // 3. Run all registered validators asynchronously
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // 4. Collect any validation errors found
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            //5. If error exist, trhow a ValidationException before the request hist the handler
            if (failures.Count != 0)
            {
                throw new ValidationException(failures);
            }

            // 6. If validation passes, continue execution to the handler
            return await next();
        }
    }
}
