using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MIMETAWebAPI.Application.Auth.DTO;
using MIMETAWebAPI.Application.Auth.Enum;
using MIMETAWebAPI.Application.Auth.Interface;
using MIMETAWebAPI.Application.Security.Interfaces;
using MIMETAWebAPI.Domain.Entities.Access;
using MIMETAWebAPI.Domain.Entities.Auth;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Domain.Repository.Navigation;

namespace MIMETAWebAPI.Application.Auth.Service
{
    public class AuthService : IAuthService
    {
        private const string SecretKey = "SecretMIMETAWebAPI_2024_SeguraClaveLarga!";
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAuditLoginRepository _auditLoginRepository;
        private readonly IUserSessionService _userSessionService;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, IAuditLoginRepository auditLoginRepository, IUserSessionService userSessionService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _auditLoginRepository = auditLoginRepository;
            _userSessionService = userSessionService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            var username = dto.Username.ToUpper();
            var encryptedPassword = _passwordHasher.Encrypt(dto.Password);
            var user = await _userRepository.GetUserLoginAsync(username, encryptedPassword);
            if (user == null)
            {
                await _auditLoginRepository.AddAsync(new AuditLogin
                {
                    Username = username,
                    PasswordEntered = dto.Password,
                    IPLogin = dto.IPLogin,
                    Country = dto.Country,
                    CountryCode = dto.CountryCode,
                    City = dto.City,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    DeviceLogin = dto.DeviceLogin,
                    LoginStatus = StatusLoginEnum.FAILURE.ToString(),
                    LoginDate = DateTime.Now
                });

                throw new UnauthorizedAccessException("Credenciales Inválidas");
            }

            if (user.State == 'I')
            {
                await LogFailedLogin(dto, username, guatemalaZone);
                throw new UnauthorizedAccessException("Usuario Inactivo");
            }

            await _userSessionService.InvalidateUserSessionsAsync(user.UserId);

            var sessionId = Guid.NewGuid().ToString();

            var claims = new[]
            {
                new Claim(ClaimConstants.UserId, user.UserId.ToString()),
                new Claim(ClaimConstants.Username, user.Username),
                new Claim(ClaimConstants.RoleId, user.RoleId.ToString()),
                new Claim(ClaimConstants.AgencyId, user.AgencyId.ToString()),
                new Claim(ClaimConstants.CompanyId, user.Agency?.CompanyId.ToString() ?? ""),
                new Claim("EmployeeName", user.FullName),
                new Claim("RoleName", user.Role?.RoleName ?? ""),
                new Claim("AgencyName", user.Agency?.AgencyName ?? ""),
                new Claim("CompanyName", user.Agency?.Company?.CompanyName ?? ""),
                new Claim("SessionId", sessionId)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(SecretKey);
            var expiresAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow.AddHours(12), guatemalaZone);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            var session = new UserSession
            {
                SessionId = sessionId,
                UserId = user.UserId,
                TokenHash = _userSessionService.HashToken(tokenString),
                CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone),
                ExpiresAt = expiresAt,
                IsActive = true,
                DeviceInfo = dto.DeviceLogin,
                IPAddress = dto.IPLogin
            };

            await _userSessionService.AddSessionAsync(session);

            await LogSuccessfulLogin(dto, username, guatemalaZone);

            return new LoginResponseDto
            {
                Token = tokenString,
                Expiration = expiresAt
            };
        }

        private async Task LogFailedLogin(LoginRequestDto dto, string username, TimeZoneInfo guatemalaZone)
        {
            await _auditLoginRepository.AddAsync(new AuditLogin
            {
                Username = username,
                PasswordEntered = dto.Password,
                IPLogin = dto.IPLogin,
                Country = dto.Country,
                CountryCode = dto.CountryCode,
                City = dto.City,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                DeviceLogin = dto.DeviceLogin,
                LoginStatus = StatusLoginEnum.FAILURE.ToString(),
                LoginDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone)
            });
        }

        private async Task LogSuccessfulLogin(LoginRequestDto dto, string username, TimeZoneInfo guatemalaZone)
        {
            await _auditLoginRepository.AddAsync(new AuditLogin
            {
                Username = username,
                PasswordEntered = dto.Password,
                IPLogin = dto.IPLogin,
                Country = dto.Country,
                CountryCode = dto.CountryCode,
                City = dto.City,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                DeviceLogin = dto.DeviceLogin,
                LoginStatus = StatusLoginEnum.SUCCESS.ToString(),
                LoginDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone)
            });
        }
    }
} 