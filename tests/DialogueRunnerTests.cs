// SPDX-License-Identifier: GPL-3.0-or-later
using TheLastInformant.Toolkits.DialogueRunner;
using Xunit;

namespace TheLastInformant.Tests;

public sealed class DialogueRunnerTests
{
    private const string SampleJson = """
    {
      "id": "test_dlg",
      "start_node_id": "n1",
      "nodes": [
        {
          "id": "n1",
          "speaker_id": "chr_vikram_deshmukh",
          "text": "Stay sharp.",
          "expression_tag": "expr_tense",
          "voice_clip": "assets/audio/voice/en/vo_test.ogg",
          "choice_timeout_sec": 3.0,
          "default_choice_id": "c_fallback",
          "choices": [
            { "id": "c_cond", "text": "Secret option", "condition": "has_clue", "mutation": "used_clue", "next_node_id": "n2" },
            { "id": "c_fallback", "text": "Keep quiet", "mutation": "stayed_quiet", "next_node_id": "n2" }
          ]
        },
        { "id": "n2", "speaker_id": "chr_arjun_rao", "text": "Understood.", "next_node_id": null }
      ]
    }
    """;

    [Fact]
    public void StartFromJson_FiresExpressionAndVoiceAndFiltersConditions()
    {
        var runner = new DialogueRunner { ConditionEvaluator = key => key == "has_clue" && false };
        string? exprSeen = null;
        string? clipSeen = null;
        runner.ExpressionTriggered += (_, expr) => exprSeen = expr;
        runner.VoiceClipRequested += (_, clip) => clipSeen = clip;

        runner.StartFromJson(SampleJson);
        Assert.Equal("expr_tense", exprSeen);
        Assert.Equal("assets/audio/voice/en/vo_test.ogg", clipSeen);
        Assert.Single(runner.GetAvailableChoices());
        Assert.Equal("c_fallback", runner.GetAvailableChoices()[0].Id);
    }

    [Fact]
    public void Tick_AutoSelectsDefaultChoiceOnTimeoutAndInvokesMutation()
    {
        var runner = new DialogueRunner();
        string? mutation = null;
        runner.MutationHandler += m => mutation = m;

        runner.StartFromJson(SampleJson);
        runner.Tick(3.5f);

        Assert.Equal("stayed_quiet", mutation);
        Assert.Equal("n2", runner.CurrentNode?.Id);
    }

    [Fact]
    public void Interrupt_ClearsActiveNodeAndFiresEvent()
    {
        var runner = new DialogueRunner();
        string? reasonSeen = null;
        runner.DialogueInterrupted += r => reasonSeen = r;

        runner.StartFromJson(SampleJson);
        runner.Interrupt("player_walked_away");

        Assert.False(runner.IsActive);
        Assert.Equal("player_walked_away", reasonSeen);
    }
}
