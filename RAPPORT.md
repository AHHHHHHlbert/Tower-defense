# Rapport : Tower Defense en C# avec Avalonia UI

**Cours :** PO3T  
**Étudiant :** Albert Merchez 26474

## 1. Introduction

Ce projet consiste à développer un jeu de type Tower Defense en C# avec Avalonia UI. Le joueur doit empêcher des vagues d’ennemis d’atteindre une base située à la fin d’un chemin. Pour cela, il construit des tours, les améliore et peut les revendre. Les ennemis éliminés rapportent de l’or, ce qui permet de financer de nouvelles défenses.

L’objectif est d’appliquer les concepts de programmation orientée objet du cours PO3T : encapsulation, héritage, polymorphisme, interfaces, classes abstraites, principes SOLID et design patterns. L’interface est volontairement simple : la priorité est donnée au fonctionnement du jeu et à l’organisation du code.

## 2. Fonctionnement et fonctionnalité supplémentaire

La carte est lue depuis `Data/map.txt`. Les caractères `.` désignent les cases constructibles, `#` le chemin, `S` le point d’apparition et `B` la base. Seules les cases `.` permettent de construire. Les vagues sont configurées dans `Data/waves.txt` au format `vague;type;quantité`.

Trois tours sont disponibles : `BasicTower` (attaque simple), `SplashTower` (dégâts de zone) et `SlowTower` (dégâts et ralentissement). Trois stratégies de ciblage sont proposées : ennemi le plus proche, le plus faible ou le plus avancé. Le joueur peut modifier le ciblage d’une tour pendant la partie.

Les ennemis `FastEnemy`, `TankEnemy` et `FlyingEnemy` ont des vitesses ou résistances différentes. Le volant suit le même chemin que les autres, mais n’est pas ralenti. Chaque ennemi qui atteint la base lui inflige des dégâts. Le jeu se termine par une victoire après la dernière vague, ou une défaite lorsque la base est détruite.

### Fonctionnalité supplémentaire : boss

J’ai ajouté un ennemi `BossEnemy`. Il possède 400 points de vie, une vitesse de 0,5 case par seconde, rapporte 100 pièces d’or et inflige 5 dégâts à la base. Il apparaît dans les vagues configurées, notamment la troisième et la cinquième. Il reprend le comportement commun de la classe abstraite `Enemy` avec des caractéristiques plus exigeantes.

### Recommencer et meilleurs scores

Le bouton **Recommencer** crée une nouvelle instance de `Game` et une nouvelle instance de `MainWindowViewModel`. Il réinitialise l’or à 100, la vie de la base à 20, le score à 0, les vagues, les ennemis et les tours. Les meilleurs scores ne sont pas effacés.

`ScoreManager` trie les scores et conserve les cinq meilleurs dans un fichier texte. Le jeu utilise `Data/scores.txt` **dans le dossier d’exécution** (`bin/Debug/net10.0/Data/scores.txt` lors d’un `dotnet run` standard). Pour conserver les scores dans le dépôt, on peut recopier ce fichier dans `Data/scores.txt` à la racine du projet.

## 3. Architecture

Le code suit une séparation inspirée de **MVVM** :

- **Model** : `Game` coordonne la partie ; `GameMap` représente la carte ; `WaveManager` gère les vagues ; `ScoreManager` gère les records ; `Enemy`, `Tower` et leurs sous-classes représentent les unités.
- **ViewModel** : `MainWindowViewModel` expose les textes destinés à l’interface et notifie les changements avec `INotifyPropertyChanged`.
- **View** : `MainWindow.axaml` définit les contrôles ; `MainWindow.axaml.cs` dessine la carte, traite les clics et appelle régulièrement `Game.Update` avec un `DispatcherTimer`.

La logique du Model n’utilise pas Avalonia. L’application n’est toutefois pas un MVVM strict : certains événements de boutons sont traités directement dans `MainWindow.axaml.cs`, comme dans les exemples de base du cours.

## 4. Diagramme de classes

![Diagramme de classes](diagrammes/classes.png)

Les sous-classes `BasicTower`, `SplashTower` et `SlowTower` héritent de `Tower`. De la même manière, les types d’ennemis héritent de `Enemy`. Cet héritage permet de partager le code commun et d’utiliser le polymorphisme.

`Game` conserve les tours et ennemis de la partie dans des listes. La relation de composition exprime leur appartenance à cette partie. `GameMap` contient une liste de `MapPosition` décrivant le chemin.

Les classes de ciblage implémentent l’interface `ITargetStrategy`. Les factories conservent des créateurs qui implémentent `ITowerCreator` ou `IEnemyCreator`. Les losanges blancs représentent ici le regroupement de créateurs enregistrés ; les triangles blancs en pointillés représentent l’implémentation d’interfaces.

## 5. Diagramme de séquence : construire une tour

![Diagramme de séquence de construction](diagrammes/sequence_construction.png)

Lorsqu’un joueur clique sur une case, `MainWindow` appelle `Game.FindTower`. Si la case est libre, elle demande à `Game.Build` de construire la tour choisie. `Game` vérifie si la case est constructible et utilise `TowerFactory` pour créer l’objet. Si le joueur possède assez d’or, le prix est déduit et la tour est ajoutée à la liste. Le ViewModel signale ensuite les changements d’informations à l’interface, qui redessine la carte.

Le bouton **Recommencer** suit un principe plus simple : la fenêtre crée un nouveau `Game`, puis un nouveau ViewModel et actualise les contrôles. Les scores enregistrés restent accessibles grâce au même `ScoreManager`.

## 6. Diagramme d’activité : construire une tour

![Diagramme d’activité de construction](diagrammes/activite_construction.png)

Ce diagramme décrit les décisions prises lors de la construction. La partie doit être en cours ou en attente, la case doit être constructible et libre, et le joueur doit posséder suffisamment d’or. Si une condition échoue, la construction est refusée. Sinon, la tour est ajoutée et le prix est retiré de l’or du joueur.

## 7. Design patterns utilisés

### 7.1 Strategy

**Problème :** plusieurs algorithmes de ciblage sont nécessaires, et le joueur doit pouvoir changer de stratégie sans changer de tour.

**Solution :** `ITargetStrategy` définit la méthode `Select`. `ClosestStrategy`, `WeakestStrategy` et `AdvancedStrategy` implémentent chacune une sélection différente. `Tower` possède une propriété `Strategy` de type `ITargetStrategy`.

**Justification :** les algorithmes de ciblage sont séparés du code d’attaque. Le changement de stratégie se fait par remplacement de l’objet référencé. L’ajout d’une quatrième stratégie demanderait encore d’adapter `Game.ChangeStrategy` et le menu correspondant.

### 7.2 Factory

**Problème :** la création des tours et des ennemis ne doit pas être répétée à plusieurs endroits dans le programme.

**Solution :** `TowerFactory` et `EnemyFactory` reçoivent des créateurs par `Register`. Ces créateurs respectent les interfaces `ITowerCreator` et `IEnemyCreator`, qui imposent une méthode `Create`.

**Justification :** la factory n’a pas besoin de connaître toutes les classes concrètes. Un nouveau type peut être ajouté sans modifier la factory : il suffit de créer son fabricant et de l’enregistrer dans `Game`.

## 8. Principes SOLID

### Single Responsibility Principle (SRP)

Chaque classe possède une responsabilité principale. Par exemple, `GameMap` charge la carte, `WaveManager` organise les vagues, `ScoreManager` enregistre les scores et `MainWindow` gère l’affichage. Cette séparation limite la duplication et permet de tester les règles du jeu indépendamment de l’interface graphique.

### Dependency Inversion Principle (DIP)

`Tower` utilise l’interface `ITargetStrategy` au lieu de dépendre du code d’une stratégie particulière. De même, les factories manipulent des interfaces de créateurs. Les classes principales peuvent ainsi utiliser plusieurs implémentations sans connaître tous leurs détails.

### Open/Closed Principle (OCP)

Les classes abstraites `Tower` et `Enemy` permettent de créer de nouveaux types par héritage. Les factories ont été conçues pour recevoir de nouveaux créateurs sans modifier leur code. Il faut néanmoins enregistrer ces créateurs dans `Game`, et les stratégies supplémentaires demandent encore d’adapter leur sélection dans l’interface. Le principe est donc respecté sur certaines parties du projet, sans automatisation complète.

## 9. Démonstration de l’extensibilité

Pour ajouter un nouvel ennemi `GiantEnemy`, on crée d’abord une sous-classe de `Enemy` :

```csharp
public class GiantEnemy : Enemy
{
    public GiantEnemy() : base(250, 0.4, 40, 4)
    {
    }
}
```

Puis un créateur qui respecte l’interface `IEnemyCreator` :

```csharp
public class GiantEnemyCreator : IEnemyCreator
{
    public string Name { get { return "giant"; } }

    public Enemy Create()
    {
        return new GiantEnemy();
    }
}
```

Dans le constructeur de `Game`, on enregistre le créateur :

```csharp
enemyFactory.Register(new GiantEnemyCreator());
```

Enfin, on peut ajouter une ligne à `Data/waves.txt` :

```text
4;giant;2
```

La boucle de jeu n’a pas besoin d’être modifiée, car elle manipule les ennemis à travers le type parent `Enemy`.

L’ajout d’une tour suit le même principe : créer une sous-classe de `Tower`, implémenter sa méthode `Attack`, créer un `ITowerCreator` et l’enregistrer dans `Game`. La liste des tours de l’interface est construite à partir des noms enregistrés.

## 10. Conclusion

Ce Tower Defense m’a permis d’appliquer les notions du cours PO3T dans un programme concret. L’héritage et le polymorphisme simplifient la gestion des différents types de tours et d’ennemis. Strategy permet de modifier le ciblage pendant la partie, tandis que Factory regroupe la création des objets. La séparation entre logique de jeu et interface rend le projet plus facile à comprendre et à faire évoluer.

Le projet pourrait encore être amélioré en déplaçant les actions de la fenêtre vers des commandes du ViewModel et en simplifiant l’ajout de nouvelles stratégies. L’architecture actuelle privilégie cependant des classes et des méthodes compréhensibles avec la matière du cours.
