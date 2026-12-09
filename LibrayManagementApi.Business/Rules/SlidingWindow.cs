using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// "Belirli bir süre içinde en az N kayıt" kontrolü yapan ortak yardımcı.
    /// RepeatedErrorRule ve FailedLoginRule aynı mantığı kullandığı için tek yerde yazıldı.
    /// </summary>
    public static class SlidingWindow
    {
        /// <summary>
        /// Tarihe göre sıralanmış kayıtlarda, pencere süresine sığan ve en az eşik kadar kayıt içeren
        /// grupları bulur. Bir kayıt yalnızca bir gruba girer.
        /// </summary>
        public static List<List<LOG_ENTRY>> FindBursts(IEnumerable<LOG_ENTRY> logs, TimeSpan window, int threshold)
        {
            var sorted = logs.OrderBy(l => l.LOGDATE).ThenBy(l => l.ID).ToList();
            var bursts = new List<List<LOG_ENTRY>>();
            var i = 0;

            while (i < sorted.Count)
            {
                var windowEnd = sorted[i].LOGDATE + window;
                var j = i;
                while (j < sorted.Count && sorted[j].LOGDATE <= windowEnd)
                    j++;

                var count = j - i;
                if (count >= threshold)
                {
                    bursts.Add(sorted.GetRange(i, count));
                    i = j; // Bu kayıtlar artık bir gruba ait; sonrasından devam et.
                }
                else
                {
                    i++;
                }
            }

            return bursts;
        }
    }
}
