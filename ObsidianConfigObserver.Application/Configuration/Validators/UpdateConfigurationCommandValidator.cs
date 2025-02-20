using FluentValidation;
using ObsidianConfigObserver.Contracts.Configuration.Commands;

namespace ObsidianConfigObserver.Application.Configuration.Validators;

internal class UpdateConfigurationCommandValidator : AbstractValidator<UpdateConfigurationCommand>
{
    public UpdateConfigurationCommandValidator()
    {
        RuleFor(x => x.Configuration).NotNull();
    }
}