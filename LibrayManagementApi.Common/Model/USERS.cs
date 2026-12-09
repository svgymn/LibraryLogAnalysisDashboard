using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Common.Model
{
    public class USERS : BaseEntity
    {
        public string USERNAME { get; set; } = string.Empty;

        /// <summary>
        /// Artık düz şifre değil, PBKDF2 hash'i saklanır (G2).
        /// Hash'leme işini Business katmanındaki IPasswordHasher yapar.
        /// </summary>
        public string PASSWORD { get; set; } = string.Empty;

        public string EMAIL { get; set; } = string.Empty;
        public string PHONE { get; set; } = string.Empty;
        public int AGE { get; set; }

        /// <summary>Yeni alan (G4). Panele yalnızca Admin ve Librarian girebilir.</summary>
        public UserRole ROLE { get; set; } = UserRole.Member;

        /// <summary>
        /// Hesap aktif değil mi? Aktif olmayan kullanıcı panele giriş yapamaz (ekranda "Aktif değil" yazar).
        /// "Aktif mi" yerine "devre dışı mı" diye tutulur: böylece bu alan eklenmeden önce var olan
        /// kullanıcılar migration sonrası otomatik olarak aktif (false) kalır.
        /// </summary>
        public bool ISDISABLED { get; set; }
    }
}
