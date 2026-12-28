// SPDX-License-Identifier: GPL-3.0-or-later
using TheLastInformant.Toolkits.AiCore;
using Xunit;

namespace TheLastInformant.Tests;

public sealed class AiCoreTests
{
    [Fact]
    public void StateMachineAndBlackboard_TransitionAndDebugOverlayWork()
    {
        var ai = new AiAgentRuntime();
        ai.Blackboard.Set("alert_level", 0.0f);
        ai.RegisterState("patrol");
        ai.RegisterState("alert", (bb, _) => bb.Set("alert_level", 1.0f));
        ai.AddTransition("patrol", "spotted", "alert");

        Assert.Equal("patrol", ai.CurrentState);
        Assert.True(ai.Dispatch("spotted"));
        ai.Tick(0.1f);

        Assert.Equal("alert", ai.CurrentState);
        Assert.Equal(1.0f, ai.Blackboard.Get("alert_level", 0.0f));
        Assert.Contains("State: alert", ai.FormatDebugOverlay());
    }

    [Fact]
    public void BehaviorTree_SelectorAndSequenceEvaluateDeterministically()
    {
        var ai = new AiAgentRuntime();
        ai.Blackboard.Set("has_target", true);
        ai.BehaviorRoot = new BtSelector(
            new BtSequence(
                new BtCondition(bb => bb.Get("has_target", false)),
                new BtAction((bb, _) => { bb.Set("engaged", true); return BtStatus.Success; })),
            new BtAction((_, _) => BtStatus.Failure));

        ai.Tick(0.016f);
        Assert.Equal(BtStatus.Success, ai.LastBtStatus);
        Assert.True(ai.Blackboard.Get("engaged", false));
    }
}
