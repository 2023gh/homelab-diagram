namespace HomelabDiagram.Core;

/// <summary>
/// A limit on how long arranging, laying out and routing a diagram may take on this thread. The editor sets none: it draws the
/// user's own diagram. The export API draws files from the network, where a big or hostile one would otherwise keep a
/// processor busy for minutes: it sets a token (<see cref="Limit"/>), and the slow loops ask <see cref="Check"/>.
/// </summary>
public static class WorkBudget
{
    [ThreadStatic] private static CancellationToken _token;

    /// <summary>Until the result is disposed, <see cref="Check"/> on this thread throws once <paramref name="token"/> is
    /// cancelled. The work has to stay on this thread.</summary>
    public static IDisposable Limit(CancellationToken token)
    {
        var before = _token;
        _token = token;
        return new Reset(before);
    }

    /// <summary>Throws <see cref="OperationCanceledException"/> when this thread's limit is used up; nothing without a limit.</summary>
    public static void Check() => _token.ThrowIfCancellationRequested();

    private sealed class Reset(CancellationToken before) : IDisposable
    {
        public void Dispose() => _token = before;
    }
}
