// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheLastInformant.Toolkits.DialogueRunner;

/// <summary>Root JSON document describing a branching dialogue conversation.</summary>
public sealed class DialogueGraph
{
    /// <summary>Unique conversation identifier.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>Identifier of the first node played when the conversation begins.</summary>
    [JsonPropertyName("start_node_id")]
    public string StartNodeId { get; set; } = string.Empty;

    /// <summary>Ordered list of dialogue nodes in this conversation.</summary>
    [JsonPropertyName("nodes")]
    public List<DialogueNode> Nodes { get; set; } = new();
}

/// <summary>Single spoken line node inside a <see cref="DialogueGraph"/>.</summary>
public sealed class DialogueNode
{
    /// <summary>Unique node identifier within the conversation.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>Speaker identifier (matches character asset ID).</summary>
    [JsonPropertyName("speaker_id")]
    public string SpeakerId { get; set; } = string.Empty;

    /// <summary>Subtitle text displayed to the player.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Optional relative voice-over clip path (e.g. <c>assets/audio/voice/en/vo_m01_001.ogg</c>).</summary>
    [JsonPropertyName("voice_clip")]
    public string? VoiceClip { get; set; }

    /// <summary>Optional facial expression blendshape key (e.g. <c>expr_tense</c>).</summary>
    [JsonPropertyName("expression_tag")]
    public string? ExpressionTag { get; set; }

    /// <summary>Optional camera shot hint (e.g. <c>dialogue_shot_a</c>).</summary>
    [JsonPropertyName("camera_shot")]
    public string? CameraShot { get; set; }

    /// <summary>Optional next node ID when no choices are present.</summary>
    [JsonPropertyName("next_node_id")]
    public string? NextNodeId { get; set; }

    /// <summary>Optional mutation key executed when entering this node.</summary>
    [JsonPropertyName("on_enter_mutation")]
    public string? OnEnterMutation { get; set; }

    /// <summary>Optional branching player choices.</summary>
    [JsonPropertyName("choices")]
    public List<DialogueChoice> Choices { get; set; } = new();

    /// <summary>Optional choice timeout in seconds (0 disables timeout).</summary>
    [JsonPropertyName("choice_timeout_sec")]
    public float ChoiceTimeoutSec { get; set; }

    /// <summary>Choice ID auto-selected if <see cref="ChoiceTimeoutSec"/> expires.</summary>
    [JsonPropertyName("default_choice_id")]
    public string? DefaultChoiceId { get; set; }
}

/// <summary>Branching player choice attached to a <see cref="DialogueNode"/>.</summary>
public sealed class DialogueChoice
{
    /// <summary>Unique choice identifier within the node.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>Button/subtitle label shown to the player.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>Next node ID when chosen.</summary>
    [JsonPropertyName("next_node_id")]
    public string? NextNodeId { get; set; }

    /// <summary>Optional condition key evaluated before displaying/allowing this choice.</summary>
    [JsonPropertyName("condition")]
    public string? Condition { get; set; }

    /// <summary>Optional mutation key invoked when this choice is selected.</summary>
    [JsonPropertyName("mutation")]
    public string? Mutation { get; set; }
}

/// <summary>
/// Deterministic pure-C# branching dialogue runtime supporting JSON schemas,
/// condition/mutation hooks, timed choices, subtitle cadence, voice-clip hooks,
/// facial-expression events, and graceful walk-away interruption cleanup.
/// </summary>
public sealed class DialogueRunner
{
    private readonly Dictionary<string, DialogueNode> _nodes = new(StringComparer.Ordinal);
    private DialogueNode? _currentNode;
    private float _choiceTimer;

    /// <summary>Delegate evaluating whether a named condition is satisfied.</summary>
    public Func<string, bool>? ConditionEvaluator { get; set; }

    /// <summary>Delegate executing a named state mutation.</summary>
    public Action<string>? MutationHandler { get; set; }

    /// <summary>Fired when a node triggers a facial expression blendshape change.</summary>
    public event Action<string, string>? ExpressionTriggered;

    /// <summary>Fired when a node requests playback of a voice-over clip path.</summary>
    public event Action<string, string>? VoiceClipRequested;

    /// <summary>Fired when a conversation is interrupted (e.g., player walk-away or weapon draw).</summary>
    public event Action<string>? DialogueInterrupted;

    /// <summary>Fired when a conversation completes naturally.</summary>
    public event Action? DialogueEnded;

    /// <summary>Gets whether a conversation is currently active.</summary>
    public bool IsActive => _currentNode is not null;

    /// <summary>Gets the currently active node, if any.</summary>
    public DialogueNode? CurrentNode => _currentNode;

    /// <summary>Gets the remaining seconds on the active choice timeout.</summary>
    public float RemainingChoiceTime => MathF.Max(0f, _choiceTimer);

    /// <summary>Computes deterministic subtitle duration in seconds (~14 chars/sec, clamped 1.8–8.0 s).</summary>
    public static float ComputeSubtitleDuration(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 1.8f;
        }
        return Math.Clamp(text.Length / 14.0f, 1.8f, 8.0f);
    }

    /// <summary>Deserializes a <see cref="DialogueGraph"/> from JSON text and starts it.</summary>
    public void StartFromJson(string json)
    {
        DialogueGraph graph = JsonSerializer.Deserialize<DialogueGraph>(json)
            ?? throw new InvalidDataException("Dialogue JSON deserialized to null.");
        Start(graph);
    }

    /// <summary>Starts a loaded <see cref="DialogueGraph"/> at its <c>start_node_id</c>.</summary>
    public void Start(DialogueGraph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        _nodes.Clear();
        foreach (DialogueNode node in graph.Nodes)
        {
            _nodes[node.Id] = node;
        }

        if (!_nodes.TryGetValue(graph.StartNodeId, out DialogueNode? startNode))
        {
            throw new InvalidOperationException($"Start node '{graph.StartNodeId}' not found in dialogue '{graph.Id}'.");
        }

        EnterNode(startNode);
    }

    /// <summary>Returns choices on the current node that pass the optional <see cref="ConditionEvaluator"/>.</summary>
    public IReadOnlyList<DialogueChoice> GetAvailableChoices()
    {
        if (_currentNode is null || _currentNode.Choices.Count == 0)
        {
            return Array.Empty<DialogueChoice>();
        }

        return _currentNode.Choices
            .Where(c => string.IsNullOrEmpty(c.Condition) || (ConditionEvaluator?.Invoke(c.Condition) ?? true))
            .ToList();
    }

    /// <summary>Advances the dialogue from a linear node (no choices) to its <c>next_node_id</c>.</summary>
    public void Advance()
    {
        if (_currentNode is null || _currentNode.Choices.Count > 0)
        {
            return;
        }

        MoveToNode(_currentNode.NextNodeId);
    }

    /// <summary>Selects a branching choice by identifier.</summary>
    public bool SelectChoice(string choiceId)
    {
        if (_currentNode is null)
        {
            return false;
        }

        DialogueChoice? choice = GetAvailableChoices().FirstOrDefault(c => c.Id == choiceId);
        if (choice is null)
        {
            return false;
        }

        if (!string.IsNullOrEmpty(choice.Mutation))
        {
            MutationHandler?.Invoke(choice.Mutation);
        }

        MoveToNode(choice.NextNodeId);
        return true;
    }

    /// <summary>Ticks timed choices; auto-selects <c>default_choice_id</c> when time expires.</summary>
    public void Tick(float deltaSeconds)
    {
        if (_currentNode is null || _currentNode.ChoiceTimeoutSec <= 0f || _currentNode.Choices.Count == 0)
        {
            return;
        }

        _choiceTimer -= MathF.Max(0f, deltaSeconds);
        if (_choiceTimer <= 0f)
        {
            string fallback = _currentNode.DefaultChoiceId ?? _currentNode.Choices[0].Id;
            SelectChoice(fallback);
        }
    }

    /// <summary>Cleanly terminates the active conversation due to walk-away, combat, or damage.</summary>
    public void Interrupt(string reason)
    {
        if (_currentNode is null)
        {
            return;
        }

        _currentNode = null;
        _choiceTimer = 0f;
        DialogueInterrupted?.Invoke(reason);
    }

    private void EnterNode(DialogueNode node)
    {
        _currentNode = node;
        _choiceTimer = node.ChoiceTimeoutSec;

        if (!string.IsNullOrEmpty(node.OnEnterMutation))
        {
            MutationHandler?.Invoke(node.OnEnterMutation);
        }

        if (!string.IsNullOrEmpty(node.ExpressionTag))
        {
            ExpressionTriggered?.Invoke(node.SpeakerId, node.ExpressionTag);
        }

        if (!string.IsNullOrEmpty(node.VoiceClip))
        {
            VoiceClipRequested?.Invoke(node.SpeakerId, node.VoiceClip);
        }
    }

    private void MoveToNode(string? nextId)
    {
        if (string.IsNullOrEmpty(nextId) || !_nodes.TryGetValue(nextId, out DialogueNode? nextNode))
        {
            _currentNode = null;
            _choiceTimer = 0f;
            DialogueEnded?.Invoke();
            return;
        }

        EnterNode(nextNode);
    }
}
