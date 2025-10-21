using MIMETAWebAPI.Application.Auth.Interface;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Application.QRCodes.Interfaces;
using MIMETAWebAPI.Application.Security.Interfaces;
using MIMETAWebAPI.Application.Utils;
using MIMETAWebAPI.Application.Utils.Interfaces;
using MIMETAWebAPI.Domain.Entities.Catalogs;
using MIMETAWebAPI.Domain.Repository.Catalogs;

namespace MIMETAWebAPI.Application.Catalogs.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IQRCodeService _qrCodeService;
        private readonly IEmployeeCodeGenerator _employeeCodeGenerator;
        private readonly IEmailService _emailService;
        private readonly IUserSessionService _userSessionService;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUserSessionService userSessionService,
            IQRCodeService qRCodeService,
            IEmployeeCodeGenerator employeeCodeGenerator,
            IEmailService emailService    
        )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _qrCodeService = qRCodeService;
            _employeeCodeGenerator = employeeCodeGenerator;
            _emailService = emailService;
            _userSessionService = userSessionService;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();

            foreach (var user in users)
            {
                if (!string.IsNullOrEmpty(user.PasswordHash))
                {
                    user.PasswordHash = _passwordHasher.Decrypt(user.PasswordHash);
                }

                if (!string.IsNullOrEmpty(user.QRCodeContent))
                {
                    user.QRCode = _qrCodeService.GenerateBase64QRCode(user.QRCodeContent);
                }
            }

            return users;
        }

        public async Task<List<User>> GetFilteredAsync(UserFilterDto filterDto)
        {
            var users = await _userRepository.GetFilteredAsync(filterDto.Username, filterDto.Name);

            foreach (var user in users)
            {
                if (!string.IsNullOrEmpty(user.PasswordHash))
                {
                    user.PasswordHash = _passwordHasher.Decrypt(user.PasswordHash);
                }

                if (!string.IsNullOrEmpty(user.QRCodeContent))
                {
                    user.QRCode = _qrCodeService.GenerateBase64QRCode(user.QRCodeContent);
                }
            }

            return users;
        }

        public async Task<EntityCounterUtils> GetCounterUserStateAsync()
        {
            return await _userRepository.GetCounterUserStateAsync();
        }

        public async Task CreateUser(UserDto userDto) 
        {
            var username = userDto.Username.ToUpper();
            var existsUser = await _userRepository.ExistUsername(username);
            if (existsUser)
                throw new ApplicationException("El usuario no se encuentra disponible");

            var qrContent = Guid.NewGuid().ToString();
            var employeeCode = await _employeeCodeGenerator.GenerateUniqueEmployeeCodeAsync();
            
            var newUser = new User
            {
                FullName = userDto.FullName,
                Username = username,
                EmployeeCode = employeeCode,
                PasswordHash = _passwordHasher.Encrypt(userDto.Password),
                Telephone = userDto.Telephone,
                State = userDto.State,
                QRCodeContent = qrContent,
                Address = userDto.Address,
                UserEmail = userDto.UserEmail,
                UserBirthday = userDto.UserBirthday,
                UserGender = userDto.UserGender,
                RoleId = userDto.RoleId,
                AgencyId = userDto.AgencyId
            };

            await _userRepository.AddAsync(newUser);
        }

        public async Task UpdateAsync(int userId, UserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new ApplicationException("No se encontró el Usuario para Actualizar.");

            var existsUser = await _userRepository.ExistsByNameExcludingIdAsync(user.Username, user.UserId);
            if (existsUser)
                throw new ApplicationException("Ya existe un banco con ese nombre.");

            user.Username = userDto.Username;
            user.FullName = userDto.FullName;
            user.Telephone = userDto.Telephone;
            user.Address = userDto.Address;
            user.UserEmail = userDto.UserEmail;
            user.UserBirthday = userDto.UserBirthday;
            user.UserGender = userDto.UserGender;
            user.State = userDto.State;
            user.RoleId = userDto.RoleId;
            user.AgencyId = userDto.AgencyId;
            user.PasswordHash = _passwordHasher.Encrypt(userDto.Password);

            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            user.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            await _userRepository.UpdateAsync(user);
        }

        public async Task DeleteUser(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new ApplicationException("No se encontró al Usuario.");
            await _userRepository.DeleteAsync(user);
        }

        public async Task<DocumentUserDto> GetQrCodeUserByIdAsync(int idUser)
        {
            var user = await _userRepository.GetQrCodeUserByIdAsync(idUser);

            if (user == null)
                throw new ApplicationException("No se encontró al Usuario.");

            return new DocumentUserDto
            {
                DocumentName = user.Value.FullName.Trim(),
                QRCodeUser = _qrCodeService.GenerateBase64QRCode(user.Value.QRCodeContent)
            };
        }

        public async Task<List<AuditLoginDto>> GetAuditLoginByUsernameAsync(string username)
        {
            var auditLogins = await _userRepository.GetAuditLoginByUsernameAsync(username);
            
            return auditLogins.Select(auditLogin => new AuditLoginDto
            {
                IdAuditLogin = auditLogin.IdAuditLogin,
                Username = auditLogin.Username,
                PasswordEntered = auditLogin.PasswordEntered,
                IPLogin = auditLogin.IPLogin,
                Country = auditLogin.Country,
                CountryCode = auditLogin.CountryCode,
                City = auditLogin.City,
                Latitude = auditLogin.Latitude,
                Longitude = auditLogin.Longitude,
                DeviceLogin = auditLogin.DeviceLogin,
                LoginStatus = auditLogin.LoginStatus,
                LoginDate = auditLogin.LoginDate
            }).ToList();
        }

        public async Task ChangePasswordAsync(ChangePasswordDto changePasswordDto)
        {
            var user = await _userRepository.GetByIdAsync(changePasswordDto.UserId);
            if (user == null)
                throw new ApplicationException("No se encontró el usuario.");

            var encryptedOldPassword = _passwordHasher.Encrypt(changePasswordDto.OldPassword);
            if (user.PasswordHash != encryptedOldPassword)
                throw new ApplicationException("La contraseña anterior no es correcta.");

            var encryptedNewPassword = _passwordHasher.Encrypt(changePasswordDto.NewPassword);
            user.PasswordHash = encryptedNewPassword;
            
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            user.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            await _userRepository.UpdateAsync(user);

            var templatePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Service", "Email", "Template", "ResetPasswordEmail.html"
            );

            if (File.Exists(templatePath))
            {
                var html = await File.ReadAllTextAsync(templatePath);
                html = html.Replace("{{USERNAME}}", user.FullName);
                html = html.Replace("{{PASSWORD}}", changePasswordDto.NewPassword);
                html = html.Replace("{{DATE}}", user.DateModified?.ToString("dd/MM/yyyy HH:mm"));

                await _emailService.SendEmailAsync(
                    user.UserEmail,
                    "Confirmación de cambio de contraseña - SIMMTA",
                    html
                );
            }
            await _userSessionService.InvalidateUserSessionsAsync(user.UserId);
        }
    }
}
