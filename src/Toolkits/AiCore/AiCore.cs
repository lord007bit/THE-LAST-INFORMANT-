// SPDX-License-Identifier: GPL-3.0-or-later
namespace TheLastInformant.Toolkits.AiCore;

/// <summary>
/// Typed key-value blackboard shared between HSM states and Behavior Tree nodes.
/// </summary>
public sealed class Blackboard
{
    private readonly Dictionary<string, object> _values = new(StringComparer.Ordinal);

    /// <summary>Stores or updates a typed value under <paramref name="key"/>.</summary>
    public void Set<T>(string key, T value) where T : notnull
    {
        _values[key] = value;
    }

    /// <summary>Attempts to retrieve a typed value from the blackboard.</summary>
    public bool TryGet<T>(string key, out T? value)
    {
        if (_values.TryGetValue(key, out object? raw) && raw is T typed)
        {
            value = typed;
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>Gets a typed value or returns <paramref name="defaultValue"/> if missing.</summary>
    public T Get<T>(string key, T defaultValue) =>
        TryGet<T>(key, out T? value) && value is not null ? value : defaultValue;

    /// <summary>Returns an immutable snapshot dictionary suitable for runtime F3 debugging.</summary>
    public IReadOnlyDictionary<string, string> GetDebugSnapshot()
    {
        var snap = new Dictionary<string, string>(_values.Count, StringComparer.Ordinal);
        foreach (KeyValuePair<string, object> kv in _values)
        {
            snap[kv.Key] = kv.Value?.ToString() ?? "null";
        }
        return snap;
    }
}

/// <summary>Execution result returned by a Behavior Tree node tick.</summary>
public enum BtStatus
{
    /// <summary>Node succeeded.</summary>
    Success,
    /// <summary>Node failed.</summary>
    Failure,
    /// <summary>Node is still executing.</summary>
    Running
}

/// <summary>Interface for deterministic Behavior Tree nodes operating on a <see cref="Blackboard"/>.</summary>
public interface IBtNode
{
    /// <summary>Ticks the node and returns its <see cref="BtStatus"/>.</summary>
    BtStatus Tick(Blackboard blackboard, float deltaSeconds);
}

/// <summary>Runs child nodes in order until one fails or is still running.</summary>
public sealed class BtSequence(params IBtNode[] children) : IBtNode
{
    /// <inheritdoc />
    public BtStatus Tick(Blackboard blackboard, float deltaSeconds)
    {
        foreach (IBtNode child in children)
        {
            BtStatus status = child.Tick(blackboard, deltaSeconds);
            if (status != BtStatus.Success)
            {
                return status;
            }
        }
        return BtStatus.Success;
    }
}

/// <summary>Runs child nodes in order until one succeeds or is still running.</summary>
public sealed class BtSelector(params IBtNode[] children) : IBtNode
{
    /// <inheritdoc />
    public BtStatus Tick(Blackboard blackboard, float deltaSeconds)
    {
        foreach (IBtNode child in children)
        {
            BtStatus status = child.Tick(blackboard, deltaSeconds);
            if (status != BtStatus.Failure)
            {
                return status;
            }
        }
        return BtStatus.Failure;
    }
}

/// <summary>Condition leaf node evaluating a predicate against the blackboard.</summary>
public sealed class BtCondition(Func<Blackboard, bool> predicate) : IBtNode
{
    /// <inheritdoc />
    public BtStatus Tick(Blackboard blackboard, float deltaSeconds) =>
        predicate(blackboard) ? BtStatus.Success : BtStatus.Failure;
}

/// <summary>Action leaf node invoking a deterministic delegate.</summary>
public sealed class BtAction(Func<Blackboard, float, BtStatus> action) : IBtNode
{
    /// <inheritdoc />
    public BtStatus Tick(Blackboard blackboard, float deltaSeconds) => action(blackboard, deltaSeconds);
}

/// <summary>
/// Deterministic state machine paired with a <see cref="Blackboard"/> and optional Behavior Tree root.
/// </summary>
public sealed class AiAgentRuntime
{
    private readonly Dictionary<string, Action<Blackboard, float>> _states = new(StringComparer.Ordinal);
    private readonly Dictionary<(string State, string Event), string> _transitions = new();

    /// <summary>Gets the shared typed blackboard for this agent.</summary>
    public Blackboard Blackboard { get; } = new();

    /// <summary>Gets the currently active state name.</summary>
    public string CurrentState { get; private set; } = "none";

    /// <summary>Gets the last Behavior Tree tick result.</summary>
    public BtStatus LastBtStatus { get; private set; } = BtStatus.Success;

    /// <summary>Optional Behavior Tree root executed on each tick.</summary>
    public IBtNode? BehaviorRoot { get; set; }

    /// <summary>Registers a named state tick handler.</summary>
    public void RegisterState(string stateName, Action<Blackboard, float>? onTick = null)
    {
        _states[stateName] = onTick ?? ((_, _) => { });
        if (CurrentState == "none")
        {
            CurrentState = stateName;
        }
    }

    /// <summary>Registers an event-driven transition from one state to another.</summary>
    public void AddTransition(string fromState, string eventName, string toState)
    {
        _transitions[(fromState, eventName)] = toState;
    }

    /// <summary>Dispatches a named event, transitioning if a matching rule exists.</summary>
    /// <returns><c>true</c> if a transition occurred.</returns>
    public bool Dispatch(string eventName)
    {
        if (_transitions.TryGetValue((CurrentState, eventName), out string? nextState))
        {
            CurrentState = nextState;
            return true;
        }
        return false;
    }

    /// <summary>Advances the active state and optional Behavior Tree deterministically.</summary>
    public void Tick(float deltaSeconds)
    {
        if (_states.TryGetValue(CurrentState, out Action<Blackboard, float>? handler))
        {
            handler(Blackboard, deltaSeconds);
        }

        if (BehaviorRoot is not null)
        {
            LastBtStatus = BehaviorRoot.Tick(Blackboard, deltaSeconds);
        }
    }

    /// <summary>Formats a human-readable debug string for the runtime F3 overlay.</summary>
    public string FormatDebugOverlay()
    {
        IReadOnlyDictionary<string, string> snap = Blackboard.GetDebugSnapshot();
        string entries = string.Join("\n", snap.Select(kv => $"  {kv.Key}: {kv.Value}"));
        return $"[AiCore F3 Inspector]\nState: {CurrentState}\nBT: {LastBtStatus}\nBlackboard:\n{entries}";
    }
}
