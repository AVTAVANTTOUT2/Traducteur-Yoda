# Traducteur YODA

Petit outil console .NET 10 pour traduire des phrases en style "Yoda".

## Description

Ce projet fournit un traducteur simple qui transforme une phrase française en syntaxe inspirée de Yoda. Le traducteur gère également la détection des expressions liées au côté obscur de la Force.

## Structure du projet

- `Program.cs` : point d'entrée de l'application.
- `TraducteurJedi.cs` : logique de traduction et règles de reformatage.
- `traducteurYODA.csproj` : configuration .NET.

## Utilisation

Construire le projet :

```bash
dotnet build
```

Exécuter avec une phrase en argument :

```bash
dotnet run -- "La confiance en toi, cultiver tu dois."
```

Exécuter en mode interactif :

```bash
dotnet run
```

Puis saisir une phrase quand le programme le demande.

## Exemple

Entrée :

```text
La confiance en toi, cultiver tu dois.
```

Sortie :

```text
cultiver tu dois La confiance en toi.
```

## Notes

- La traduction reste heuristique : elle réorganise les segments de phrase pour donner un style "Yoda".
- Les phrases contenant des références au côté obscur déclenchent une exception dédiée.
- Le programme ne reste plus bloqué avec `Console.ReadLine()` après l'affichage du résultat.
