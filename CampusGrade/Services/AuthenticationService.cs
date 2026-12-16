
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using CampusGrade.Models;

namespace CampusGrade.Services
{
    public class AuthenticationService
    {
        private readonly string folderPath;
        private readonly string filePath;

        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public AuthenticationService()
        {
            folderPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "CampusGrade");

            filePath = Path.Combine(folderPath, "student.json");
        }

        public bool AccountExists()
        {
            return File.Exists(filePath);
        }

        public bool Register(
            string fullName,
            string username,
            string password,
            out string message)
        {
            fullName = fullName.Trim();
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                message = "Please complete all registration fields.";
                return false;
            }

            if (password.Length < 8)
            {
                message = "Password must contain at least 8 characters.";
                return false;
            }

            if (AccountExists())
            {
                message = "A student account already exists.";
                return false;
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            StudentAccount account = new StudentAccount
            {
                FullName = fullName,
                Username = username,
                PasswordSalt = Convert.ToBase64String(salt),
                PasswordHash = Convert.ToBase64String(hash)
            };

            Directory.CreateDirectory(folderPath);

            string json = JsonSerializer.Serialize(
                account,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);

            message = "Account created successfully.";
            return true;
        }

        public bool Login(
            string username,
            string password,
            out StudentAccount account,
            out string message)
        {
            account = null;

            if (!AccountExists())
            {
                message = "No student account exists. Please register.";
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                StudentAccount savedAccount =
                    JsonSerializer.Deserialize<StudentAccount>(json);

                if (savedAccount == null)
                {
                    message = "Unable to read the student account.";
                    return false;
                }

                if (!string.Equals(
                    username.Trim(),
                    savedAccount.Username,
                    StringComparison.OrdinalIgnoreCase))
                {
                    message = "Incorrect username or password.";
                    return false;
                }

                byte[] salt =
                    Convert.FromBase64String(savedAccount.PasswordSalt);

                byte[] savedHash =
                    Convert.FromBase64String(savedAccount.PasswordHash);

                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize);

                if (!CryptographicOperations.FixedTimeEquals(
                    enteredHash,
                    savedHash))
                {
                    message = "Incorrect username or password.";
                    return false;
                }

                account = savedAccount;

                message = "Login successful.";
                return true;
            }
            catch (Exception)
            {
                message = "Unable to access account data.";
                return false;
            }
        }
    }
}
