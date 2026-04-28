using System;
using System.Linq;

namespace PasswordStrengthChecker1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("* Password Security Analyzer *");
            Console.Write("Enter your password: ");
            string password = Console.ReadLine() ?? "";

            CheckPasswordStrength(password);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void CheckPasswordStrength(string password)
        {
            int score = 0;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));
            bool hasMinLength = password.Length >= 8;
            bool hasGoodLength = password.Length >= 12;
            bool isCommon = IsCommonPassword(password);
            bool hasWeakPattern = HasWeakPattern(password);

            if (hasMinLength) score += 10;
            if (hasGoodLength) score += 20;
            if (hasUpper) score += 15;
            if (hasLower) score += 15;
            if (hasDigit) score += 20;
            if (hasSpecial) score += 20;

            if (isCommon) score -= 40;
            if (hasWeakPattern) score -= 30; 

            score = Math.Max(0, Math.Min(100, score));

            Console.WriteLine("\n--- Password Analysis ---");
            Console.WriteLine($"Length >= 8: {(hasMinLength ? "Yes" : "No")}");
            Console.WriteLine($"Length >= 12: {(hasGoodLength ? "Yes" : "No")}");
            Console.WriteLine($"Uppercase Letter: {(hasUpper ? "Yes" : "No")}");
            Console.WriteLine($"Lowercase Letter: {(hasLower ? "Yes" : "No")}");
            Console.WriteLine($"Digit: {(hasDigit ? "Yes" : "No")}");
            Console.WriteLine($"Special Character: {(hasSpecial ? "Yes" : "No")}");
            Console.WriteLine($"Common Password: {(isCommon ? "Yes" : "No")}");
            Console.WriteLine($"Weak Pattern Detected: {(hasWeakPattern ? "Yes" : "No")}");

            Console.WriteLine("\n--- Strength Result ---");

            if (score < 40)
                Console.WriteLine("Weak Password");
            else if (score < 75)
                Console.WriteLine("Medium Password");
            else
                Console.WriteLine("Strong Password");

            Console.WriteLine($"\nSecurity Score: {score}/100");
            Console.WriteLine($"Estimated Crack Time: {EstimateCrackTime(password, isCommon, hasWeakPattern)}");

            GiveSuggestions(
                hasMinLength,
                hasGoodLength,
                hasUpper,
                hasLower,
                hasDigit,
                hasSpecial,
                isCommon,
                hasWeakPattern
            );
        }

        static bool IsCommonPassword(string password)
        {
            string[] commonPasswords =
            {
                "123456",
                "123456789",
                "1234567890",
                "password",
                "qwerty",
                "admin",
                "welcome",
                "iloveyou",
                "abc123",
                "password123",
                "12345678",
                "111111",
                "parola",
                "parola123",
                "parola2005",
                "dontforgetthepassword"
            };

            return commonPasswords.Contains(password.ToLower());
        }

        static bool HasWeakPattern(string password)
        {
            string lower = password.ToLower();

            string[] weakWords =
            {
                "password",
                "admin",
                "parola",
                "pass",
                "login",
                "user",
                "test",
                "qwerty",
                "abc",
                "nume",
                "prenume",
                "forget",
                "dontforget"
            };

            if (weakWords.Any(word => lower.Contains(word)))
                return true;

            // detectare ani
            for (int year = 1900; year <= 2090; year++)
            {
                if (lower.Contains(year.ToString()))
                    return true;
            }

            // detectare tip: parola123 
            bool isOnlyLettersThenDigits =
                lower.TakeWhile(char.IsLetter).Count() >= 4 &&
                lower.SkipWhile(char.IsLetter).All(char.IsDigit) &&
                lower.Any(char.IsDigit);

            if (isOnlyLettersThenDigits)
                return true;

            // caractere repetate
            if (password.Length >= 4 &&
                password.GroupBy(ch => ch).Any(group => group.Count() >= 4))
                return true;

            string[] simpleSequences =
            {
                "1234",
                "12345",
                "123456",
                "abcd",
                "qwerty",
                "asdf"
            };

            if (simpleSequences.Any(sequence => lower.Contains(sequence)))
                return true;

            return false;
        }

        static string EstimateCrackTime(string password, bool isCommon, bool hasWeakPattern)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Instantly";

            if (isCommon)
                return "Instantly - commonly used password";

            if (hasWeakPattern)
                return "Seconds or minutes - predictable password";

            int characterPool = 0;

            if (password.Any(char.IsLower)) characterPool += 26;
            if (password.Any(char.IsUpper)) characterPool += 26;
            if (password.Any(char.IsDigit)) characterPool += 10;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) characterPool += 32;

            if (characterPool == 0)
                return "Instantly";

            double possibleCombinations = Math.Pow(characterPool, password.Length);
            double guessesPerSecond = 1_000_000_000;
            double seconds = possibleCombinations / guessesPerSecond;

            if (seconds < 1)
                return "Less than 1 second";
            if (seconds < 60)
                return $"{seconds:F0} seconds";
            if (seconds < 3600)
                return $"{seconds / 60:F0} minutes";
            if (seconds < 86400)
                return $"{seconds / 3600:F0} hours";
            if (seconds < 31536000)
                return $"{seconds / 86400:F0} days";

            return $"{seconds / 31536000:F0} years";
        }

        static void GiveSuggestions(
            bool length,
            bool goodLength,
            bool upper,
            bool lower,
            bool digit,
            bool special,
            bool common,
            bool weakPattern)
        {
            Console.WriteLine("\n--- Suggestions ---");

            if (length && goodLength && upper && lower && digit && special && !common && !weakPattern)
            {
                Console.WriteLine("Your password is well secured.");
                return;
            }

            if (!length) Console.WriteLine("- Use at least 8 characters.");
            if (!goodLength) Console.WriteLine("- For better security, use at least 12 characters.");
            if (!upper) Console.WriteLine("- Add uppercase letters.");
            if (!lower) Console.WriteLine("- Add lowercase letters.");
            if (!digit) Console.WriteLine("- Include numbers.");
            if (!special) Console.WriteLine("- Use special characters, for example !@#$%.");
            if (common) Console.WriteLine("- Avoid commonly used passwords.");
            if (weakPattern) Console.WriteLine("- Avoid predictable patterns like parola123, years, qwerty, 1234, or repeated characters.");
        }
    }
}