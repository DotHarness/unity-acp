using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace DotCraft.Editor.Window
{
    /// <summary>Moves background protocol work onto Unity's main thread.</summary>
    [InitializeOnLoad]
    internal static class MainThreadDispatcher
    {
        private static readonly ConcurrentQueue<Action> Queue = new();

        private const int MaxFrameTimeMs = 16;

        static MainThreadDispatcher()
        {
            EditorApplication.update += ProcessQueue;
        }

        private static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == 1;

        public static void RunOrEnqueue(Action action)
        {
            if (action == null) return;

            if (IsMainThread)
                action.Invoke();
            else
                Queue.Enqueue(action);
        }

        private static void ProcessQueue()
        {
            var stopwatch = Stopwatch.StartNew();
            int processed = 0;
            const int maxActionsPerFrame = 100;

            while (processed < maxActionsPerFrame && Queue.TryDequeue(out var action))
            {
                try
                {
                    action.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
                processed++;

                if (stopwatch.ElapsedMilliseconds >= MaxFrameTimeMs)
                {
                    break;
                }
            }
        }
    }
}
