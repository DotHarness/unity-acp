using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DotCraft.Editor.Protocol;

namespace DotCraft.Editor.Connection
{
    public sealed class TerminalExecutor : IDisposable
    {
        private readonly ConcurrentDictionary<string, TerminalInstance> _terminals = new();
        private int _nextId;

        public string Create(
            string command,
            IReadOnlyList<string> args = null,
            string cwd = null,
            IReadOnlyList<AcpEnvVariable> env = null,
            ulong? outputByteLimit = null)
        {
            var terminalId = Interlocked.Increment(ref _nextId).ToString();

            var startInfo = new ProcessStartInfo
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            if (args is { Count: > 0 })
            {
                startInfo.FileName = command;
                foreach (var arg in args)
                    startInfo.ArgumentList.Add(arg ?? "");
            }
            else
            {
#if UNITY_EDITOR_WIN
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = $"/c {command}";
#else
                startInfo.FileName = "/bin/bash";
                startInfo.Arguments = $"-c \"{command}\"";
#endif
            }

            if (!string.IsNullOrEmpty(cwd))
                startInfo.WorkingDirectory = cwd;

            if (env != null)
            {
                foreach (var entry in env)
                {
                    if (!string.IsNullOrEmpty(entry?.Name))
                        startInfo.EnvironmentVariables[entry.Name] = entry.Value ?? "";
                }
            }

            try
            {
                var process = Process.Start(startInfo);
                if (process == null)
                    throw new InvalidOperationException("Failed to start terminal process.");

                var terminal = new TerminalInstance
                {
                    Process = process,
                    Output = new StringBuilder(),
                    OutputByteLimit = outputByteLimit,
                    StartTime = DateTime.Now
                };

                Task.Run(() => CollectOutputAsync(terminal, process.StandardOutput, process.StandardError));
                _terminals[terminalId] = terminal;
                return terminalId;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[DotCraft] Failed to create terminal: {ex.Message}");
                throw;
            }
        }

        public (string output, bool truncated, int? exitCode) GetOutput(string terminalId)
        {
            if (!_terminals.TryGetValue(terminalId, out var terminal))
                throw new InvalidOperationException($"Terminal '{terminalId}' not found.");

            lock (terminal.Output)
            {
                var output = terminal.Output.ToString();
                var exitCode = terminal.Process.HasExited ? terminal.Process.ExitCode : (int?)null;
                return (output, terminal.Truncated, exitCode);
            }
        }

        public async Task<int?> WaitForExitAsync(string terminalId, CancellationToken ct = default)
        {
            if (!_terminals.TryGetValue(terminalId, out var terminal))
                throw new InvalidOperationException($"Terminal '{terminalId}' not found.");

            var process = terminal.Process;
            if (!process.HasExited)
            {
                var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                void OnExited(object s, EventArgs e) => tcs.TrySetResult(true);

                process.EnableRaisingEvents = true;
                process.Exited += OnExited;
                try
                {
                    if (process.HasExited)
                        tcs.TrySetResult(true);

                    using var reg = ct.Register(() => tcs.TrySetCanceled());
                    await tcs.Task.ConfigureAwait(false);
                }
                finally
                {
                    process.Exited -= OnExited;
                }
            }

            return process.HasExited ? process.ExitCode : (int?)null;
        }

        public void Kill(string terminalId)
        {
            if (!_terminals.TryGetValue(terminalId, out var terminal))
                return;

            try
            {
                if (!terminal.Process.HasExited)
                    terminal.Process.Kill();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning($"[DotCraft] Failed to kill terminal: {ex.Message}");
            }
        }

        public void Release(string terminalId)
        {
            if (_terminals.TryRemove(terminalId, out var terminal))
            {
                try
                {
                    if (!terminal.Process.HasExited)
                        terminal.Process.Kill();
                    terminal.Process.Dispose();
                }
                catch
                {
                }
            }
        }

        private static async Task CollectOutputAsync(TerminalInstance terminal, StreamReader stdout, StreamReader stderr)
        {
            var process = terminal.Process;

            try
            {
                var stdoutTask = Task.Run(() => DrainStreamAsync(terminal, stdout, process));
                var stderrTask = Task.Run(() => DrainStreamAsync(terminal, stderr, process));
                await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning($"[DotCraft] Terminal output collection error: {ex.Message}");
            }
        }

        private static async Task DrainStreamAsync(TerminalInstance terminal, StreamReader reader, Process process)
        {
            while (!process.HasExited || !reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync().ConfigureAwait(false);
                if (line == null) break;
                AppendLine(terminal, line);
            }

            while (true)
            {
                var line = await reader.ReadLineAsync().ConfigureAwait(false);
                if (line == null) break;
                AppendLine(terminal, line);
            }
        }

        private static void AppendLine(TerminalInstance terminal, string line)
        {
            lock (terminal.Output)
            {
                if (terminal.OutputByteLimit is { } limit)
                {
                    var text = line + Environment.NewLine;
                    var bytes = (ulong)Encoding.UTF8.GetByteCount(text);
                    if (terminal.OutputBytes + bytes > limit)
                    {
                        terminal.Truncated = true;
                        return;
                    }

                    terminal.OutputBytes += bytes;
                    terminal.Output.Append(text);
                }
                else
                {
                    terminal.Output.AppendLine(line);
                }
            }
        }

        public void Dispose()
        {
            foreach (var terminal in _terminals.Values)
            {
                try
                {
                    if (!terminal.Process.HasExited)
                        terminal.Process.Kill();
                    terminal.Process.Dispose();
                }
                catch
                {
                }
            }
            _terminals.Clear();
        }

        private sealed class TerminalInstance
        {
            public Process Process { get; set; }
            public StringBuilder Output { get; set; }
            public ulong? OutputByteLimit { get; set; }
            public ulong OutputBytes { get; set; }
            public bool Truncated { get; set; }
            public DateTime StartTime { get; set; }
        }
    }
}
