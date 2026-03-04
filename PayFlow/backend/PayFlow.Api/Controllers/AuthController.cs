using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PayFlow.Api.Data;
using PayFlow.Api.DTOs;
using PayFlow.Api.Models;
using PayFlow.Api.Security;

namespace PayFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwt;

    public AuthController(AppDbContext db, IOptions<JwtOptions> opt)
    {
        _db = db;
        _jwt = new JwtTokenService(opt);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(email) || req.Password.Length < 8)
            return BadRequest("Invalid input. Password must be at least 8 characters.");

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict("Email already registered.");

        var (hash, salt) = PasswordHasher.HashPassword(req.Password);

        var user = new AppUser
        {
            Name = req.Name.Trim(),
            Email = email,
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _jwt.CreateToken(user);
        return Ok(new AuthResponse(token, user.Id, user.Name, user.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user is null) return Unauthorized("Invalid credentials.");

        if (!PasswordHasher.Verify(req.Password, user.PasswordHash, user.PasswordSalt))
            return Unauthorized("Invalid credentials.");

        var token = _jwt.CreateToken(user);
        return Ok(new AuthResponse(token, user.Id, user.Name, user.Email));
    }
}
