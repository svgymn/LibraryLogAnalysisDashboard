namespace LibrayManagementApi.Business.Security
{
    /// <summary>Panel kullanıcılarının şifre kuralı: en az 8 karakter, en az bir harf ve bir rakam.</summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 8;

        public const string Description = "Şifre en az 8 karakter olmalı ve en az bir harf ile bir rakam içermeli.";

        /// <summary>Şifre kurala uyuyorsa null, uymuyorsa hata mesajı döner.</summary>
        public static string? Validate(string? password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < MinLength)
                return $"Şifre en az {MinLength} karakter olmalı.";

            if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
                return "Şifre en az bir harf ve bir rakam içermeli.";

            return null;
        }
    }
}
