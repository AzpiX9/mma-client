# Mma.Client

> Ce fichier est à compléter par vos soins. Les endroits à compléter sont signalés par des **TODO**

## Description

`Mma.Client` est une application graphique pour consulter les occupations d'une salle de réunion. Elle permet, entre autres choses, de connaître l'occupation actuelle de la salle et de consulter les occupations par jour.

L'application est à déployer sur des écrans tactiles installés devant les accès à la salle de réunion.

## Développer le projet

### Prérequis

Vous devez avoir le SDK .NET 8 installé sur votre machine. Pour récupérer le projet, il est préférable d'avoir un client `git` installé. Enfin, nous vous recommandons d'utiliser un EDI comme Rider ou Visual Studio 2022.


- users.csv
- rooms.csv
- Events.ics

> **NOTE**
> Les fichiers exemples sont dans le répertoire *calendar* situé après la racine du lecteur
> ...C:\calendars\

### Construction


```bash
# Clonez le dépôt
> git clone https://git.helmo.be/lessons/info/q210138/mma-client.git

> cd [le chemin vers le dépôt local] # Accédez au répertoire du projet
> dotnet restore # Installez les dépendances 
> dotnet build # Construisez le projet
> dotnet test # Exécutez les tests unitaires
```

## Utilisation

```bash
> dotnet run --path "C:/calendars/" --room "LC1"
```