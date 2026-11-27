using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DotCraft.Editor.Protocol
{
    #region ACP Initialize

    public sealed class InitializeParams
    {
        [JsonProperty("protocolVersion")]
        public int ProtocolVersion { get; set; }

        [JsonProperty("clientCapabilities")]
        public ClientCapabilities ClientCapabilities { get; set; }

        [JsonProperty("clientInfo")]
        public ClientInfo ClientInfo { get; set; }
    }

    public sealed class ClientInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; } = "";
    }

    public sealed class ClientCapabilities
    {
        [JsonProperty("fs", NullValueHandling = NullValueHandling.Ignore)]
        public FsCapabilities Fs { get; set; }

        [JsonProperty("terminal")]
        public bool Terminal { get; set; }
    }

    public sealed class FsCapabilities
    {
        [JsonProperty("readTextFile")]
        public bool ReadTextFile { get; set; }

        [JsonProperty("writeTextFile")]
        public bool WriteTextFile { get; set; }

        public static FsCapabilities All => new() { ReadTextFile = true, WriteTextFile = true };
    }

    public sealed class InitializeResult
    {
        [JsonProperty("protocolVersion")]
        public int ProtocolVersion { get; set; }

        [JsonProperty("agentCapabilities")]
        public AgentCapabilities AgentCapabilities { get; set; } = new();

        [JsonProperty("agentInfo")]
        public AgentInfo AgentInfo { get; set; } = new();

        [JsonProperty("authMethods", NullValueHandling = NullValueHandling.Ignore)]
        public AuthMethod[] AuthMethods { get; set; }
    }

    #endregion

    #region ACP Authentication

    public sealed class AuthMethod
    {
        [JsonProperty("id")]
        public string Id { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
    }

    public sealed class AuthenticateParams
    {
        [JsonProperty("methodId")]
        public string MethodId { get; set; } = "";
    }

    public sealed class AuthenticateResult
    {
    }

    public sealed class AgentCapabilities
    {
        [JsonProperty("loadSession")]
        public bool LoadSession { get; set; }

        [JsonProperty("sessionCapabilities", NullValueHandling = NullValueHandling.Ignore)]
        public SessionCapabilities SessionCapabilities { get; set; }

        [JsonProperty("promptCapabilities", NullValueHandling = NullValueHandling.Ignore)]
        public PromptCapabilities PromptCapabilities { get; set; }

        [JsonProperty("_meta", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, JToken> Meta { get; set; }
    }

    public sealed class SessionCapabilities
    {
        [JsonProperty("list", NullValueHandling = NullValueHandling.Ignore)]
        public JObject List { get; set; }

        [JsonProperty("delete", NullValueHandling = NullValueHandling.Ignore)]
        public JObject Delete { get; set; }
    }

    public sealed class PromptCapabilities
    {
        [JsonProperty("image")]
        public bool Image { get; set; }

        [JsonProperty("audio")]
        public bool Audio { get; set; }

        [JsonProperty("embeddedContext")]
        public bool EmbeddedContext { get; set; }
    }

    public sealed class AgentInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("version", NullValueHandling = NullValueHandling.Ignore)]
        public string Version { get; set; }
    }

    #endregion

    #region ACP Session/New & Session/Load

    public sealed class AcpEnvVariable
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("value")]
        public string Value { get; set; } = "";
    }

    public sealed class AcpHttpHeader
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("value")]
        public string Value { get; set; } = "";
    }

    public sealed class SessionNewParams
    {
        [JsonProperty("cwd")]
        public string Cwd { get; set; } = "";

        [JsonProperty("mcpServers", NullValueHandling = NullValueHandling.Include)]
        public List<AcpMcpServer> McpServers { get; set; } = new();
    }

    public sealed class AcpMcpServer
    {
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("command", NullValueHandling = NullValueHandling.Ignore)]
        public string Command { get; set; }

        [JsonProperty("args", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Args { get; set; }

        [JsonProperty("env", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpEnvVariable> Env { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("headers", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpHttpHeader> Headers { get; set; }
    }

    public sealed class SessionNewResult
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("configOptions", NullValueHandling = NullValueHandling.Ignore)]
        public List<ConfigOption> ConfigOptions { get; set; }
    }

    public sealed class SessionLoadParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("cwd")]
        public string Cwd { get; set; } = "";

        [JsonProperty("mcpServers", NullValueHandling = NullValueHandling.Include)]
        public List<AcpMcpServer> McpServers { get; set; } = new();
    }

    public sealed class SessionLoadResult
    {
        [JsonProperty("configOptions", NullValueHandling = NullValueHandling.Ignore)]
        public List<ConfigOption> ConfigOptions { get; set; }
    }

    #endregion

    #region ACP Session/List & Session/Delete

    public sealed class SessionListParams
    {
        [JsonProperty("cwd", NullValueHandling = NullValueHandling.Ignore)]
        public string Cwd { get; set; }

        [JsonProperty("cursor", NullValueHandling = NullValueHandling.Ignore)]
        public string Cursor { get; set; }
    }

    public sealed class SessionListResult
    {
        [JsonProperty("sessions")]
        public List<SessionListEntry> Sessions { get; set; } = new();

        [JsonProperty("nextCursor", NullValueHandling = NullValueHandling.Ignore)]
        public string NextCursor { get; set; }
    }

    public sealed class SessionListEntry
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("updatedAt", NullValueHandling = NullValueHandling.Ignore)]
        public string UpdatedAt { get; set; }

        [JsonProperty("cwd")]
        public string Cwd { get; set; } = "";
    }

    public sealed class SessionDeleteParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";
    }

    public sealed class SessionDeleteResult
    {
    }

    #endregion

    #region ACP Session/Prompt

    public sealed class SessionPromptParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("prompt")]
        public List<AcpContentBlock> Prompt { get; set; } = new();
    }

    public sealed class AcpContentBlock
    {
        [JsonProperty("type")]
        public string Type { get; set; } = "text";

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }

        [JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
        public string Data { get; set; }

        [JsonProperty("mimeType", NullValueHandling = NullValueHandling.Ignore)]
        public string MimeType { get; set; }

        [JsonProperty("resource", NullValueHandling = NullValueHandling.Ignore)]
        public AcpEmbeddedResource Resource { get; set; }
    }

    public sealed class AcpEmbeddedResource
    {
        [JsonProperty("uri")]
        public string Uri { get; set; } = "";

        [JsonProperty("mimeType", NullValueHandling = NullValueHandling.Ignore)]
        public string MimeType { get; set; }

        [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
        public string Text { get; set; }
    }

    public sealed class SessionPromptResult
    {
        [JsonProperty("stopReason")]
        public string StopReason { get; set; } = "end_turn";
    }

    #endregion

    #region ACP Session/Update (Notification)

    public sealed class SessionUpdateParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("update")]
        public AcpSessionUpdate Update { get; set; } = new();
    }

    public sealed class AcpSessionUpdate
    {
        [JsonProperty("sessionUpdate")]
        public string SessionUpdate { get; set; } = "";

        [JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
        public JToken Content { get; set; }

        [JsonProperty("toolCallId", NullValueHandling = NullValueHandling.Ignore)]
        public string ToolCallId { get; set; }

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("kind", NullValueHandling = NullValueHandling.Ignore)]
        public string Kind { get; set; }

        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        [JsonProperty("locations", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpToolCallLocation> Locations { get; set; }

        [JsonProperty("entries", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpPlanEntry> Entries { get; set; }

        [JsonProperty("availableCommands", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpSlashCommand> AvailableCommands { get; set; }

        [JsonProperty("configOptions", NullValueHandling = NullValueHandling.Ignore)]
        public List<ConfigOption> ConfigOptions { get; set; }

        [JsonProperty("currentModeId", NullValueHandling = NullValueHandling.Ignore)]
        public string CurrentModeId { get; set; }
    }

    public sealed class AcpToolCallLocation
    {
        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("line", NullValueHandling = NullValueHandling.Ignore)]
        public uint? Line { get; set; }
    }

    public sealed class AcpPlanEntry
    {
        [JsonProperty("content")]
        public string Content { get; set; } = "";

        [JsonProperty("priority")]
        public string Priority { get; set; } = AcpPlanEntryPriority.Medium;

        [JsonProperty("status")]
        public string Status { get; set; } = AcpToolStatus.Pending;
    }

    #endregion

    #region ACP Session/SetConfigOption & Session/Cancel

    public sealed class SessionSetConfigOptionParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("configId")]
        public string ConfigId { get; set; } = "";

        [JsonProperty("value")]
        public string Value { get; set; } = "";
    }

    public sealed class SessionSetConfigOptionResult
    {
        [JsonProperty("configOptions")]
        public List<ConfigOption> ConfigOptions { get; set; } = new();
    }

    public sealed class SessionCancelParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";
    }

    #endregion

    #region ACP RequestPermission (Agent → Client)

    public sealed class RequestPermissionParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("toolCall")]
        public AcpToolCallInfo ToolCall { get; set; } = new();

        [JsonProperty("options")]
        public List<PermissionOption> Options { get; set; } = new();
    }

    public sealed class AcpToolCallInfo
    {
        [JsonProperty("toolCallId")]
        public string ToolCallId { get; set; } = "";

        [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        [JsonProperty("kind", NullValueHandling = NullValueHandling.Ignore)]
        public string Kind { get; set; }

        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }
    }

    public sealed class PermissionOption
    {
        [JsonProperty("optionId")]
        public string OptionId { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("kind")]
        public string Kind { get; set; } = "";
    }

    public sealed class RequestPermissionResult
    {
        [JsonProperty("outcome")]
        public PermissionOutcome Outcome { get; set; } = new();
    }

    public sealed class PermissionOutcome
    {
        [JsonProperty("outcome")]
        public string Outcome { get; set; } = "";

        [JsonProperty("optionId", NullValueHandling = NullValueHandling.Ignore)]
        public string OptionId { get; set; }
    }

    #endregion

    #region ACP fs/* (Agent → Client)

    public sealed class FsReadTextFileParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("line", NullValueHandling = NullValueHandling.Ignore)]
        public uint? Line { get; set; }

        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public uint? Limit { get; set; }
    }

    public sealed class FsReadTextFileResult
    {
        [JsonProperty("content")]
        public string Content { get; set; } = "";
    }

    public sealed class FsWriteTextFileParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("content")]
        public string Content { get; set; } = "";
    }

    #endregion

    #region ACP terminal/* (Agent → Client)

    public sealed class TerminalCreateParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("command")]
        public string Command { get; set; } = "";

        [JsonProperty("args", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Args { get; set; }

        [JsonProperty("env", NullValueHandling = NullValueHandling.Ignore)]
        public List<AcpEnvVariable> Env { get; set; }

        [JsonProperty("cwd", NullValueHandling = NullValueHandling.Ignore)]
        public string Cwd { get; set; }

        [JsonProperty("outputByteLimit", NullValueHandling = NullValueHandling.Ignore)]
        public ulong? OutputByteLimit { get; set; }
    }

    public sealed class TerminalCreateResult
    {
        [JsonProperty("terminalId")]
        public string TerminalId { get; set; } = "";
    }

    public sealed class TerminalOutputParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; } = "";
    }

    public sealed class TerminalExitStatus
    {
        [JsonProperty("exitCode", NullValueHandling = NullValueHandling.Ignore)]
        public uint? ExitCode { get; set; }

        [JsonProperty("signal", NullValueHandling = NullValueHandling.Ignore)]
        public string Signal { get; set; }
    }

    public sealed class TerminalOutputResult
    {
        [JsonProperty("output")]
        public string Output { get; set; } = "";

        [JsonProperty("truncated")]
        public bool Truncated { get; set; }

        [JsonProperty("exitStatus", NullValueHandling = NullValueHandling.Ignore)]
        public TerminalExitStatus ExitStatus { get; set; }
    }

    public sealed class TerminalWaitForExitParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; } = "";
    }

    public sealed class TerminalWaitForExitResult
    {
        [JsonProperty("exitCode", NullValueHandling = NullValueHandling.Ignore)]
        public uint? ExitCode { get; set; }

        [JsonProperty("signal", NullValueHandling = NullValueHandling.Ignore)]
        public string Signal { get; set; }
    }

    public sealed class TerminalKillParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; } = "";
    }

    public sealed class TerminalReleaseParams
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; } = "";

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; } = "";
    }

    #endregion

    #region ACP Slash Commands & Config Options

    public sealed class AcpSlashCommand
    {
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description")]
        public string Description { get; set; } = "";

        [JsonProperty("input", NullValueHandling = NullValueHandling.Ignore)]
        public AcpCommandInput Input { get; set; }
    }

    public sealed class AcpCommandInput
    {
        [JsonProperty("hint")]
        public string Hint { get; set; } = "";
    }

    public sealed class ConfigOption
    {
        [JsonProperty("id")]
        public string Id { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty("category", NullValueHandling = NullValueHandling.Ignore)]
        public string Category { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; } = "select";

        [JsonProperty("currentValue")]
        public string CurrentValue { get; set; } = "";

        [JsonProperty("options")]
        [JsonConverter(typeof(ConfigOptionValuesConverter))]
        public List<ConfigOptionValue> Options { get; set; } = new();
    }

    public sealed class ConfigOptionValue
    {
        [JsonProperty("value")]
        public string Value { get; set; } = "";

        [JsonProperty("name")]
        public string Name { get; set; } = "";

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
    }

    /// <summary>
    /// Reads both flat ACP <c>SessionConfigSelectOption[]</c> and grouped <c>SessionConfigSelectGroup[]</c>.
    /// </summary>
    public sealed class ConfigOptionValuesConverter : JsonConverter<List<ConfigOptionValue>>
    {
        public override List<ConfigOptionValue> ReadJson(
            JsonReader reader,
            Type objectType,
            List<ConfigOptionValue> existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            var result = new List<ConfigOptionValue>();
            if (reader.TokenType != JsonToken.StartArray)
                return result;

            var array = JArray.Load(reader);
            foreach (var item in array)
            {
                if (item is not JObject obj)
                    continue;

                if (obj["options"] is JArray groupOptions)
                {
                    foreach (var nested in groupOptions)
                    {
                        var option = nested.ToObject<ConfigOptionValue>(serializer);
                        if (option != null)
                            result.Add(option);
                    }
                }
                else
                {
                    var option = obj.ToObject<ConfigOptionValue>(serializer);
                    if (option != null)
                        result.Add(option);
                }
            }

            return result;
        }

        public override void WriteJson(JsonWriter writer, List<ConfigOptionValue> value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value ?? new List<ConfigOptionValue>());
        }
    }

    #endregion

    #region ACP Constants

    public static class AcpMethods
    {
        // Client → Agent
        public const string Initialize = "initialize";
        public const string Authenticate = "authenticate";
        public const string SessionNew = "session/new";
        public const string SessionLoad = "session/load";
        public const string SessionList = "session/list";
        public const string SessionDelete = "session/delete";
        public const string SessionPrompt = "session/prompt";
        public const string SessionCancel = "session/cancel";
        public const string SessionSetConfigOption = "session/set_config_option";

        // Agent → Client
        public const string SessionUpdate = "session/update";
        public const string RequestPermission = "session/request_permission";
        public const string FsReadTextFile = "fs/read_text_file";
        public const string FsWriteTextFile = "fs/write_text_file";
        public const string TerminalCreate = "terminal/create";
        public const string TerminalOutput = "terminal/output";
        public const string TerminalWaitForExit = "terminal/wait_for_exit";
        public const string TerminalKill = "terminal/kill";
        public const string TerminalRelease = "terminal/release";
    }

    public static class AcpToolKind
    {
        public const string Read = "read";
        public const string Edit = "edit";
        public const string Delete = "delete";
        public const string Move = "move";
        public const string Search = "search";
        public const string Execute = "execute";
        public const string Think = "think";
        public const string Fetch = "fetch";
        public const string SwitchMode = "switch_mode";
        public const string Other = "other";
    }

    public static class AcpToolStatus
    {
        public const string Pending = "pending";
        public const string InProgress = "in_progress";
        public const string Completed = "completed";
        public const string Failed = "failed";
    }

    public static class AcpPlanEntryPriority
    {
        public const string High = "high";
        public const string Medium = "medium";
        public const string Low = "low";
    }

    public static class AcpPermissionKind
    {
        public const string AllowOnce = "allow_once";
        public const string AllowAlways = "allow_always";
        public const string RejectOnce = "reject_once";
        public const string RejectAlways = "reject_always";
    }

    public static class AcpStopReason
    {
        public const string EndTurn = "end_turn";
        public const string MaxTokens = "max_tokens";
        public const string MaxTurnRequests = "max_turn_requests";
        public const string Refusal = "refusal";
        public const string Cancelled = "cancelled";
    }

    public static class AcpUpdateKind
    {
        public const string AgentMessageChunk = "agent_message_chunk";
        public const string UserMessageChunk = "user_message_chunk";
        public const string AgentThoughtChunk = "agent_thought_chunk";
        public const string ToolCall = "tool_call";
        public const string ToolCallUpdate = "tool_call_update";
        public const string Plan = "plan";
        public const string ConfigOptionsUpdate = "config_option_update";
        public const string AvailableCommandsUpdate = "available_commands_update";
        public const string CurrentModeUpdate = "current_mode_update";
    }

    #endregion
}
