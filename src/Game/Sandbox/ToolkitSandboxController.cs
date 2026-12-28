// SPDX-License-Identifier: GPL-3.0-or-later
using Godot;
using TheLastInformant.Toolkits.AiCore;
using TheLastInformant.Toolkits.CameraDirector;
using TheLastInformant.Toolkits.DialogueRunner;

namespace TheLastInformant.Game.Sandbox;

/// <summary>
/// Interactive Phase 0B Toolkit Sandbox demonstrating live <see cref="CameraDirector"/> blends,
/// JSON-loaded <see cref="DialogueRunner"/> branching dialogue from <c>res://data/dialogues/sandbox_intro.json</c>,
/// and <see cref="AiAgentRuntime"/> state/Blackboard inspection via <c>F3</c>.
/// </summary>
public partial class ToolkitSandboxController : Node3D
{
    private const string DialogueJsonPath = "res://data/dialogues/sandbox_intro.json";

    private readonly CameraDirector _cameraDirector = new();
    private readonly DialogueRunner _dialogueRunner = new();
    private readonly AiAgentRuntime _aiAgent = new();
    private readonly List<string> _eventLog = new();

    private Camera3D _camera = null!;
    private Node3D _target = null!;
    private MeshInstance3D _aiDummy = null!;
    private Label _dialogueLabel = null!;
    private Label _aiOverlay = null!;
    private Label _statusLabel = null!;
    private bool _showAiOverlay = true;
    private float _aiPatrolAngle;

    /// <inheritdoc />
    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");
        _target = GetNode<Node3D>("TargetPivot");
        _aiDummy = GetNode<MeshInstance3D>("AiDummy");
        _dialogueLabel = GetNode<Label>("Hud/DialoguePanel/Margin/DialogueLabel");
        _aiOverlay = GetNode<Label>("Hud/AiOverlay");
        _statusLabel = GetNode<Label>("Hud/StatusLabel");

        SetupAiAgent();
        SetupDialogueHooks();
        ApplyCameraProfile(CameraShotProfileId.ThirdPerson, 10);
        LogEvent("Sandbox ready. Press [E] to load JSON dialogue.");
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo)
        {
            return;
        }

        switch (key.Keycode)
        {
            case Key.Key1: ApplyCameraProfile(CameraShotProfileId.ThirdPerson, 10); break;
            case Key.Key2: ApplyCameraProfile(CameraShotProfileId.FirstPerson, 10); break;
            case Key.Key3: ApplyCameraProfile(CameraShotProfileId.Cover, 10); break;
            case Key.Key4: ApplyCameraProfile(CameraShotProfileId.VehicleChase, 10); break;
            case Key.Key5: ApplyCameraProfile(CameraShotProfileId.DialogueShotA, 20); break;
            case Key.Key6: ApplyCameraProfile(CameraShotProfileId.DialogueShotB, 20); break;
            case Key.Key7: ApplyCameraProfile(CameraShotProfileId.DialogueTwoShot, 20); break;
            case Key.E: StartOrAdvanceDialogue(); break;
            case Key.Z: TrySelectChoiceIndex(0); break;
            case Key.X: TrySelectChoiceIndex(1); break;
            case Key.W: _dialogueRunner.Interrupt("player_walked_away"); break;
            case Key.Space: ToggleAiAlert(); break;
            case Key.F3:
                _showAiOverlay = !_showAiOverlay;
                _aiOverlay.Visible = _showAiOverlay;
                break;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;

        CameraBlendState camState = _cameraDirector.Update(dt);
        Vector3 desiredPos = _target.GlobalPosition + new Vector3(camState.CurrentOffset.X, camState.CurrentOffset.Y, camState.CurrentOffset.Z);
        Vector3 lookTarget = _target.GlobalPosition + new Vector3(camState.CurrentLookAtOffset.X, camState.CurrentLookAtOffset.Y, camState.CurrentLookAtOffset.Z);
        _camera.GlobalPosition = desiredPos;
        _camera.Fov = camState.CurrentFov;
        _camera.LookAt(lookTarget, Vector3.Up);

        _dialogueRunner.Tick(dt);
        _aiAgent.Tick(dt);

        if (_aiAgent.CurrentState == "patrol")
        {
            _aiPatrolAngle += dt * 0.8f;
            _aiDummy.GlobalPosition = new Vector3(MathF.Cos(_aiPatrolAngle) * 3.0f, 1.0f, MathF.Sin(_aiPatrolAngle) * 3.0f - 2.0f);
        }

        UpdateHud(camState);
    }

    private void SetupAiAgent()
    {
        _aiAgent.Blackboard.Set("alert_level", 0.0f);
        _aiAgent.Blackboard.Set("last_event", "none");
        _aiAgent.RegisterState("patrol", (bb, _) => bb.Set("alert_level", 0.0f));
        _aiAgent.RegisterState("investigate", (bb, _) => bb.Set("alert_level", 0.5f));
        _aiAgent.RegisterState("alert", (bb, _) => bb.Set("alert_level", 1.0f));
        _aiAgent.AddTransition("patrol", "noise_heard", "investigate");
        _aiAgent.AddTransition("investigate", "target_seen", "alert");
        _aiAgent.AddTransition("alert", "clear", "patrol");
    }

    private void SetupDialogueHooks()
    {
        _dialogueRunner.ExpressionTriggered += (speaker, expr) => LogEvent($"Expression: {speaker} -> {expr}");
        _dialogueRunner.VoiceClipRequested += (speaker, clip) => LogEvent($"Voice: {speaker} -> {clip}");
        _dialogueRunner.MutationHandler += mutation =>
        {
            _aiAgent.Blackboard.Set("last_event", mutation);
            LogEvent($"Mutation: {mutation}");
        };
        _dialogueRunner.DialogueInterrupted += reason => LogEvent($"Dialogue interrupted ({reason})");
        _dialogueRunner.DialogueEnded += () =>
        {
            ApplyCameraProfile(CameraShotProfileId.ThirdPerson, 10);
            LogEvent("Dialogue ended.");
        };
    }

    private void ApplyCameraProfile(CameraShotProfileId profile, int priority)
    {
        _cameraDirector.RegisterRig(CameraDirector.CreatePreset("sandbox_active", profile, priority));
    }

    private void StartOrAdvanceDialogue()
    {
        if (!_dialogueRunner.IsActive)
        {
            using Godot.FileAccess? file = Godot.FileAccess.Open(DialogueJsonPath, Godot.FileAccess.ModeFlags.Read);
            if (file is null)
            {
                LogEvent($"ERROR: Failed to open {DialogueJsonPath}");
                return;
            }
            string json = file.GetAsText();
            _dialogueRunner.StartFromJson(json);
            ApplyCameraProfile(CameraShotProfileId.DialogueShotA, 20);
            LogEvent($"Loaded {DialogueJsonPath}");
            return;
        }

        _dialogueRunner.Advance();
    }

    private void TrySelectChoiceIndex(int index)
    {
        IReadOnlyList<DialogueChoice> choices = _dialogueRunner.GetAvailableChoices();
        if (index >= 0 && index < choices.Count)
        {
            _dialogueRunner.SelectChoice(choices[index].Id);
        }
    }

    private void ToggleAiAlert()
    {
        switch (_aiAgent.CurrentState)
        {
            case "patrol": _aiAgent.Dispatch("noise_heard"); break;
            case "investigate": _aiAgent.Dispatch("target_seen"); break;
            default: _aiAgent.Dispatch("clear"); break;
        }
    }

    private void LogEvent(string msg)
    {
        _eventLog.Add(msg);
        if (_eventLog.Count > 4)
        {
            _eventLog.RemoveAt(0);
        }
        GD.Print($"[SANDBOX] {msg}");
    }

    private void UpdateHud(CameraBlendState camState)
    {
        _statusLabel.Text =
            $"THE LAST INFORMANT — Phase 0B Toolkit Sandbox\n" +
            $"Camera: {camState.ActiveProfile} (FOV {camState.CurrentFov:F1})\n" +
            $"[1-7] Camera Profiles | [E] Start/Advance Dialogue | [Z/X] Choices | [W] Walk-Away Interrupt | [Space] Cycle AI | [F3] Toggle Overlay";

        if (_dialogueRunner.CurrentNode is DialogueNode node)
        {
            string text = $"{node.SpeakerId}: \"{node.Text}\"";
            IReadOnlyList<DialogueChoice> choices = _dialogueRunner.GetAvailableChoices();
            if (choices.Count > 0)
            {
                text += $"\n(Timer: {_dialogueRunner.RemainingChoiceTime:F1}s)";
                for (int i = 0; i < choices.Count; i++)
                {
                    string key = i == 0 ? "Z" : "X";
                    text += $"\n  [{key}] {choices[i].Text}";
                }
            }
            else
            {
                text += "\n  [E] Continue";
            }
            _dialogueLabel.Text = text;
        }
        else
        {
            _dialogueLabel.Text = string.Join("\n", _eventLog);
        }

        if (_showAiOverlay)
        {
            _aiOverlay.Text = _aiAgent.FormatDebugOverlay();
        }
    }
}
