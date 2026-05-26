using FluentValidation.TestHelper;
using ObsidianConfigObserver.Application.DesktopEntry.Validators;
using ObsidianConfigObserver.Contracts.DesktopEntry.Commands;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Application.DesktopEntry.Validators;

public class UpdateUserDesktopEntryCommandValidatorTests : UnitTests
{
    private UpdateUserDesktopEntryCommandValidator validator;
    
    [SetUp]
    public void Setup()
    {
        validator = new UpdateUserDesktopEntryCommandValidator();
    }
    
    [Test]
    public void Validate_ShouldHaveValidationErrors_WhenVaultsIsEmpty()
    {
        var command = new UpdateUserDesktopEntryCommand()
        {
            Vaults = []
        };
        var result = validator.TestValidate(command);
        
        result.ShouldHaveValidationErrorFor(x => x.Vaults);
    }
    
    [Test]
    public void Validate_ShouldHaveValidationErrors_WhenVaultsIsNull()
    {
        var command = new UpdateUserDesktopEntryCommand()
        {
            Vaults = null!
        };
        var result = validator.TestValidate(command);
        
        result.ShouldHaveValidationErrorFor(x => x.Vaults);
    }
}