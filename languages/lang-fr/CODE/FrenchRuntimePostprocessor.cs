#if COQFR_PREBUILT
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using XRL;
using XRL.Language;

namespace LanguagesOfQudFrench
{
    /// <summary>
    /// Translates code-built messages that never pass through the official XML tables.
    /// The ordered rules live in COQFR/Patterns.json so they can be improved without
    /// recompiling this source file.
    /// </summary>
    [HasModSensitiveStaticCache]
    public static class FrenchRuntimeBootstrap
    {
        private static int initialized;

        [ModSensitiveCacheInit]
        public static void Init()
        {
            if (System.Threading.Interlocked.CompareExchange(ref initialized, 1, 0) == 1)
                return;

            try
            {
                FrenchRouteTranslator.Load(ResolvePackagePath());
                Harmony harmony = new Harmony("coqfr.runtime");
                Type[] patches = new Type[]
                {
                    typeof(FrenchMessageLogPatch),
                    typeof(FrenchPopupPatch),
                    typeof(FrenchGameSummaryPatch),
                    typeof(FrenchMenuOptionPatch),
                    typeof(FrenchBodyPartPatch),
                    typeof(FrenchPossessivePatch)
                };
                int applied = 0;
                int failed = 0;
                foreach (Type patch in patches)
                {
                    try
                    {
                        harmony.CreateClassProcessor(patch).Patch();
                        applied++;
                    }
                    catch (Exception error)
                    {
                        failed++;
                        UnityEngine.Debug.LogError("[QudFR] patch-fail " + patch.FullName + ": " + error.Message);
                    }
                }
                UnityEngine.Debug.Log(
                    "[QudFR] runtime postprocessor loaded (patterns=" +
                    FrenchRouteTranslator.PatternCount + ", applied=" + applied +
                    ", failed=" + failed + ")."
                );
            }
            catch (Exception error)
            {
                System.Threading.Interlocked.Exchange(ref initialized, 0);
                UnityEngine.Debug.LogError("[QudFR] runtime initialization failed: " + error);
            }
        }

        private static string ResolvePackagePath()
        {
            foreach (ModInfo mod in ModManager.Mods)
            {
                string package = Path.Combine(mod.Path, "languages", "lang-fr", "COQFR");
                if (File.Exists(Path.Combine(package, "Patterns.json")))
                    return package;
            }
            throw new FileNotFoundException("[QudFR] COQFR/Patterns.json not found.");
        }
    }

    internal sealed class FrenchPattern
    {
        internal string Id;
        internal HashSet<string> Routes;
        internal Regex Expression;
        internal string Replacement;
    }

    internal static class FrenchRouteTranslator
    {
        private static readonly List<FrenchPattern> Patterns = new List<FrenchPattern>();
        private static readonly Regex CaptureToken = new Regex(
            @"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)(?::[^{}]+)?\}",
            RegexOptions.Compiled | RegexOptions.CultureInvariant
        );
        private static readonly Regex OuterColor = new Regex(
            @"^(?<open>\{\{[^{}|]+\|)(?<inner>[\s\S]*)(?<close>\}\})$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant
        );
        private static bool debug;

        internal static int PatternCount { get { return Patterns.Count; } }

        internal static void Load(string packagePath)
        {
            Patterns.Clear();
            string path = Path.Combine(packagePath, "Patterns.json");
            JObject root = JObject.Parse(File.ReadAllText(path));
            JArray entries = root["patterns"] as JArray;
            if (entries == null)
                throw new InvalidDataException("Patterns.json has no patterns array.");

            foreach (JObject item in entries)
            {
                string expression = (string)item["pattern"];
                string replacement = (string)item["replacement"];
                if (String.IsNullOrEmpty(expression) || replacement == null)
                    continue;
                HashSet<string> routes = new HashSet<string>(StringComparer.Ordinal);
                JArray routeValues = item["routes"] as JArray;
                if (routeValues != null)
                    foreach (JToken route in routeValues)
                        routes.Add((string)route);
                Patterns.Add(new FrenchPattern
                {
                    Id = (string)item["id"] ?? "unnamed",
                    Routes = routes,
                    Expression = new Regex(
                        expression,
                        RegexOptions.Compiled | RegexOptions.CultureInvariant
                    ),
                    Replacement = replacement
                });
            }
            debug = File.Exists(Path.Combine(packagePath, "COQFR.debug"));
        }

        internal static string Translate(string route, string text)
        {
            if (String.IsNullOrEmpty(text))
                return text;

            Match wrapper = OuterColor.Match(text);
            if (wrapper.Success)
            {
                string inner = TranslateCore(route, wrapper.Groups["inner"].Value);
                if (inner != wrapper.Groups["inner"].Value)
                    return wrapper.Groups["open"].Value + inner + wrapper.Groups["close"].Value;
            }

            string translated = TranslateCore(route, text);
            if (debug && translated == text)
                UnityEngine.Debug.Log("[QudFR] unmatched [" + route + "]: " + text);
            return translated;
        }

        private static string TranslateCore(string route, string text)
        {
            foreach (FrenchPattern entry in Patterns)
            {
                if (entry.Routes.Count > 0 && !entry.Routes.Contains(route))
                    continue;
                Match match = entry.Expression.Match(text);
                if (!match.Success)
                    continue;
                return CaptureToken.Replace(
                    entry.Replacement,
                    delegate(Match token)
                    {
                        Group capture = match.Groups[token.Groups["name"].Value];
                        return capture.Success ? capture.Value : "";
                    }
                );
            }
            return text;
        }
    }

    internal static class FrenchLanguageGuard
    {
        internal static bool Active()
        {
            try
            {
                return String.Equals(LanguageLoader.ActiveLanguage, "fr", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    [HarmonyPatch]
    public static class FrenchMessageLogPatch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.Messages.MessageQueue");
            if (type == null)
                yield break;
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance))
            {
                ParameterInfo[] parameters = method.GetParameters();
                if (method.Name == "AddPlayerMessage" && parameters.Length > 0 && parameters[0].ParameterType == typeof(string))
                    yield return method;
            }
        }

        public static void Prefix(object[] __args)
        {
            if (!FrenchLanguageGuard.Active() || __args == null || __args.Length == 0)
                return;
            string text = __args[0] as string;
            if (text != null)
                __args[0] = FrenchRouteTranslator.Translate("MessageLog", text);
        }
    }

    [HarmonyPatch]
    public static class FrenchPopupPatch
    {
        private static readonly HashSet<string> Names = new HashSet<string>(StringComparer.Ordinal)
        {
            "Show", "ShowBlock", "ShowBlockPrompt", "ShowBlockSpace", "ShowBlockWithCopy",
            "ShowSpace", "ShowOptionList", "ShowOptionListAsync", "ShowYesNo", "ShowYesNoAsync",
            "ShowYesNoCancel", "ShowYesNoCancelAsync"
        };

        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null)
                yield break;
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance))
                if (Names.Contains(method.Name))
                    yield return method;
        }

        public static void Prefix(object[] __args)
        {
            if (!FrenchLanguageGuard.Active() || __args == null)
                return;
            for (int index = 0; index < __args.Length && index < 4; index++)
            {
                string text = __args[index] as string;
                if (text != null)
                    __args[index] = FrenchRouteTranslator.Translate("Popup", text);
            }
        }
    }

    [HarmonyPatch]
    public static class FrenchGameSummaryPatch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.UI.GameSummaryUI");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "Show");
            if (method != null)
                yield return method;
        }

        public static void Prefix(object[] __args)
        {
            if (!FrenchLanguageGuard.Active() || __args == null)
                return;
            for (int index = 1; index < __args.Length && index < 3; index++)
            {
                string text = __args[index] as string;
                if (text != null)
                    __args[index] = FrenchRouteTranslator.Translate("GameSummary", text);
            }
        }
    }

    [HarmonyPatch]
    public static class FrenchMenuOptionPatch
    {
        private static FieldInfo textField;

        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.UI.Popup");
            MethodInfo method = type == null ? null : AccessTools.Method(type, "GetPopupOption");
            if (method != null)
                yield return method;
        }

        public static void Postfix(object __result)
        {
            if (!FrenchLanguageGuard.Active() || __result == null)
                return;
            if (textField == null || textField.DeclaringType != __result.GetType())
                textField = __result.GetType().GetField("text");
            if (textField == null)
                return;
            string text = textField.GetValue(__result) as string;
            if (!String.IsNullOrEmpty(text))
                textField.SetValue(__result, FrenchRouteTranslator.Translate("MenuOption", text));
        }
    }

    [HarmonyPatch]
    public static class FrenchBodyPartPatch
    {
        private static readonly HashSet<string> Names = new HashSet<string>(StringComparer.Ordinal)
        {
            "GetCardinalName", "GetOrdinalName",
            "GetCardinalDescription", "GetOrdinalDescription"
        };

        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.World.Anatomy.BodyPart");
            if (type == null)
                yield break;
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                if (Names.Contains(method.Name) && method.ReturnType == typeof(string))
                    yield return method;
        }

        public static void Postfix(ref string __result)
        {
            if (FrenchLanguageGuard.Active() && !String.IsNullOrEmpty(__result))
                __result = FrenchRouteTranslator.Translate("BodyPart", __result);
        }
    }

    [HarmonyPatch]
    public static class FrenchPossessivePatch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            Type type = AccessTools.TypeByName("XRL.World.GameObject");
            if (type == null)
                yield break;
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                if (method.Name == "Poss" && method.ReturnType == typeof(string))
                    yield return method;
        }

        public static void Postfix(ref string __result)
        {
            if (FrenchLanguageGuard.Active() && !String.IsNullOrEmpty(__result))
                __result = FrenchRouteTranslator.Translate("Possessive", __result);
        }
    }
}
#endif
