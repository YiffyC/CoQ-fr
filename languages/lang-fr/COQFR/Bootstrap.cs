using System;
using System.IO;
using System.Reflection;
using XRL;

namespace LanguagesOfQudFrench
{
    /// <summary>
    /// Loads the precompiled runtime translator. The main implementation is built
    /// against the game's assemblies so Harmony patches are not dependent on the
    /// language-source compiler.
    /// </summary>
    [HasModSensitiveStaticCache]
    public static class COQFRLoader
    {
        private static readonly object LoadLock = new object();
        private static Assembly loaded;

        [ModSensitiveCacheInit]
        public static void Bootstrap()
        {
            try
            {
                Assembly assembly = GetOrLoadAssembly();
                Type bootstrap = assembly.GetType("LanguagesOfQudFrench.FrenchRuntimeBootstrap");
                if (bootstrap == null)
                    throw new InvalidOperationException("[QudFR] runtime bootstrap type not found.");

                MethodInfo init = bootstrap.GetMethod("Init", BindingFlags.Public | BindingFlags.Static);
                if (init == null)
                    throw new InvalidOperationException("[QudFR] runtime Init method not found.");

                init.Invoke(null, null);
                UnityEngine.Debug.Log("[QudFR] COQFR bootstrap complete.");
            }
            catch (Exception error)
            {
                UnityEngine.Debug.LogError("[QudFR] COQFR bootstrap failed: " + error);
            }
        }

        private static Assembly GetOrLoadAssembly()
        {
            lock (LoadLock)
            {
                if (loaded != null)
                    return loaded;
                string path = Path.Combine(ResolvePackagePath(), "COQFR.dll");
                if (!File.Exists(path))
                    throw new FileNotFoundException("[QudFR] COQFR.dll not found.", path);
                loaded = Assembly.LoadFrom(path);
                return loaded;
            }
        }

        private static string ResolvePackagePath()
        {
            foreach (var mod in ModManager.Mods)
            {
                string package = Path.Combine(mod.Path, "languages", "lang-fr", "COQFR");
                if (File.Exists(Path.Combine(package, "COQFR.dll")))
                    return package;
            }
            throw new InvalidOperationException("[QudFR] COQFR package folder not found.");
        }
    }
}
