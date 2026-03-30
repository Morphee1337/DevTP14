# Dev TP14 - Héritage et classe Object en C#

Ce projet contient un exemple simple de classes `Personne` et `Etudiant` en C#.

## Contenu
- `Personne.cs` : classe de base qui hérite de `Object` automatiquement.
- `Etudiant.cs` : classe dérivée qui hérite de `Personne`.
- `Program.cs` : démonstration de `ToString()`, `Equals()`, `GetHashCode()` et `GetType()`.

## Utilisation
1. Ouvrir un terminal dans le dossier du projet.
2. Exécuter :

```bash
dotnet run
```

## Concepts illustrés
- `Object` comme classe de base de toutes les classes C#.
- Redéfinition de `ToString()` pour afficher une représentation texte.
- Redéfinition de `Equals()` et `GetHashCode()` pour comparer le contenu.
- Utilisation de `GetType()` pour afficher le type réel d’un objet.
