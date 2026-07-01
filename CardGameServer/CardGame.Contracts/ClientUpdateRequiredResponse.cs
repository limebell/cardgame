namespace CardGame.Contracts
{
    public sealed class ClientUpdateRequiredResponse
    {
        public string Error { get; set; } = "client_update_required";

        public string Message { get; set; } = "Client update is required";

        public string RequiredVersion { get; set; } = string.Empty;

        public string CurrentVersion { get; set; } = string.Empty;
    }
}
