using FluentValidation.TestHelper;
using ObsidianConfigObserver.Application.Configuration.Validators;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Application.Configuration.Validators;

public class UpdateConfigurationCommandValidatorTests : UnitTests
{
    private UpdateConfigurationCommandValidator validator;
    
    [SetUp]
    public void Setup()
    {
        validator = new UpdateConfigurationCommandValidator();
    }
    
    [Test]
    public void Validate_ShouldHaveValidationErrors_WhenConfigurationIsNull()
    {
        var command = new UpdateConfigurationCommand()
        {
            Configuration = null!
        };
        var result = validator.TestValidate(command);
        
        result.ShouldHaveValidationErrorFor(x => x.Configuration);
    }
}