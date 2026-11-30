# CoFrance for Loupedeck

🇫🇷 [Français](#français) · 🇬🇧 [English](#english)

![Boutons / Buttons](docs/preview.png)

---

## Français

Commande le plugin [CoFrance](https://github.com/vaccfr/CoFrance-v2) d'EuroScope depuis un Loupedeck.
Les actions sont celles de [CoFranceStreamDeck](https://github.com/AlexisBalzano/CoFranceStreamDeck)
d'Alexis Balzano, dont il ne reprend ni le code ni les icônes.
Projet communautaire, sans lien avec CoFrance, EuroScope, VATSIM ni Logitech.

### Prérequis

- Windows et Logi Plugin Service 6.4 ou plus récent
- EuroScope avec CoFrance v2

### Installation

1. Télécharge le fichier `.lplug4` dans les [Releases](../../releases).
2. Double-clique dessus.
3. Dans Loupedeck, affiche le plugin **CoFrance** et glisse ses actions sur tes touches. Rien à régler.

### Les boutons

| Groupe | Contenu |
| --- | --- |
| **Tools** | QDM, SEP, effacer l'écran, effacer le groupe de conflit, centrer, Conf STD |
| **Speed Vector** | On/off, 1 à 6 minutes |
| **Range Rings** | On/off, ajouter, supprimer |
| **Filters** | Quick look, filtres d'altitude haut et bas : on/off, monter, baisser |
| **Windows** | Recherche, agenda, réglages, listes secteur, CPDLC, attentes et départs |
| **Timers** | 1, 2 et 3 minutes |

**Minuteries** : un appui démarre, le suivant remet au repos. À la fin, elles clignotent en rouge et jaune,
puis reviennent au repos après 30 secondes. Elles sont indépendantes de celle de CoFrance.

### Si rien ne se passe

Le bouton dit pourquoi pendant trois secondes :

| Affichage | Signification |
| --- | --- |
| Orange, AUTRE FENETRE | Envoyé, mais à l'autre EuroScope |
| Rouge, EUROSCOPE ? | EuroScope est fermé |
| Rouge, COFRANCE ? | CoFrance n'écoute pas |
| Rouge, PORT 8080 ? | Le port est pris par un autre programme |
| Rouge, ERREUR | CoFrance a refusé ou n'a pas répondu |

**Deux EuroScope ouverts** : seul le premier ouvert reçoit les commandes de CoFrance, le plugin n'y peut rien.
Ouvre en premier celui où tu veux t'en servir.

---

## English

Controls the [CoFrance](https://github.com/vaccfr/CoFrance-v2) plugin of EuroScope from a Loupedeck.
The actions are the ones of [CoFranceStreamDeck](https://github.com/AlexisBalzano/CoFranceStreamDeck) by Alexis
Balzano; neither its code nor its icons are used.
Community project, not affiliated with CoFrance, EuroScope, VATSIM or Logitech.

### Requirements

- Windows and Logi Plugin Service 6.4 or later
- EuroScope with CoFrance v2

### Installation

1. Download the `.lplug4` file from the [Releases](../../releases).
2. Double-click it.
3. In Loupedeck, show the **CoFrance** plugin and drag its actions onto your keys. Nothing to set.

### Buttons

| Group | Content |
| --- | --- |
| **Tools** | QDM, SEP, clear screen, clear conflict group, center, Conf STD |
| **Speed Vector** | On/off, 1 to 6 minutes |
| **Range Rings** | On/off, add, remove |
| **Filters** | Quick look, upper and lower altitude filters: on/off, increase, decrease |
| **Windows** | Find, agenda, settings, sector, CPDLC, holding and departure lists |
| **Timers** | 1, 2 and 3 minutes |

**Timers**: a press starts, the next one goes back to idle. When over, they blink red and yellow, then go
back to idle after 30 seconds. They are independent of the one of CoFrance.

### If nothing happens

The button tells why for three seconds:

| Shows | Meaning |
| --- | --- |
| Orange, AUTRE FENETRE | Sent, but to the other EuroScope |
| Red, EUROSCOPE ? | EuroScope is closed |
| Red, COFRANCE ? | CoFrance doesn't listen |
| Red, PORT 8080 ? | The port is taken by another program |
| Red, ERREUR | CoFrance refused or didn't answer |

**Two EuroScope open**: only the first one opened gets the commands of CoFrance, the plugin can't change that.
Open first the one where you want to use it.
