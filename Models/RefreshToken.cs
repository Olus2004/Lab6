using Lab6.Models;

public class RefreshToken
{
    public Guid Id { get; set; }
    public int UserId { get; set; }

    public UserApp? UserApp { get; set; }   // đổi từ NguoiDung thành UserApp

    public string Token { get; set; } = null!;
    public string JwtId { get; set; } = null!;
    public bool IsUsed { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime ExpiredAt { get; set; }
}
