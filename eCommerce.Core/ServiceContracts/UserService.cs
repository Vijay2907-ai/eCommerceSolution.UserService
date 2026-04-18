using eCommerce.Core.DTO;
using AutoMapper;
using eCommerce.Core.Entities;
using eCommerce.Core.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.ServiceContracts
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<ApplicationUser> _userValidator;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public UserService(
            IUserRepository userRepository, 
            IMapper mapper,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator,
            IValidator<ApplicationUser> userValidator,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _userValidator = userValidator;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
        {
            var validationResult = await _loginValidator.ValidateAsync(loginRequest);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            ApplicationUser? user = await _userRepository.GetUserByEmailAsync(loginRequest.Email);
            if (user == null)
            {
                return null;
            }

            // Verify password using BCrypt
            if (!_passwordHasher.VerifyPassword(loginRequest.Password ?? string.Empty, user.Password ?? string.Empty))
            {
                return null;
            }

            // Generate JWT token
            string token = _jwtTokenGenerator.GenerateToken(user);

            var response = _mapper.Map<AuthenticationResponse>(user);
            return response with { Token = token, Success = true };
        }

        public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
        {
            var validationResult = await _registerValidator.ValidateAsync(registerRequest);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);

            // Hash password before storing
            user.Password = _passwordHasher.HashPassword(registerRequest.Password ?? string.Empty);

            var userValidationResult = await _userValidator.ValidateAsync(user);
            if (!userValidationResult.IsValid)
            {
                throw new ValidationException(userValidationResult.Errors);
            }

            ApplicationUser? _user = await _userRepository.AddUser(user);
            if (_user == null)
            {
                return null;
            }

            // Generate JWT token
            string token = _jwtTokenGenerator.GenerateToken(_user);

            var response = _mapper.Map<AuthenticationResponse>(_user);
            return response with { Token = token, Success = true };
        }
    }
}
