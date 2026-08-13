using AssignmentSubmissionSystem.Api.Controllers;
using AssignmentSubmissionSystem.Application.Common.Interfaces;
using AssignmentSubmissionSystem.Application.DTOs.Auth;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace AssignmentSubmissionSystem.Tests.Controllers;

public class AuthControllerTests
{
    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test_secret_key_at_least_32_characters_long",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpiryMinutes"] = "120"
            })
            .Build();

    [Fact]
    public async Task Login_ReturnsToken_WhenCredentialsAreValid()
    {
        var db = TestDbContextFactory.Create();
        var user = new User { FullName = "Admin", Email = "admin@test.com", PasswordHash = "hashed", Role = UserRole.Admin };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(p => p.Verify("correct-password", "hashed")).Returns(true);

        var tokenGenerator = new Mock<IJwtTokenGenerator>();
        tokenGenerator.Setup(t => t.GenerateToken(It.IsAny<User>())).Returns("fake-jwt-token");

        var controller = new AuthController(db, passwordHasher.Object, tokenGenerator.Object, BuildConfig());

        var result = await controller.Login(new LoginRequest("admin@test.com", "correct-password"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(ok.Value);
        Assert.Equal("fake-jwt-token", response.Token);
        Assert.Equal("Admin", response.Role);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordIsWrong()
    {
        var db = TestDbContextFactory.Create();
        var user = new User { FullName = "Admin", Email = "admin@test.com", PasswordHash = "hashed", Role = UserRole.Admin };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(p => p.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var tokenGenerator = new Mock<IJwtTokenGenerator>();

        var controller = new AuthController(db, passwordHasher.Object, tokenGenerator.Object, BuildConfig());

        var result = await controller.Login(new LoginRequest("admin@test.com", "wrong-password"));

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenEmailDoesNotExist()
    {
        var db = TestDbContextFactory.Create();
        var passwordHasher = new Mock<IPasswordHasher>();
        var tokenGenerator = new Mock<IJwtTokenGenerator>();

        var controller = new AuthController(db, passwordHasher.Object, tokenGenerator.Object, BuildConfig());

        var result = await controller.Login(new LoginRequest("nobody@test.com", "anything"));

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}
