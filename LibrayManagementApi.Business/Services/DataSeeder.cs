using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// İlk açılışta boş veritabanını doldurur:
    /// - admin / Admin123!          (Admin)
    /// - kutuphaneci / Kutuphane123! (Librarian)
    /// - birkaç örnek yazar, kategori, yayınevi ve kitap (hocanın API'si boş dönmesin diye)
    /// Kayıt varsa hiçbir şey yapmaz.
    /// </summary>
    public class DataSeeder : IDataSeeder
    {
        private readonly IGenericRepository<USERS> _users;
        private readonly IGenericRepository<AUTHOR> _authors;
        private readonly IGenericRepository<CATEGORY> _categories;
        private readonly IGenericRepository<PUBLISHER> _publishers;
        private readonly IGenericRepository<BOOK> _books;
        private readonly IPasswordHasher _hasher;

        public DataSeeder(
            IGenericRepository<USERS> users,
            IGenericRepository<AUTHOR> authors,
            IGenericRepository<CATEGORY> categories,
            IGenericRepository<PUBLISHER> publishers,
            IGenericRepository<BOOK> books,
            IPasswordHasher hasher)
        {
            _users = users;
            _authors = authors;
            _categories = categories;
            _publishers = publishers;
            _books = books;
            _hasher = hasher;
        }

        public async Task SeedAsync()
        {
            var users = await _users.GetAllAsync();
            if (!users.Any(u => u.ROLE == UserRole.Admin))
            {
                await _users.InsertAsync(new USERS
                {
                    USERNAME = "admin",
                    PASSWORD = _hasher.Hash("Admin123!"),
                    EMAIL = "admin@kutuphane.local",
                    PHONE = "",
                    ROLE = UserRole.Admin
                });
                await _users.InsertAsync(new USERS
                {
                    USERNAME = "kutuphaneci",
                    PASSWORD = _hasher.Hash("Kutuphane123!"),
                    EMAIL = "kutuphaneci@kutuphane.local",
                    PHONE = "",
                    ROLE = UserRole.Librarian
                });
            }

            if (!(await _books.GetAllAsync()).Any())
            {
                var author1 = await _authors.InsertAsync(new AUTHOR { NAME = "Sabahattin Ali", AGE = 41 });
                var author2 = await _authors.InsertAsync(new AUTHOR { NAME = "Oğuz Atay", AGE = 43 });
                var category = await _categories.InsertAsync(new CATEGORY { NAME = "Roman" });
                var publisher = await _publishers.InsertAsync(new PUBLISHER { NAME = "Örnek Yayınevi" });

                await _books.InsertAsync(new BOOK { NAME = "Kürk Mantolu Madonna", NUMBEROFPAGES = 160, AUTHORID = author1.ID, CATEGORYID = category.ID, PUBLISHERID = publisher.ID, DATEOFPUBLICATIONS = new DateTime(1943, 1, 1) });
                await _books.InsertAsync(new BOOK { NAME = "İçimizdeki Şeytan", NUMBEROFPAGES = 270, AUTHORID = author1.ID, CATEGORYID = category.ID, PUBLISHERID = publisher.ID, DATEOFPUBLICATIONS = new DateTime(1940, 1, 1) });
                await _books.InsertAsync(new BOOK { NAME = "Tutunamayanlar", NUMBEROFPAGES = 724, AUTHORID = author2.ID, CATEGORYID = category.ID, PUBLISHERID = publisher.ID, DATEOFPUBLICATIONS = new DateTime(1972, 1, 1) });
            }
        }
    }
}
