using System;
using System.Security.Cryptography;
using System.Text;
using LibrarySystem.Core.Interfaces;
using LibrarySystem.Core.Models;

namespace LibrarySystem.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IReaderRepository _readerRepository;

        public AuthService(IUserRepository userRepository, IReaderRepository readerRepository)
        {
            _userRepository = userRepository;
            _readerRepository = readerRepository;
        }

        public User Authenticate(string email, string password)
        {
            var user = _userRepository.GetByEmail(email);
            if (user == null || !VerifyPassword(password, user.PasswordHash) || !user.IsActive)
                return null;

            return user;
        }

        public User RegisterLibrarian(string email, string password, string firstName, string lastName)
        {
            if (_userRepository.EmailExists(email))
                return null;

            var user = new User
            {
                Email = email,
                PasswordHash = HashPassword(password),
                FirstName = firstName,
                LastName = lastName,
                Role = UserRoles.Librarian,
                RegisterDate = DateTime.UtcNow
            };

            _userRepository.Add(user);
            return user;
        }

        public User RegisterReader(string email, string password, string firstName, string lastName, string cardNumber)
        {
            if (_userRepository.EmailExists(email))
                return null;

            var reader = new Reader
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                CardNumber = cardNumber
            };

            _readerRepository.Add(reader);

            var user = new User
            {
                Email = email,
                PasswordHash = HashPassword(password),
                FirstName = firstName,
                LastName = lastName,
                Role = UserRoles.Reader,
                ReaderId = reader.Id,
                RegisterDate = DateTime.UtcNow
            };

            _userRepository.Add(user);
            return user;
        }

        public User Register(string email, string password, string firstName, string lastName)
        {
            return RegisterLibrarian(email, password, firstName, lastName);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            return HashPassword(password) == passwordHash;
        }
    }
}