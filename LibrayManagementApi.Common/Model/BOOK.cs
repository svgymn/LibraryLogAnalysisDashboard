namespace LibrayManagementApi.Common.Model
{
    public class BOOK : BaseEntity
    {
        public string NAME { get; set; } = string.Empty;
        public int NUMBEROFPAGES { get; set; }
        public int PUBLISHERID { get; set; }
        public int CATEGORYID { get; set; }
        public int AUTHORID { get; set; }
        public DateTime DATEOFPUBLICATIONS { get; set; }
    }
}
