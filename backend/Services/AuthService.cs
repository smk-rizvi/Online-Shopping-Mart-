using Microsoft.EntityFrameworkCore;
using ShoppingMartAPI.Data;
using ShoppingMartAPI.Models;
using ShoppingMartAPI.Models.DTOs;
using BCrypt.Net;

namespace ShoppingMartAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(UserRegisterDto registerDto);
        Task<AuthResponseDto?> LoginAsync(UserLoginDto loginDto);
        Task<UserDto?> GetUserByIdAsync(int userId);
    }
    
    public class AuthService : IAuthService
    {
        private readonly ShoppingMartDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthService> _logger;
        
        public AuthService(ShoppingMartDbContext context, IJwtService jwtService, ILogger<AuthService> logger)
        {
            _context = context;
            _jwtService = jwtService;
            _logger = logger;
        }
        
        public async Task<AuthResponseDto?> RegisterAsync(UserRegisterDto registerDto)
        {
            try
            {
                // Check if email already exists
                if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
                {
                    return null;
                }
                
                // Check if username already exists
                if (await _context.Users.AnyAsync(u => u.Username == registerDto.Username))
                {
                    return null;
                }
                
                var user = new User
                {
                    Username = registerDto.Username,
                    Email = registerDto.Email,
                    HashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                    Role = "user"
                };
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                var token = _jwtService.GenerateToken(user);
                
                return new AuthResponseDto
                {
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user with email {Email}", registerDto.Email);
                return null;
            }
        }
        
        public async Task<AuthResponseDto?> LoginAsync(UserLoginDto loginDto)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);
                    
                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.HashedPassword))
                {
                    return null;
                }
                
                var token = _jwtService.GenerateToken(user);
                
                return new AuthResponseDto
                {
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging in user with email {Email}", loginDto.Email);
                return null;
            }
        }
        
        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return null;
                
                return new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID {UserId}", userId);
                return null;
            }
        }
    }
}