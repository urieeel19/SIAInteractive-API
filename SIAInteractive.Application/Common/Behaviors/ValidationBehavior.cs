using FluentValidation;
using MediatR;
using SIAInteractive.Application.Common;

namespace SIAInteractive.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .Select(f => f.ErrorMessage)
                .ToList();

            if (failures.Any())
            {
                var responseType = typeof(TResponse);

                if (responseType.IsGenericType &&
                    responseType.GetGenericTypeDefinition() == typeof(Result<>))
                {
                    var resultType = responseType.GetGenericArguments()[0];

                    // Usar dynamic para llamar al método estático
                    var failureMethodInfo = typeof(ValidationBehavior<TRequest, TResponse>)
                        .GetMethod(nameof(CreateFailure), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                        .MakeGenericMethod(resultType);

                    var result = failureMethodInfo.Invoke(null, new object[] { failures });
                    return (TResponse)result;
                }

                throw new ValidationException(
                    validationResults.SelectMany(r => r.Errors).Where(f => f != null)
                );
            }

            return await next();
        }

        private static Result<T> CreateFailure<T>(List<string> errors)
        {
            return Result<T>.Failure(errors);
        }
    }
}