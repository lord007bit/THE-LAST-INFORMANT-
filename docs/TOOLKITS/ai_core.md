# Toolkit Guide: `AiCore`

**Location:** `src/Toolkits/AiCore/`  
**Dependencies:** Pure C# (.NET 10) — 100% offline deterministic execution.

## Overview
Combines a typed `Blackboard`, an event-driven deterministic state machine (`AiAgentRuntime`), and minimal composable Behavior Tree nodes (`BtSequence`, `BtSelector`, `BtCondition`, `BtAction`).

## F3 Debug Inspector
Call `agent.FormatDebugOverlay()` to render active state, last BT tick status, and all Blackboard key-value pairs cleanly inside the runtime `F3` overlay.
