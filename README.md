# CoverflowDllPerso

Application Windows Forms en C# qui permet de visualiser et écouter les albums d'un artiste via l'API Deezer avec une interface Cover Flow 3D.

## 📋 Description

CoverflowDllPerso est une application de bureau développée en C# qui utilise l'API Deezer pour récupérer les informations sur les artistes, leurs albums et leurs morceaux. L'application affiche les pochettes d'albums dans un Cover Flow 3D interactif et permet de jouer les extraits audio via Windows Media Player.

## ✨ Fonctionnalités

- 🔍 Recherche d'artistes via l'API Deezer
- 🎨 Affichage des albums en Cover Flow 3D
- 🎵 Lecture des extraits audio des morceaux
- 📱 Interface Windows Forms intuitive
- 🖼️ Téléchargement automatique des pochettes d'albums

## 🏗️ Structure du projet

Le projet est composé de deux projets principaux :

### 1. CedricPrin (Bibliothèque de classes)
- **Album.cs** : Classe représentant un album avec ses propriétés et méthodes
- **Artist.cs** : Classe représentant un artiste avec sa discographie
- **Track.cs** : Classe représentant un morceau/titre
- **DeezerApi.cs** : Classe statique pour interagir avec l'API Deezer

### 2. CoverFlowDLLPerso (Application Windows Forms)
- **FrmDemarrage.cs** : Formulaire principal avec le Cover Flow et le lecteur audio
- **Program.cs** : Point d'entrée de l'application

## 🛠️ Technologies utilisées

- **.NET Framework 4.7.2**
- **C#**
- **Windows Forms**
- **API Deezer** (https://api.deezer.com)
- **CDI.IndexCard3D** : Bibliothèque pour le Cover Flow 3D
- **Windows Media Player** : Pour la lecture audio

## 📦 Prérequis

- Visual Studio 2017 ou supérieur
- .NET Framework 4.7.2
- Windows Media Player
- Bibliothèque CDI.IndexCard3D.dll (doit être présente dans le répertoire du projet)

## 🚀 Installation

1. Clonez le dépôt :
```bash
git clone https://github.com/cedric-prin/CoverflowDllPerso.git
cd CoverflowDllPerso
```

2. Ouvrez la solution dans Visual Studio :
```
CoverflowDllPerso.sln
```

3. Assurez-vous que la bibliothèque `CDI.IndexCard3D.dll` est disponible dans le chemin référencé dans le projet.

4. Compilez et exécutez le projet.

## 📖 Utilisation

1. Lancez l'application
2. L'application charge automatiquement les albums de l'artiste avec l'ID 71069 (configurable dans `FrmDemarrage.cs`)
3. Naviguez dans le Cover Flow pour sélectionner un album
4. Les morceaux de l'album sélectionné s'affichent dans la liste
5. Cliquez sur un morceau pour l'écouter

## 🔧 Configuration

Pour changer l'artiste par défaut, modifiez l'ID dans le fichier `FrmDemarrage.cs` :

```csharp
selectedArtistDetails = DeezerApi.getDetailsArtistById("71069");
```

Remplacez `"71069"` par l'ID de l'artiste souhaité.

## 📝 API Deezer

L'application utilise les endpoints suivants de l'API Deezer :
- `GET /artist/{id}` : Détails d'un artiste
- `GET /artist/{id}/albums` : Liste des albums d'un artiste
- `GET /album/{id}/tracks` : Liste des morceaux d'un album

## 📄 Licence

Ce projet est un projet personnel/éducatif.

## 👤 Auteur

**Cédric Prin**
- GitHub: [@cedric-prin](https://github.com/cedric-prin)

## 🙏 Remerciements

- API Deezer pour l'accès aux données musicales
- CDI.IndexCard3D pour la bibliothèque Cover Flow

