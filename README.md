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
- `/sts2:autostart on|off` : ouvre Claude avec le jeu, pour le bouton.
- `/sts2:review` : relit le journal d'une partie et améliore le skill.
- `/sts2:status` : jeu, mod, pont HTTP.
- `/sts2:enable`, `/sts2:disable` : déplace le mod dans ou hors de `mods/` (jeu fermé).
- `/sts2:rebuild` : recompile après un patch du jeu.

## Mode auto : le bouton en jeu

Pendant une partie, un petit robot s'affiche à droite de l'écran. Il confie la partie à Claude, par exemple le temps d'une pause, et la reprend à tout moment. En coop, chacun a son propre bouton, qui ne concerne que son personnage.

Le bouton est installé avec le mod. Si le plugin était déjà installé avant son ajout : jeu fermé, `git pull` dans le dossier cloné, `/sts2:rebuild`, puis redémarrer Claude Code.

### S'en servir

1. Ouvrir Claude Code dans le dossier cloné et laisser la fenêtre ouverte. Claude attend le bouton sans consommer de tokens :

   ```powershell
   cd <dossier cloné>
   claude "/sts2:auto"
   ```

   Au premier lancement, accepter de faire confiance au dossier : ses réglages autorisent les outils du jeu, pour que Claude ne reste pas bloqué sur une demande d'autorisation.

2. En jeu, lancer ou reprendre une partie. Quand le robot est bleu, cliquer : Claude joue depuis l'écran courant.
3. Cliquer à nouveau pour reprendre la main, même au milieu d'un tour. Une carte déjà lancée se termine, rien d'autre ne part. Claude résume ce qu'il a joué, puis se remet en attente.

| Bouton | Ce qu'il veut dire | Un clic |
|---|---|---|
| ![Robot et croix, gris](docs/bouton-absent.png) | Aucune session Claude n'écoute : lancer `/sts2:auto` | active le mode, qui attend Claude |
| ![Robot et lecture, bleu](docs/bouton-pret.png) | Claude écoute | lui confie la partie |
| ![Robot et pause, vert](docs/bouton-joue.png) | Claude joue | rend la main tout de suite |
| ![Robot et roue, orange](docs/bouton-attente.png) | Mode activé, mais aucune session ne répond encore | annule |
| Roue sur fond bleu sombre | Claude démarre, ou résume ce qu'il vient de jouer | active le mode : Claude jouera dès qu'il sera prêt |
| Roue sur fond vert | Claude a la main et lit la partie avant son premier coup | rend la main |

### Ouvrir Claude avec le jeu

Pour ne plus lancer la commande à la main, taper une fois `/sts2:autostart on` dans Claude Code, après avoir utilisé `/sts2:auto` au moins une fois depuis le dossier cloné. Au prochain lancement du jeu, le mod ouvre Claude dans un terminal visible, sans prendre la place du jeu au premier plan, et le ferme quelques secondes après le jeu. Si une session attend déjà le bouton, il n'en ouvre pas d'autre.

C'est désactivé par défaut. Chaque lancement du jeu utilise un peu du forfait Claude, car Claude lit ses notes avant d'attendre le bouton, même si on ne clique jamais. `/sts2:autostart off` l'arrête. En cas de souci, regarder `Logs/auto-start.log` dans le dossier cloné.

### Comment Claude joue

Hors combat (récompenses, coffres, reliques, événements, repos, marchand), Claude relit les choix faits depuis le début de la partie et suit les habitudes du joueur. En combat, il suit son propre skill.

Cet historique vient du jeu. Le mod ne note que les étages joués par Claude, dans un petit fichier remplacé à chaque partie, pour les retrouver après « sauvegarder et quitter ».

Claude rend la main de lui-même à la fin de la partie ou s'il est bloqué. Il ne lance jamais une nouvelle partie et ne clique pas sur « Continuer » au menu.

### Si ça ne marche pas

- **Pas de bouton** : il n'apparaît que pendant une partie. Il disparaît aussi quand une autre session Claude joue (`/sts2:play`), et revient deux minutes après son dernier coup. S'il manque toujours, le mod est trop ancien : voir la mise à jour ci-dessus.
- **Le robot garde sa croix** : vérifier que la session Claude Code est ouverte et que `/sts2:auto` y tourne.
- **Claude s'arrête sur une demande d'autorisation** : Claude Code a été ouvert dans un autre dossier. Le rouvrir dans le dossier cloné, ou ajouter `"mcp__plugin_sts2_sts2__*"` à `permissions.allow` dans ses propres réglages.

## Contenu

- `mod/` : copie de [STS2MCP](https://github.com/Gennadiyev/STS2MCP) (MIT) avec nos changements, aussi publiés seuls dans le fork [lcaminon/STS2MCP](https://github.com/lcaminon/STS2MCP/tree/claude-plays). Voir `mod/UPSTREAM.md`.
- `skills/sts2-player/` : boucle de jeu, stratégie, bestiaire, cartes, suivi des personnages.
- `.mcp.json` : serveur MCP Python (stdio) qui parle au mod sur `localhost:15526`.
