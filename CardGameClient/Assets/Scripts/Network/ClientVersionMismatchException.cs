using System;

namespace CardGame.Client.Network
{
    public class ClientVersionMismatchException : Exception
    {
        public string ExpectedVersion { get; }
        public string ActualVersion { get; }

        public ClientVersionMismatchException(string expectedVersion, string actualVersion) : base($"Client version mismatch. Expected: {expectedVersion}, Actual: {actualVersion}")
        {
            ExpectedVersion = expectedVersion;
            ActualVersion = actualVersion;
        }
    }
}