namespace LibrayManagementApi.Common.Enums
{
    /// <summary>Log kaydının olay türü (E2).</summary>
    public enum EventType
    {
        Request = 1,
        Create = 2,
        Update = 3,
        Delete = 4,
        Login = 5,
        LoginFailed = 6,
        Logout = 7,
        Imported = 8,
        Other = 99
    }
}
