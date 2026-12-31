# Claude in Slay the Spire II

Plugin Claude Code : Claude joue à Slay the Spire 2 (parties complètes, Blitz, coop) via le mod STS2_MCP, sans lecture d'écran.

## Installation

1. `pwsh scripts/mod.ps1 setup` : crée le venv Python, compile le mod contre le jeu installé et le copie dans `mods/`.
2. Lancer le jeu une fois, Paramètres → Mods, cocher **STS2 MCP**, redémarrer le jeu.
3. Charger le plugin dans Claude Code : `claude --plugin-dir "D:\Projets Low\ClaudeInSlayTheSpireII"` (ou l'ajouter comme marketplace local).

## Commandes

- `/sts2:play [perso] [standard|blitz|daily|coop] [ascension]` : joue depuis l'écran courant.
- `/sts2:status` : jeu, mod, pont HTTP.
- `/sts2:enable`, `/sts2:disable` : déplace le mod dans ou hors de `mods/` (jeu fermé).
- `/sts2:rebuild` : recompile après un patch du jeu.

## Contenu

- `mod/` : copie de [STS2MCP](https://github.com/Gennadiyev/STS2MCP) (MIT), voir `mod/UPSTREAM.md` pour la version et nos changements.
- `skills/sts2-player/` : boucle de jeu et stratégie.
- `.mcp.json` : serveur MCP Python (stdio) qui parle au mod sur `localhost:15526`.

Prérequis : .NET SDK 9+ (`dotnet`), Python 3.11+, jeu sur la branche bêta (v0.115+).
