using Npgsql;

namespace shoeshop.Services
{
    public static class ValidationService
    {
        public static bool IsEmpty(string text) => string.IsNullOrWhiteSpace(text);

        public static bool IsEmpty(int selectedItem) => selectedItem == -1;

        public static bool IsTooLong(string text, int maxLength)
        {
            if (text == null) return false;
            return text.Length > maxLength;
        }

        public static bool IsNegative(int value) => value < 0;

        public static bool IsZeroOrLess(decimal value) => value <= 0;

        public static bool IsInvalidDiscount(int value) => value < 0 || value > 100;

        public static bool IsInFuture(DateTime date) => date > DateTime.Now;

        public static bool IsInvalidArticle(string article)
        {
            if (article == null) return true;

            if (article.Length != 6) return true;

            foreach (char c in article)
            {
                if (!char.IsLetterOrDigit(c)) return true;
            }

            return false;
        }

        public static bool IsNotUniqueArticle(string article)
        {
            string sql = "SELECT COUNT(*) FROM products WHERE article = @article";

            NpgsqlParameter[] parameters =
            {
                new NpgsqlParameter("@article", article.Trim())
            };

            var result = DatabaseManager.ExecuteScalar(sql, parameters);

            if (result != null)
            {
                int count = Convert.ToInt32(result);
                return count > 0;
            }

            return false;
        }


        public static bool IsInvalidEmail(string email)
        {
            if (email == null) return true;

            return !email.Contains("@") || !email.Contains(".");
        }

        public static bool IsInvalidLastName(string lastName)
        {
            if (IsEmpty(lastName)) return true;

            foreach (char c in lastName)
            {
                if (!char.IsLetter(c) && c != '-') return true;
            }

            return false;
        }

        public static bool IsInvalidName(string name)
        {
            if (IsEmpty(name)) return true;

            foreach (char c in name)
            {
                if (!char.IsLetter(c)) return true;
            }

            return false;
        }

        public static bool IsNotAdult(DateTime birthDate)
        {
            DateTime borderDate = DateTime.Today.AddYears(-18);

            return birthDate > borderDate;
        }

        public static bool IsInvalidDecimal(string text, out decimal parsedValue)
        {
            parsedValue = 0;

            string cleanText = text.Trim().Replace('.', ',');

            if (!decimal.TryParse(cleanText, out parsedValue))
            {
                return true;
            }

            return false;
        }


    }
}
