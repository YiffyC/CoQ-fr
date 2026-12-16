using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using XRL;
using XRL.Language;
using XRL.World;
using XRL.World.Text;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace LanguagesOfQudFrench
{
    [HasModSensitiveStaticCache]
    public static class FrenchReplacerBootstrap
    {
        [ModSensitiveCacheInit]
        public static void Init()
        {
            UnityEngine.Debug.Log("[QudFR] French variable replacers loaded (Lang=fr, Override=true).");
        }
    }

    // Handles the articles in runtime-composed object references such as
    // "=the.name=" and "=a.name=". The object names themselves come from the
    // translated XML tables. French gender cannot be inferred perfectly, so the
    // curated table wins over conservative suffix heuristics.
    [HasVariableReplacer(Lang = "fr")]
    public static class VariableReplacers
    {
        private enum Gender { Masculine, Feminine }

        private static readonly Dictionary<string, Gender> Overrides =
            new Dictionary<string, Gender>(StringComparer.OrdinalIgnoreCase)
        {
            // Creatures and living things.
            {"abeille", Gender.Feminine}, {"amibe", Gender.Feminine},
            {"araignée", Gender.Feminine}, {"bête", Gender.Feminine},
            {"chauve-souris", Gender.Feminine}, {"créature", Gender.Feminine},
            {"fourmi", Gender.Feminine}, {"limace", Gender.Feminine},
            {"mouche", Gender.Feminine}, {"plante", Gender.Feminine},
            {"sangsue", Gender.Feminine}, {"tortue", Gender.Feminine},
            {"vigne", Gender.Feminine},
            {"androïde", Gender.Masculine}, {"babouin", Gender.Masculine},
            {"cafard", Gender.Masculine}, {"chat", Gender.Masculine},
            {"chien", Gender.Masculine}, {"champignon", Gender.Masculine},
            {"oiseau", Gender.Masculine}, {"ours", Gender.Masculine},
            {"poisson", Gender.Masculine}, {"rat", Gender.Masculine},
            {"robot", Gender.Masculine}, {"scarabée", Gender.Masculine},
            {"serpent", Gender.Masculine}, {"ver", Gender.Masculine},

            // Equipment and objects.
            {"arme", Gender.Feminine}, {"armure", Gender.Feminine},
            {"balle", Gender.Feminine}, {"batterie", Gender.Feminine},
            {"botte", Gender.Feminine}, {"cape", Gender.Feminine},
            {"cellule", Gender.Feminine}, {"ceinture", Gender.Feminine},
            {"chaussure", Gender.Feminine}, {"dague", Gender.Feminine},
            {"épée", Gender.Feminine}, {"flèche", Gender.Feminine},
            {"hache", Gender.Feminine}, {"lame", Gender.Feminine},
            {"lance", Gender.Feminine}, {"massue", Gender.Feminine},
            {"robe", Gender.Feminine}, {"torche", Gender.Feminine},
            {"arc", Gender.Masculine}, {"anneau", Gender.Masculine},
            {"artefact", Gender.Masculine}, {"bouclier", Gender.Masculine},
            {"bracelet", Gender.Masculine}, {"canon", Gender.Masculine},
            {"casque", Gender.Masculine}, {"collier", Gender.Masculine},
            {"couteau", Gender.Masculine}, {"fusil", Gender.Masculine},
            {"gant", Gender.Masculine}, {"gourdin", Gender.Masculine},
            {"livre", Gender.Masculine}, {"manteau", Gender.Masculine},
            {"marteau", Gender.Masculine}, {"objet", Gender.Masculine},
            {"pantalon", Gender.Masculine}, {"pistolet", Gender.Masculine},
            {"poignard", Gender.Masculine},

            // Anatomy and scenery.
            {"aile", Gender.Feminine}, {"carapace", Gender.Feminine},
            {"corne", Gender.Feminine}, {"dent", Gender.Feminine},
            {"fenêtre", Gender.Feminine}, {"feuille", Gender.Feminine},
            {"fourrure", Gender.Feminine}, {"main", Gender.Feminine},
            {"peau", Gender.Feminine}, {"porte", Gender.Feminine},
            {"queue", Gender.Feminine}, {"racine", Gender.Feminine},
            {"statue", Gender.Feminine}, {"table", Gender.Feminine},
            {"tête", Gender.Feminine}, {"langue", Gender.Feminine},
            {"bras", Gender.Masculine}, {"cadavre", Gender.Masculine},
            {"corps", Gender.Masculine}, {"crâne", Gender.Masculine},
            {"mur", Gender.Masculine}, {"œil", Gender.Masculine},
            {"pied", Gender.Masculine}, {"plafond", Gender.Masculine},
            {"rocher", Gender.Masculine}, {"sol", Gender.Masculine},
        };

        private static string VisibleText(string value)
        {
            if (String.IsNullOrEmpty(value)) return value;
            string result = value;
            while (true)
            {
                string next = Regex.Replace(result, @"\{\{[^{}|]+\|([^{}]*)\}\}", "$1");
                if (next == result) break;
                result = next;
            }
            result = Regex.Replace(result, @"&.", "");
            result = Regex.Replace(result, @"\^.", "");
            return result.Trim();
        }

        // French translations normally put the head noun first: "dague en bronze",
        // "ours des cavernes". This is more reliable here than the German last-word rule.
        private static string HeadNoun(string name)
        {
            Match match = Regex.Match(VisibleText(name), @"[A-Za-zÀ-ÖØ-öø-ÿŒœ'-]+");
            if (!match.Success) return "";
            return match.Value.Trim('\'', '-').ToLowerInvariant();
        }

        private static Gender GuessGender(string name)
        {
            string head = HeadNoun(name);
            Gender gender;
            if (Overrides.TryGetValue(head, out gender)) return gender;
            if (head.EndsWith("tion") || head.EndsWith("sion") ||
                head.EndsWith("té") || head.EndsWith("ette") ||
                head.EndsWith("ance") || head.EndsWith("ence") ||
                head.EndsWith("ie") || head.EndsWith("ure") ||
                head.EndsWith("ade") || head.EndsWith("ée") ||
                head.EndsWith("ine") || head.EndsWith("euse"))
                return Gender.Feminine;
            return Gender.Masculine;
        }

        private static bool StartsWithVowelSound(string name)
        {
            string visible = VisibleText(name);
            Match match = Regex.Match(visible, @"[A-Za-zÀ-ÖØ-öø-ÿŒœ]");
            if (!match.Success) return false;
            char c = Char.ToLowerInvariant(match.Value[0]);
            return "aàâäeéèêëiîïoôöuùûühœ".IndexOf(c) >= 0;
        }

        private static bool IsProper(GameObject obj)
        {
            return obj != null && obj.HasProperName;
        }

        private static bool IsPlural(GameObject obj)
        {
            return obj != null && obj.IsPlural;
        }

        private static string FrenchName(GameObject obj)
        {
            return obj.GetDisplayName(Short: true, BaseOnly: true);
        }

        private static string Cap(string value, bool capitalize)
        {
            if (!capitalize || String.IsNullOrEmpty(value)) return value;
            return Char.ToUpperInvariant(value[0]) + value.Substring(1);
        }

        private static string DefiniteFor(GameObject obj)
        {
            string name = FrenchName(obj);
            if (IsPlural(obj)) return "les ";
            if (StartsWithVowelSound(name)) return "l’";
            return GuessGender(name) == Gender.Feminine ? "la " : "le ";
        }

        private static string IndefiniteFor(GameObject obj)
        {
            if (IsPlural(obj)) return "des ";
            return GuessGender(FrenchName(obj)) == Gender.Feminine ? "une " : "un ";
        }

        [VariableReplacer(new string[] { "the" }, Default = "le ", Capitalization = true, Override = true)]
        public static string DefiniteArticle(VariableContext Context, GameObject Object)
        {
            if (Object.IsPlayer() && Grammar.AllowSecondPerson) return "";
            if (IsProper(Object)) return "";
            return Cap(DefiniteFor(Object), Context.Capitalize);
        }

        [VariableReplacer(new string[] { "the.name", "t", "formattedName" }, Capitalization = true, Override = true)]
        public static string DefiniteName(VariableContext Context, GameObject Object)
        {
            if (Object.IsPlayer() && Grammar.AllowSecondPerson)
                return Cap("vous", Context.Capitalize);
            string name = FrenchName(Object);
            if (IsProper(Object)) return name;
            return Cap(DefiniteFor(Object), Context.Capitalize) + name;
        }

        [VariableReplacer(new string[] { "a" }, Default = "un ", Capitalization = true, Override = true)]
        public static string IndefiniteArticle(VariableContext Context, GameObject Object)
        {
            if (IsProper(Object)) return "";
            return Cap(IndefiniteFor(Object), Context.Capitalize);
        }

        [VariableReplacer(new string[] { "a.name", "an" }, Default = "une chose", Capitalization = true, Override = true)]
        public static string IndefiniteName(VariableContext Context, GameObject Object)
        {
            if (Object.IsPlayer() && Grammar.AllowSecondPerson)
                return Cap("vous", Context.Capitalize);
            string name = FrenchName(Object);
            if (IsProper(Object)) return name;
            return Cap(IndefiniteFor(Object), Context.Capitalize) + name;
        }
    }
}
