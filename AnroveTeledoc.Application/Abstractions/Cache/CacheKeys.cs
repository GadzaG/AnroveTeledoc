namespace AnroveTeledoc.Application.Abstractions.Cache;

public static class CacheKeys
{
    public static string ClientById(Guid clientId)
    {
        return $"clients:by-id:{clientId:N}";
    }

    public static string FounderById(Guid founderId)
    {
        return $"founders:by-id:{founderId:N}";
    }
}
