namespace CardGameServer.Options;

public sealed class ClientVersionOptions
{
    public const string SectionName = "ClientVersion";
    
    public string RequiredVersion { get; init; } = string.Empty;
}