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
- `/sts2:auto` : attend le bouton en jeu, voir ci-dessous.
- `/sts2:review` : relit le journal d'une partie et améliore le skill.
- `/sts2:status` : jeu, mod, pont HTTP.
- `/sts2:enable`, `/sts2:disable` : déplace le mod dans ou hors de `mods/` (jeu fermé).
- `/sts2:rebuild` : recompile après un patch du jeu.

## Mode auto

Un bouton à droite de l'écran, visible pendant une partie, confie la partie à Claude et la reprend.

1. Dans Claude Code, lancer `/sts2:auto` et laisser la session ouverte. Elle attend le bouton sans consommer de tokens.
2. En jeu, cliquer sur le robot avec le symbole lecture. Le bouton passe au vert, avec le symbole pause, et Claude joue depuis l'écran courant.
3. Cliquer à nouveau pour reprendre la main. Une carte déjà lancée se termine, rien d'autre ne part, même au milieu d'un tour. Claude résume ce qu'il a joué puis se remet en attente.

Pour les choix hors combat (récompenses, coffres, reliques, événements, repos, marchand), Claude relit ce que tu as pris et refusé depuis le début de la partie et joue au plus proche de tes habitudes. Cet historique vient du jeu lui-même. Le mod ne note que les étages joués par Claude, dans un petit fichier remplacé à chaque partie, pour les retrouver après « sauvegarder et quitter ».

Le bouton montre un robot et un symbole :

- lecture, fond bleu : Claude écoute, cliquer pour lui confier la partie ;
- pause, fond vert : Claude joue, cliquer pour reprendre la main ;
- roue qui tourne, fond orange : le mode est activé, mais aucune session Claude ne répond encore ;
- croix, gris effacé : aucune session Claude n'écoute.

Claude rend la main de lui-même à la fin de la partie ou s'il est bloqué, et n'en lance jamais une nouvelle.

Pour que Claude ne reste pas bloqué sur une demande d'autorisation pendant une absence, les outils du jeu doivent être autorisés. C'est fait si Claude Code est ouvert dans le dossier cloné (`.claude/settings.json`). Ailleurs, ajouter `"mcp__plugin_sts2_sts2__*"` à `permissions.allow` dans ses réglages.

## Contenu

- `mod/` : copie de [STS2MCP](https://github.com/Gennadiyev/STS2MCP) (MIT) avec nos changements, aussi publiés seuls dans le fork [lcaminon/STS2MCP](https://github.com/lcaminon/STS2MCP/tree/claude-plays). Voir `mod/UPSTREAM.md`.
- `skills/sts2-player/` : boucle de jeu, stratégie, bestiaire, cartes, suivi des personnages.
- `.mcp.json` : serveur MCP Python (stdio) qui parle au mod sur `localhost:15526`.
