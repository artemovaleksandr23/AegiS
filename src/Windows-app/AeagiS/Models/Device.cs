public class Device
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string? DeviceName { get; set; }
    public string? DeviceToken { get; set; }
    public DateTime? LastSyncTime { get; set; }
    public DateTime CreatedAt { get; set; }
}

