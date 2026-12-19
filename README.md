# Tower Defense PO3T

## Démarrer

SDK .NET 10 et Avalonia nécessaires. Dans ce dossier :

```powershell
dotnet restore
dotnet run
```

## Jouer

- Choisir un type de tour, cliquer sur une case verte pour construire.
- Cliquer sur une tour pour la sélectionner, puis améliorer, revendre ou changer le ciblage.
- Cliquer sur « Lancer une vague » pour démarrer une vague.
- À la victoire ou à la défaite, cliquer sur **Recommencer**. Cela recrée `Game` et le ViewModel, remet l'or, la vie, les tours, les ennemis, les vagues et le score à zéro. Les meilleurs scores sont conservés.
- Les ennemis volants suivent le chemin, mais ne sont pas ralentis.
- Le boss est la fonctionnalité bonus.

## Couleurs

Cases : vert = constructible ; gris = chemin ; bleu = départ ; rouge = base.
Ennemis : blanc = rapide ; rouge foncé = tank ; cyan = volant ; violet = boss.
Tours : jaune = simple ; orange = zone ; bleu clair = ralentissement.

## Fichiers

- `Data/map.txt` : `.` terrain constructible, `#` chemin, `S` départ, `B` base. Pas de nouveau type de case.
- `Data/waves.txt` : `numéro;type;quantité`.
- Scores : `Data/scores.txt`, copié vers le dossier de sortie (`bin/Debug/net10.0/Data/scores.txt`). C’est cette copie que le jeu modifie à l’exécution. Pour remettre les records dans le dépôt, recopier ce fichier vers `Data/scores.txt` à la racine du projet.

## Architecture

- `Models/Game.cs` : règles, économie, victoire/défaite.
- `Models/GameMap.cs` : carte et chemin unique sans embranchement.
- `Models/Enemies` : classe abstraite et types d'ennemis.
- `Models/Towers` : classe abstraite et types de tours.
- `Models/Targeting` : interface et pattern Strategy.
- `Models/Factories.cs` et `*Creators.cs` : pattern Factory par interfaces.
- `Models/WaveManager.cs` : vagues configurables.
- `Models/ScoreManager.cs` : scores persistants.
- `ViewModels/MainWindowViewModel.cs` : textes observables.
- `MainWindow.axaml` : interface simple.
- `MainWindow.axaml.cs` : clics, dessins et timer.

Le rapport de remise est `RAPPORT.md`.
