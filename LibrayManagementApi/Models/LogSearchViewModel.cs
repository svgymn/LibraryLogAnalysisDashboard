using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Models
{
    public class LogSearchViewModel
    {
        public LogSearchFilter Filter { get; set; } = new();
        public PagedResult<LOG_ENTRY> Result { get; set; } = new();

        /// <summary>Sayfa linklerinde mevcut filtreleri korumak için.</summary>
        public Dictionary<string, string> RouteFor(int page) => RouteFor(page, Filter.Ascending);

        /// <summary>Tarih başlığına tıklanınca sıralama yönünü tersine çeviren link için (ilk sayfaya döner).</summary>
        public Dictionary<string, string> RouteForToggledSort() => RouteFor(1, !Filter.Ascending);

        private Dictionary<string, string> RouteFor(int page, bool ascending)
        {
            var values = new Dictionary<string, string> { ["Page"] = page.ToString() };
            if (ascending) values["Ascending"] = "true";
            if (Filter.From.HasValue) values["From"] = Filter.From.Value.ToString("yyyy-MM-dd");
            if (Filter.To.HasValue) values["To"] = Filter.To.Value.ToString("yyyy-MM-dd");
            if (Filter.Level.HasValue) values["Level"] = Filter.Level.Value.ToString();
            if (!string.IsNullOrWhiteSpace(Filter.Text)) values["Text"] = Filter.Text;
            return values;
        }
    }
}
