# Caves of Qud – traduction française

Mod communautaire français pour la branche expérimentale `lang-experimental` de
Caves of Qud.

Le projet couvre les 40 tables XML de langue livrées avec le jeu, soit 25 562
champs visibles, ainsi que les 5 770 fragments de chronique procédurale de
`HistorySpice.jsonc`. Il ajoute également les genres grammaticaux, les articles
dynamiques et un post-traitement des messages assemblés par le code du jeu.

La traduction combine une première passe automatique locale, une relecture locale
contextuelle, un glossaire terminologique et des corrections françaises écrites à
la main pour les règles les plus sensibles : manuel, caractéristiques, compétences,
mutations, pouvoirs et quêtes principales. La couverture structurelle est complète,
mais le volume du jeu est immense : des tournures imparfaites peuvent encore subsister,
notamment dans les livres, dialogues et descriptions procédurales.

Le rapport généré se trouve dans `TRANSLATION_STATUS.md` et l’audit linguistique dans
`TRANSLATION_AUDIT.md`. La table de correspondance et son contrôle d’uniformité sont
générés dans `TERMINOLOGY_AUDIT.md` à partir de `translations/glossary.json`.

### Correctif important (0.5.0)

Une passe précédente avait traduit mot à mot les fragments phonétiques de
`Naming.fr.xml` (`prefix`/`infix`/`postfix`), utilisés pour fabriquer les noms
propres procéduraux des créatures et des lieux : par exemple le fragment `wom`
était devenu la phrase « le nom de l'entreprise ». Ces fragments sont désormais
laissés intacts (comme le fait le mod allemand pour tout ce fichier), tandis que
les épithètes réelles (`value`) et les gabarits de lieux (`template`) ont été
retraduits proprement, sans article superflu et sans jeton de variable dupliqué
ou manquant. Les 16 résidus signalés par l’audit linguistique ont également été
corrigés, ainsi que les 148 règles dynamiques de `COQFR/Patterns.json`
(certaines manquaient et quelques-unes contenaient encore des mots allemands
non traduits, ex. « Euch », « Ihr », hérités du modèle de référence).

## Installer et tester

La branche Steam correcte doit être sélectionnée pour que le chargeur de langues soit
disponible. Depuis PowerShell, à la racine du projet :

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\Validate-Mod.ps1
powershell -ExecutionPolicy Bypass -File .\tools\Install-Mod.ps1
```

Le second script installe une copie dans :

```text
%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\CoQ-fr
```

Dans le jeu :

1. active les mods et autorise les mods de script dans les options de modding ;
2. active **Caves of Qud – Traduction française** dans le menu des mods ;
3. choisis **Français** dans **Languages**, en bas du menu principal ;
4. redémarre le jeu lorsque le changement de langue le demande.

Avant d’utiliser une sauvegarde importante sur la branche expérimentale, crée une
copie de sécurité. Une sauvegarde commencée dans une autre langue peut rester
partiellement traduite.

Les journaux utiles en cas d’erreur sont :

```text
%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Player.log
%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\build_log.txt
```

## Sources anglaises officielles

Les modèles installés avec le jeu sont ici :

```text
<bibliothèque Steam>\steamapps\common\Caves of Qud\CoQ_Data\StreamingAssets\Base\ExampleLanguage
```

Chaque fichier `.example.xml` possède une table française correspondante :

```text
Options.example.xml  -> languages/lang-fr/Options.fr.xml
Strings.example.xml  -> languages/lang-fr/Strings.fr.xml
Items.example.xml    -> languages/lang-fr/Items.fr.xml
```

Le mod allemand a uniquement servi de référence technique pour identifier les
messages produits à l’exécution. Le texte anglais officiel reste la source de la
traduction française.

## Participer

Les fichiers `languages/lang-fr/*.fr.xml` font foi : on les corrige directement.

- **Signaler** une erreur de traduction ou un bug : onglet *Issues* → *New issue*.
- **Corriger** soi-même, directement sur GitHub et sans installer git : voir
  [CONTRIBUTING.md](CONTRIBUTING.md).

Chaque proposition est vérifiée automatiquement (`tools/Validate-Mod.ps1`), puis
relue avant d’être intégrée. Les corrections sont publiées sur le Steam Workshop
lors de la mise à jour suivante du mod.

Règles essentielles :

- ne pas modifier les clés techniques comme `ID`, `Name`, `Context` ou `Load="Merge"` ;
- traduire uniquement les contenus et attributs visibles ;
- conserver exactement les jetons tels que `=currentLanguage=`,
  `=commandKey:CmdUse=`, `{{W|...}}`, `[[...]]` et les entités XML ;
- conserver `Lang="fr"` et `Encoding="utf-8"` à la racine des tables ;
- ne pas traduire les syllabes `prefix`, `infix` et `postfix` de `Naming`, qui servent
  à fabriquer les noms propres procéduraux ;
- respecter la terminologie de `translations/glossary.json`.

## Structure du projet

```text
manifest.json
languages/
  languages.xml
  lang-fr/
    CODE/FrenchRuntimePostprocessor.cs
    COQFR/Bootstrap.cs
    COQFR/COQFR.dll
    COQFR/Patterns.json
    HistorySpice.jsonc
    Strings.fr.xml
    Strings.Conversations.fr.xml
    …
tools/
  Build-Runtime.ps1
  Install-Mod.ps1
  Validate-Mod.ps1
translations/
  glossary.json
  curated-overrides.json
  termes-a-valider.md
```
