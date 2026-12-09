namespace EcoVision.BLL.Services.Common;

public static class StampGenerator
{
    // 32 hex characters, no dashes
    public static string New() => Guid.NewGuid().ToString("N");
}