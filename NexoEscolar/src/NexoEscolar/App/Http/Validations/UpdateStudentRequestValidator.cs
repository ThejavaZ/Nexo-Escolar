using NexoEscolar.App.Http.Requests;
using FluentValidation;

namespace NexoEscolar.App.Http.Validations;

/// <summary>
/// STUB — replace with the rules your request needs. Runs before the controller
/// through the FluentValidation action filter.
/// </summary>
public sealed class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100);
    }
}
