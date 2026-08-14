using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using payyadevara.DTO;
using payyadevara.Services;

namespace payyadevara.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(IUsersService usersService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("Register")]
    public IActionResult Register(RegisterDTO registerDTO)
    {
        var user = usersService.Register(registerDTO);
        return CreatedAtAction(nameof(Register), new
        {
            user.UserID,
            user.Name,
            user.Email,
            user.Mobile,
            message = "Registration successful. Use UserID as Username when logging in."
        });
    }

    [AllowAnonymous]
    [HttpPost("Login")]
    public ActionResult<AuthenticationResponseDTO> Login(LoginDTO loginDTO) =>
        Ok(usersService.Login(loginDTO));
}
