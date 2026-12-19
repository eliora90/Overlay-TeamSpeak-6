# Overlay TeamSpeak 6 pour Windows

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · **Français** · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**Voyez qui parle sur TeamSpeak 6 sans quitter votre jeu.** TS6 Overlay affiche les membres du canal vocal. Le nom de chaque personne qui parle passe en gras et s’entoure d’un cadre coloré. Deux icônes rouges distinctes signalent un micro coupé ou un son désactivé.

**[Télécharger la dernière version pour Windows x64](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [Licence MIT](LICENSE)

Cet overlay indépendant fonctionne sous Windows 10 et 11 x64 avec la version bêta du client **TeamSpeak 6.0.0-beta5.3**. Ce guide concerne la version 1.1.1 de l’overlay, disponible en dix langues.

![Overlay TS6 avec une personne qui parle et une autre dont le micro et le son sont coupés](assets/screenshots/teamspeak-6-overlay.png)

## Installer et connecter l’overlay

1. Ouvrez TeamSpeak 6 sur le même PC et rejoignez un canal vocal. Seule la personne qui souhaite voir l’overlay doit l’installer. Aucun bot ni droit d’administration du serveur n’est nécessaire.
2. Dans TeamSpeak, ouvrez **Paramètres → Remote Apps**, autorisez l’accès et relevez le port. Le port initial de TS6 Overlay est **5899**. Si vous utilisez déjà une application comme Stream Deck, indiquez le même port que dans TeamSpeak sous **Application**.
3. Téléchargez le fichier EXE dans **Assets**, placez-le dans un dossier permanent et lancez-le. Le programme inclut .NET. Autorisez **TS6 Overlay** lorsque TeamSpeak le demande.
4. Faites un clic droit sur l’icône dans la zone de notification et ouvrez **Settings**. Chaque nouvelle version démarre en anglais. Choisissez **Français** en haut de la fenêtre, puis **Enregistrer**.

**Déplacer l’overlay.** Gardez les paramètres ouverts et faites glisser un nom sur le bureau pour déplacer toute la liste. La position est enregistrée dès que vous relâchez le bouton de la souris. Fermez les paramètres pour rétablir le mode de verrouillage précédent.

Utilisez `Alt+T` ou double-cliquez sur l’icône pour afficher ou masquer l’overlay. Choisissez **Déplacer la superposition**, faites glisser un nom, puis sélectionnez **Verrouiller la superposition**.

## Personnaliser l’affichage

- Pour garder l’écran dégagé pendant les silences, choisissez **Seulement ceux qui parlent** et désactivez **Afficher les messages d’état en jeu** sous **Application**.
- Dans **Superposition**, réglez la taille de police, l’alignement, la largeur du panneau et la position des avatars. Dans **Couleurs**, choisissez les couleurs du texte, de la personne qui parle et du fond. Le curseur **Transparence des étiquettes** agit uniquement sur le fond. À 100 %, les noms, cadres, avatars et icônes restent visibles.
- Les changements apparaissent immédiatement dans l’aperçu et dans le jeu. **Enregistrer** laisse la fenêtre ouverte. **Annuler** ou Échap annule les modifications effectuées depuis le dernier enregistrement.

![Réglages de la superposition en français avec aperçu et couleurs](assets/screenshots/fr-overlay.png)

## Afficher un prénom à côté du pseudo

Dans TeamSpeak, chaque joueur peut cliquer sur son pseudo, puis sur le crayon, et saisir un prénom comme `Alex` dans le champ **Description** de son profil sur le serveur. Après enregistrement, choisissez **Pseudo + nom de la description** dans TS6 Overlay pour voir `Pseudo (Alex)`. Si le champ est vide, seul le pseudo apparaît.

## Connexion et mises à jour

L’onglet **Application** regroupe le port TeamSpeak, le raccourci, le lancement avec Windows et la transmission des clics au jeu. L’état de la connexion s’affiche en bas de la fenêtre.

Sélectionnez **Vérifier les mises à jour** pour comparer votre version à la dernière version stable sur GitHub. L’option **Rechercher les mises à jour au démarrage** est désactivée par défaut. Si une mise à jour est proposée, cliquez sur **Ouvrir GitHub**, téléchargez le nouvel EXE, fermez la version en cours via **Quitter** et remplacez le fichier. L’installation reste manuelle.

![Onglet Application en français avec le port et la vérification des mises à jour](assets/screenshots/fr-application.png)

## Dépannage et données locales

Si la liste est vide, vérifiez le port, l’autorisation et le canal vocal. Lors de connexions multiples, TS6 Overlay utilise la première. En cas de problème en plein écran, essayez le mode fenêtré sans bordure.

La connexion à TeamSpeak passe par `127.0.0.1`. TS6 Overlay télécharge les avatars et interroge GitHub lors des vérifications. Aucune télémétrie n’est envoyée. Les réglages et la clé sont dans `%LocalAppData%\TS6Overlay\`. Ne partagez jamais `apikey-<port>.bin`. Windows protège la clé avec votre compte utilisateur. Lors du passage à la version 1.1.1, TeamSpeak peut vous demander d’autoriser à nouveau TS6 Overlay.

**Passage à la version 1.1.1.** Désactivez le démarrage automatique de l’ancienne version, puis quittez-la depuis la zone de notification. Pour conserver vos réglages, copiez uniquement `config.json` de l’ancien profil dans le nouveau dossier avant le premier lancement.

[Compiler le projet (en anglais)](README.md#building-from-source)

La première version a été créée en vibe coding avec Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). La mise à jour v1.1.1 a été développée dans Codex avec ChatGPT 6.3-Astra.

## Soutenir le projet

Si cet overlay vous est utile, vous pouvez faire un don pour soutenir le projet. Vérifiez la cryptomonnaie et le réseau avant l’envoi.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
