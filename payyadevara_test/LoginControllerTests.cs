using Microsoft.AspNetCore.Mvc;
using Moq;
using payyadevara.Controllers;
using payyadevara.DTO;
using payyadevara.Services;

namespace payyadevara.Tests;

public class LoginControllerTests
{
    private readonly Mock<IUsersService> _usersService = new();

    [Fact]
    public void Login_WithCorrectCredentials_ReturnsOk()
    {
        var loginDTO = new LoginDTO
        {
            UserId = 1,
            Pass = "Password@123"
        };

        var expectedResponse = new AuthenticationResponseDTO
        {
            UserID = 1,
            Name = "Pranathi",
            Token = "test-jwt-token",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        _usersService
            .Setup(service => service.Login(loginDTO))
            .Returns(expectedResponse);

        var controller =
            new AuthenticationController(_usersService.Object);

        var result = controller.Login(loginDTO);

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        Assert.Same(expectedResponse, okResult.Value);

        _usersService.Verify(
            service => service.Login(loginDTO),
            Times.Once);
    }

    [Fact]
    public void Login_WithIncorrectCredentials_ThrowsUnauthorizedAccessException()
    {
        var loginDTO = new LoginDTO
        {
            UserId = 1,
            Pass = "WrongPassword"
        };

        _usersService
            .Setup(service => service.Login(loginDTO))
            .Throws(new UnauthorizedAccessException(
                "Invalid UserID or password."));

        var controller =
            new AuthenticationController(_usersService.Object);

        var exception =
            Assert.Throws<UnauthorizedAccessException>(
                () => controller.Login(loginDTO));

        Assert.Equal(
            "Invalid UserID or password.",
            exception.Message);

        _usersService.Verify(
            service => service.Login(loginDTO),
            Times.Once);
    }
}