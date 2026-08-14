namespace payyadevara.DTO;

public class AuthenticationResponseDTO
{
    public int UserID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
