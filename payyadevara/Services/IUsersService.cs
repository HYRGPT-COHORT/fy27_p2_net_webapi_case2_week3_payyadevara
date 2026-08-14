using payyadevara.DTO;
using payyadevara.Models;

namespace payyadevara.Services;

public interface IUsersService
{
    Users Register(RegisterDTO registerDTO);
    AuthenticationResponseDTO Login(LoginDTO loginDTO);
}