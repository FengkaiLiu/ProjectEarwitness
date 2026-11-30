// EARWITNESS《耳证》— run Meta's Project Setup Tool "Fix All" (public API OVRProjectSetup.FixAllAsync)
// and report what is still outstanding. Batch (no -quit; the method exits the editor itself):
//   Unity -batchmode -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.MetaSetupCheck.FixAllBatch
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Earwitness.EditorTools
{
    public static class MetaSetupCheck
    {
        static Task _task;
        static double _deadline;

        [MenuItem("Earwitness/M0/Report Meta Project Setup Issues")]
        public static void ReportMenu() => Debug.Log(Report(BuildTargetGroup.Android));

        public static void FixAllBatch()
        {
            Debug.Log("[Earwitness] Before Fix All:\n" + Report(BuildTargetGroup.Android));
            _task = OVRProjectSetup.FixAllAsync(BuildTargetGroup.Android);
            _deadline = EditorApplication.timeSinceStartup + 300;
            EditorApplication.update += Poll;
        }

        static void Poll()
        {
            bool timedOut = EditorApplication.timeSinceStartup > _deadline;
            if (!_task.IsCompleted && !timedOut) return;
            EditorApplication.update -= Poll;
            if (_task.IsFaulted) Debug.LogException(_task.Exception);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Earwitness] Fix All finished (faulted={_task.IsFaulted}, timedOut={timedOut}). After:\n" + Report(BuildTargetGroup.Android));
            EditorApplication.Exit(_task.IsFaulted || timedOut ? 1 : 0);
        }

        // Diagnostic only: OVRProjectSetup.GetTasks is internal, so read it via reflection.
        public static string Report(BuildTargetGroup group)
        {
            try
            {
                var getTasks = typeof(OVRProjectSetup).GetMethod("GetTasks", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public, null, new[] { typeof(BuildTargetGroup) }, null);
                if (getTasks == null) return "  (GetTasks not found)";
                var tasks = ((IEnumerable)getTasks.Invoke(null, new object[] { group })).Cast<object>().ToList();
                var open = new List<(string level, string text)>();
                foreach (var t in tasks)
                {
                    if (!(bool)Lambda(t, "Valid", group)) continue;
                    if ((bool)Call(t, "IsIgnored", group)) continue;
                    var isDone = (Func<BuildTargetGroup, bool>)Prop(t, "IsDone");
                    if (isDone(group)) continue;
                    open.Add((Lambda(t, "Level", group).ToString(), $"{Prop(t, "Group")}: {Lambda(t, "Message", group)}"));
                }
                var lines = new List<string> { $"  {open.Count} outstanding of {tasks.Count} tasks" };
                lines.AddRange(open.OrderBy(o => o.level).Select(o => $"  [{o.level}] {o.text}"));
                return string.Join("\n", lines);
            }
            catch (Exception e) { return "  report failed: " + (e.InnerException ?? e).Message; }
        }

        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        static object Prop(object o, string name) => o.GetType().GetProperty(name, Any).GetValue(o);
        static object Call(object o, string name, BuildTargetGroup g) => o.GetType().GetMethod(name, Any, null, new[] { typeof(BuildTargetGroup) }, null).Invoke(o, new object[] { g });
        // OptionalLambdaType<BuildTargetGroup, T>.GetValue(BuildTargetGroup)
        static object Lambda(object o, string name, BuildTargetGroup g)
        {
            var l = Prop(o, name);
            return l.GetType().GetMethod("GetValue", Any, null, new[] { typeof(BuildTargetGroup) }, null).Invoke(l, new object[] { g });
        }
    }
}
