<div align="center">

![Unity ACP](https://github.com/DotHarness/resources/raw/master/unity-acp/banner.png)

Chat with any [ACP](https://agentclientprotocol.com) agent in the Unity Editor.

</div>

## Install

In Unity, open **Window > Package Manager**, choose **+ > Add package from git URL**, and enter:

```
https://github.com/DotHarness/unity-acp.git?path=/Packages/com.dotharness.unity-acp
```

## Requirements

- Unity 2021.3 or later
- Mono

## Connect

Open **Project Settings > DotCraft** and pick an **Agent**:

- **DotCraft** starts DotCraft with **DotCraft Command** (default `dotcraft`). With **DotCraft AppServer** set to **Local via Hub**, Unity starts or reuses DotCraft Hub for the workspace. Set it to **Remote AppServer** to connect to a **Remote URL** (`ws://` or `wss://`) with an optional **Remote Token**.
- **Custom ACP** runs any ACP agent from **Command** and **Arguments**.

**Workspace Path** sets the agent's working directory and defaults to the Unity project root. It must already contain a `.craft` folder, so run `dotcraft` there once first.

Then open **Tools > DotCraft > AI Assistant** and select **Connect**.

To let agents automate the Unity Editor, use [dotcraft-unity](https://github.com/DotHarness/dotcraft-unity).
