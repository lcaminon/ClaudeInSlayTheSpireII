# Claude in Slay the Spire II

Plugin Claude Code : Claude joue à Slay the Spire 2 (parties complètes, Blitz, coop) via le mod STS2_MCP, sans lecture d'écran.

## Installation

Compter environ une demi-heure en partant de zéro. Windows uniquement.

### Prérequis

- Slay the Spire 2 sur Steam, en branche bêta : clic droit sur le jeu → Propriétés → **Versions du jeu et bêtas** → `public-beta`, puis laisser Steam télécharger. Le mod est fait pour la v0.115. En coop, tous les joueurs doivent être sur la même branche et la même version.
- Un compte Claude payant (Pro, Max...) : l'offre gratuite ne donne pas accès à Claude Code.
- [Claude Code](https://code.claude.com/docs/en/setup), lancé et connecté une première fois.
- [Git](https://git-scm.com/downloads/win).
- [.NET SDK 9 ou plus](https://dotnet.microsoft.com/download) : bien prendre le **SDK**, pas le Runtime.
- [Python 3.11 ou plus](https://www.python.org/downloads/) : cocher **Add python.exe to PATH** si l'installeur le propose.

Ouvrir ensuite une **nouvelle** fenêtre PowerShell (menu Démarrer → « PowerShell », pas besoin d'être administrateur) et vérifier que ces quatre commandes affichent un numéro de version :

```powershell
git --version
dotnet --list-sdks
python --version
claude --version
```

### Étapes

1. Jeu fermé, télécharger le plugin. Le dossier doit rester à cet endroit ensuite, le plugin s'exécute depuis là :

   ```powershell
   cd $HOME
   git clone https://github.com/lcaminon/ClaudeInSlayTheSpireII.git
   cd ClaudeInSlayTheSpireII
   ```

2. Lancer l'installation. Elle crée l'environnement Python, compile le mod contre le jeu installé et le copie dans le dossier `mods/` du jeu :

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\mod.ps1 setup
   ```

   C'est réussi si la dernière ligne commence par `Setup done`. Si le jeu n'est pas trouvé : Steam → clic droit sur le jeu → Gérer → Parcourir les fichiers locaux, copier le chemin, puis relancer après `$env:STS2_GAME_DIR = "<chemin copié>"`.

3. Lancer le jeu, Paramètres → Mods, cocher **STS2 MCP**, accepter l'avertissement, redémarrer le jeu.

4. Toujours dans ce dossier, ajouter le plugin à Claude Code :

   ```powershell
   claude plugin marketplace add ./
   claude plugin install sts2@claude-in-sts2
   ```

5. Jeu ouvert sur le menu principal, lancer `claude` dans PowerShell (une nouvelle session, pour charger le plugin), puis taper `/sts2:status`. La réponse attendue : mod installé, jeu lancé, pont HTTP qui répond. Lancer alors `/sts2:play`.

### À savoir

- Avec un mod actif, le jeu utilise une sauvegarde séparée (`modded/`). Depuis la v0.108, le premier lancement avec un mod y copie la progression normale et l'annonce dans une fenêtre ; ensuite, les deux sauvegardes évoluent chacune de leur côté. Désactiver les mods ramène la sauvegarde normale.
- Après une mise à jour du jeu : fermer le jeu, puis `/sts2:rebuild`.
- Mettre à jour le plugin : jeu fermé, `git pull` dans le dossier cloné, relancer la commande de l'étape 2, puis ouvrir une nouvelle session Claude Code.
- Désinstaller : `/sts2:disable` (jeu fermé), puis `claude plugin uninstall sts2@claude-in-sts2`.
- Le mod ne change pas les données de jeu (`affects_gameplay: false`) et n'écoute que sur `localhost:15526`.

## Commandes

- `/sts2:play [perso] [standard|blitz|daily|coop] [ascension]` : joue depuis l'écran courant.
- `/sts2:review` : relit le journal d'une partie et améliore le skill.
- `/sts2:status` : jeu, mod, pont HTTP.
- `/sts2:enable`, `/sts2:disable` : déplace le mod dans ou hors de `mods/` (jeu fermé).
- `/sts2:rebuild` : recompile après un patch du jeu.

## Contenu

- `mod/` : copie de [STS2MCP](https://github.com/Gennadiyev/STS2MCP) (MIT) avec nos changements, aussi publiés seuls dans le fork [lcaminon/STS2MCP](https://github.com/lcaminon/STS2MCP/tree/claude-plays). Voir `mod/UPSTREAM.md`.
- `skills/sts2-player/` : boucle de jeu, stratégie, bestiaire, cartes, suivi des personnages.
- `.mcp.json` : serveur MCP Python (stdio) qui parle au mod sur `localhost:15526`.
