# Changelog

## 0.8.0

- Grosse passe de relecture sur les dialogues, le tutoriel, les quêtes et les textes du monde : phrasé beaucoup plus naturel, moins de tournures calquées sur l'anglais.
- Correction d'un bug de genre grammatical (le gardien Yrame → la gardienne Yrame).
- **Correctif important** : un attribut technique du moteur de grammaire du jeu (`massNoun`/`Proper`) avait été traduit par erreur ("vrai" au lieu de "true"), ce qui pouvait perturber l'accord des noms communs/propres pour de nombreux objets. Corrigé sur l'ensemble des fichiers.

## 0.7.0

- Ajout de l'image de présentation du mod.
- Modes de jeu renommés en français (« Jeu de rôle », « Run quotidienne »).
- Correction de plusieurs répliques et noms de créatures corrompus par les passes de traduction automatique précédentes (texte halluciné remplaçant des noms propres ou des répliques courtes).
- Nouvelles règles pour traduire des messages construits par le jeu et absents des fichiers de langue (rituel de l'eau, recette de cuisine).

## 0.6.0 et antérieures

- Traduction complète des 40 tables XML officielles (~25 500 valeurs) et des 5 770 fragments de chroniques procédurales.
- Système de génération procédurale des noms propres corrigé (fragments phonétiques qui étaient traduits en phrases absurdes).
- Glossaire terminologique pour les termes propres à Qud.
- Module de traduction des messages construits par le code du jeu (combat, réputation...).
