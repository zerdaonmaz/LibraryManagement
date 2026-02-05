using LibraryManagement.Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagement.Persistence.Services
{
    public class PasswordService : IPasswordService
    {
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*";

        public string GenerateSecurePassword(int length = 12)
        {
            if (length < 8)
                length = 8; // Minimum güvenlik için

            var allChars = UppercaseChars + LowercaseChars + DigitChars + SpecialChars;
            var password = new StringBuilder();
            
            using (var rng = RandomNumberGenerator.Create())
            {
                // En az bir karakter her kategoriden
                password.Append(GetRandomChar(UppercaseChars, rng));
                password.Append(GetRandomChar(LowercaseChars, rng));
                password.Append(GetRandomChar(DigitChars, rng));
                password.Append(GetRandomChar(SpecialChars, rng));

                // Kalan karakterleri rastgele ekle
                for (int i = 4; i < length; i++)
                {
                    password.Append(GetRandomChar(allChars, rng));
                }
            }

            // Karakterleri karıştır
            return ShuffleString(password.ToString());
        }

        public bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(c => SpecialChars.Contains(c));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        private char GetRandomChar(string chars, RandomNumberGenerator rng)
        {
            byte[] randomBytes = new byte[4];
            rng.GetBytes(randomBytes);
            int randomIndex = Math.Abs(BitConverter.ToInt32(randomBytes, 0)) % chars.Length;
            return chars[randomIndex];
        }

        private string ShuffleString(string input)
        {
            var array = input.ToCharArray();
            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = array.Length - 1; i > 0; i--)
                {
                    byte[] randomBytes = new byte[4];
                    rng.GetBytes(randomBytes);
                    int j = Math.Abs(BitConverter.ToInt32(randomBytes, 0)) % (i + 1);
                    
                    // Swap
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
            return new string(array);
        }
    }
}