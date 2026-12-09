namespace LibrayManagementApi.Business.Security
{
    /// <summary>Şifre hash'leme sözleşmesi (G2). Business katmanı somut algoritmayı bilmez (DIP).</summary>
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string storedHash);

        /// <summary>Değer zaten bu sınıfın ürettiği bir hash mi?</summary>
        bool IsHashed(string value);
    }
}
