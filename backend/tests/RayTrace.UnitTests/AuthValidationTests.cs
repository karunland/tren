using RayTrace.Application.DTOs;
using RayTrace.Application.Validators;

namespace RayTrace.UnitTests;

public class AuthValidationTests
{
    private readonly LoginRequestValidator _validator = new();

    [Fact]
    public void Login_ShouldPass_WhenCredentialsAreValid()
    {
        var request = new LoginRequest("admin", "admin123");
        var result = _validator.Validate(request);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Login_ShouldFail_WhenUsernameOrPasswordIsEmpty()
    {
        var request = new LoginRequest("", "");
        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }
}
