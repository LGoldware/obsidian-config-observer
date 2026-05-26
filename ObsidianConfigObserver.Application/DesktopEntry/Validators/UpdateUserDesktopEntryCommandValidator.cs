using FluentValidation;
using ObsidianConfigObserver.Contracts.DesktopEntry.Commands;

namespace ObsidianConfigObserver.Application.DesktopEntry.Validators;

internal class UpdateUserDesktopEntryCommandValidator : AbstractValidator<UpdateUserDesktopEntryCommand>
{
    public UpdateUserDesktopEntryCommandValidator()
    {
        RuleFor(x => x.Vaults).NotEmpty();
    }    
}