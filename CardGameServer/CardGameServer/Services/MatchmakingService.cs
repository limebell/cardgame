public sealed class MatchmakingService
{
    private readonly Queue<string> _waitingUsers = new();

    public (string PlayerA, string PlayerB)? Enqueue(string userId)
    {
        lock (_waitingUsers)
        {
            if (_waitingUsers.Contains(userId))
                return null;

            _waitingUsers.Enqueue(userId);

            if (_waitingUsers.Count < 2)
                return null;

            return (_waitingUsers.Dequeue(), _waitingUsers.Dequeue());
        }
    }

    public void Remove(string userId)
    {
        lock (_waitingUsers)
        {
            var users = _waitingUsers.Where(x => x != userId).ToList();

            _waitingUsers.Clear();

            foreach (var user in users)
                _waitingUsers.Enqueue(user);
        }
    }
}