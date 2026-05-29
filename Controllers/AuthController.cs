using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    private static readonly Dictionary<string,
    (string User, DateTime Expires)> _refreshTokens = new();

    public AuthController(IConfiguration config)
        => _config = config;

    // Utenti di esempio (in produzione: DB!)
    private static readonly List<(string User,
        string Pass, string Role, string Dept)>
        _users = new()
    {
        ("admin", "admin123", "Admin", "IT"),
        ("mario", "mario123", "User", "Sales"),
        ("lucia", "lucia123", "Manager", "IT"),
    };

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(
        LoginRequest req)
    {
        var user = _users.FirstOrDefault(
            u => u.User == req.Username
            && u.Pass == req.Password);
        if (user == default)
            return Unauthorized(
                "Credenziali non valide");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier,
                user.User),
            new(ClaimTypes.Name, user.User),
            new(ClaimTypes.Role, user.Role),
            new("department", user.Dept)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow
                .AddMinutes(15),
            signingCredentials: new(
                key,
                SecurityAlgorithms.HmacSha256));


        var refreshToken = Guid.NewGuid().ToString();
        _refreshTokens[refreshToken] = (
            user.User,
            DateTime.UtcNow.AddDays(7));

        return Ok(new {
            AccessToken = new JwtSecurityTokenHandler()
                .WriteToken(token),
            ExpiresAt = token.ValidTo,
            RefreshToken = refreshToken
        });

    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public ActionResult<LoginResponse> Refresh(RefreshRequest req)
    {
        if (!_refreshTokens.TryGetValue(
            req.RefreshToken, out var stored))
            return Unauthorized("Token non valido");

        if (stored.Expires < DateTime.UtcNow)
        {
            _refreshTokens.Remove(req.RefreshToken);
            return Unauthorized("Token scaduto");
        }

        // Rotation: revoca il vecchio
        _refreshTokens.Remove(req.RefreshToken);

        // Genera nuovi token
        var user = _users.First(
            u => u.User == stored.User);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.User),
            new(ClaimTypes.Name, user.User),
            new(ClaimTypes.Role, user.Role),
            new("department", user.Dept)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: new(key, SecurityAlgorithms.HmacSha256));

        var newRefreshToken = Guid.NewGuid().ToString();
        _refreshTokens[newRefreshToken] = (user.User, DateTime.UtcNow.AddDays(7));

        return Ok(new {
        AccessToken = new JwtSecurityTokenHandler()
            .WriteToken(token),
        ExpiresAt = token.ValidTo,
        RefreshToken = newRefreshToken
        });

    
    }
    // Solo IT department può accedere
    [Authorize(Policy = "ITDepartment")]
    [HttpGet("internal/report")]
    public ActionResult ITReport()
        => Ok("Report riservato IT");

    // Admin AND IT
    [Authorize(Policy = "ITAdmin")]
    [HttpPost("admin/config")]
    public ActionResult UpdateConfig()
        => Ok("Configurazione aggiornata");

 
}