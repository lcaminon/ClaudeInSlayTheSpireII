# Claude in Slay the Spire II

Plugin Claude Code : Claude joue à Slay the Spire 2 (parties complètes, Blitz, coop) via le mod STS2_MCP, sans lecture d'écran.

## Installation

Prérequis : Windows, le jeu sur Steam en branche bêta (v0.115+), [Git](https://git-scm.com/), [.NET SDK 9+](https://dotnet.microsoft.com/download), [Python 3.11+](https://www.python.org/downloads/) et [Claude Code](https://claude.com/claude-code).

1. Cloner le dépôt, jeu fermé :

   ```powershell
   git clone https://github.com/lcaminon/ClaudeInSlayTheSpireII.git
   ```

2. Dans le dossier cloné, lancer l'installation. Elle crée l'environnement Python, compile le mod contre le jeu installé et le copie dans le dossier `mods/` du jeu :

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\mod.ps1 setup
   ```

   Si le jeu n'est pas trouvé, indiquer son dossier avant : `$env:STS2_GAME_DIR = "<dossier du jeu>"`.

3. Lancer le jeu, Paramètres → Mods, cocher **STS2 MCP**, accepter, redémarrer le jeu.

4. Dans Claude Code, ajouter le dossier comme marketplace puis installer le plugin :

   ```
   /plugin marketplace add <dossier cloné>
   /plugin install sts2@claude-in-sts2
   ```

5. Vérifier avec `/sts2:status`, puis `/sts2:play`.

À savoir :

- Avec un mod actif, le jeu utilise un profil de sauvegarde séparé (`modded/`). Pour y retrouver sa progression, activer une fois le mod Workshop **ImportVanillaSaves**.
- Après une mise à jour du jeu : fermer le jeu, puis `/sts2:rebuild`.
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
