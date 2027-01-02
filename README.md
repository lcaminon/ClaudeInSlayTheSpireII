# Claude in Slay the Spire II

Plugin Claude Code : Claude joue à Slay the Spire 2 (parties complètes, Blitz, coop) via le mod STS2_MCP, sans lecture d'écran.

## Installer avec un agent

Donner le lien de ce dépôt à un agent qui peut lancer des commandes sur le PC (Claude Code, par exemple), avec cette phrase :

> Installe https://github.com/lcaminon/ClaudeInSlayTheSpireII sur ce PC en suivant la partie « Consignes pour l'agent » du README.

Il restera quelques gestes à faire soi-même : passer le jeu en bêta dans Steam, accepter les installations Windows, se connecter à Claude, cocher le mod dans le jeu et lancer Claude une première fois.

### Consignes pour l'agent

Ces étapes se font sur le PC Windows où Steam et le jeu sont installés, dans PowerShell et sans droits administrateur. Depuis un autre système, WSL ou le cloud, l'installation est impossible : le dire à la personne et lui donner la partie [Installation à la main](#installation-à-la-main).

Ne jamais fermer le jeu à la place de la personne : une partie peut être en cours. Lui demander de le faire.

1. **Demander à la personne** de vérifier deux choses : elle a un compte Claude payant (l'offre gratuite ne donne pas accès à Claude Code), et le jeu est en branche bêta (Steam → clic droit sur le jeu → Propriétés → Versions du jeu et bêtas → `public-beta`).

2. **Vérifier les outils** avec `git --version`, `dotnet --list-sdks` (9 ou plus), `python --version` (3.11 ou plus) et `claude --version`. Si `claude` est introuvable, essayer `& "$HOME\.local\bin\claude.exe" --version` : il peut être installé sans être dans le PATH. Dans ce cas, utiliser ce chemin complet à la place de `claude` dans la suite. Installer seulement ceux qui manquent, après accord de la personne. Windows peut lui demander de confirmer :

   ```powershell
   winget install --id Git.Git -e --source winget --accept-source-agreements --accept-package-agreements
   winget install --id Microsoft.DotNet.SDK.9 -e --source winget --accept-source-agreements --accept-package-agreements
   winget install --id Python.Python.3.13 -e --source winget --accept-source-agreements --accept-package-agreements
   winget install --id Anthropic.ClaudeCode -e --source winget --accept-source-agreements --accept-package-agreements
   ```

   Les outils installés restent introuvables dans la session en cours tant que le PATH n'est pas relu :

   ```powershell
   $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User")
   ```

3. **Cloner** dans un dossier durable, car le plugin s'exécute depuis là. Si le dossier existe déjà, faire `git pull` dedans :

   ```powershell
   git clone https://github.com/lcaminon/ClaudeInSlayTheSpireII.git "$HOME\ClaudeInSlayTheSpireII"
   cd "$HOME\ClaudeInSlayTheSpireII"
   ```

4. **Contrôler le jeu** : `GameVersion` doit être en v0.115 ou plus, et `GameRunning` à `False`.

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File scripts\mod.ps1 status
   ```

   Si le jeu n'est pas trouvé, demander son dossier à la personne et le mettre dans `$env:STS2_GAME_DIR`.

5. **Installer le mod**, bouton compris. C'est réussi si la commande se termine sans erreur par `Setup done` :

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File scripts\mod.ps1 setup
   ```

6. **Installer le plugin**, toujours depuis le dossier cloné :

   ```powershell
   claude plugin marketplace add ./
   claude plugin install sts2@claude-in-sts2
   ```

7. **Demander à la personne** de lancer le jeu, d'aller dans Paramètres → Mods, de cocher **STS2 MCP**, d'accepter l'avertissement, puis de redémarrer le jeu. La prévenir que le jeu utilise alors une sauvegarde séparée, où il copie sa progression la première fois.

8. **Vérifier** en relançant la commande de l'étape 4, jeu ouvert : `ModInstalled` et `Venv` à `True`, `HttpBridge` à `ok`.

9. **Demander à la personne** d'ouvrir elle-même PowerShell et de lancer la commande ci-dessous, avec le chemin du dossier cloné. Elle se connecte à Claude si besoin, lit la demande de confiance pour ce dossier et décide de l'accepter ou non. Ne pas le faire à sa place.

   ```powershell
   cd "$HOME\ClaudeInSlayTheSpireII"
   claude "/sts2:auto"
   ```

   En jeu, pendant une partie, elle clique sur le petit robot à droite de l'écran pour confier la partie à Claude, et reclique pour la reprendre. Pour que Claude joue sans le bouton : `/sts2:play`.

10. **Proposer, sans l'activer d'office**, l'ouverture de Claude avec le jeu. Chaque lancement du jeu utilise alors un peu du forfait Claude. Si la personne accepte :

    ```powershell
    powershell -NoProfile -ExecutionPolicy Bypass -File scripts\mod.ps1 autostart-on
    ```

Terminer en résumant à la personne ce qui a été installé, où se trouve le dossier, et ce qu'il lui reste à faire. Si une étape échoue, lui montrer le message d'erreur exact.

## Installation à la main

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
- `scripts/s2/` : commandes de jeu en ligne de commande (plus rapides que les outils MCP), avec leur mode d'emploi.
- `skills/sts2-player/` : boucle de jeu, stratégie, bestiaire, cartes, suivi des personnages.
- `.mcp.json` : serveur MCP Python (stdio) qui parle au mod sur `localhost:15526`.
