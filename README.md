# Application SAV – Version 1.2

Application de bureau Windows de gestion d'un Service Après-Vente (projet BTS SIO SLAM).
Écrite en **C# (.NET 10)** avec **WinForms** pour les fenêtres et **SQLite** pour la base de données.

---

## 1. Comptes de démonstration

Au premier lancement, la base est créée avec des données de démonstration
(4 clients, 1 administratrice, 4 agents, 12 produits, 6 commandes, 10 tickets
dans tous les statuts, dont 3 qui attendent d'être assignés).

| Rôle | E-mail | Mot de passe |
|---|---|---|
| Client | `alice.martin@demo.fr` | `Client123!` |
| Client | `bruno.petit@demo.fr` | `Client123!` |
| Client | `chloe.dubois@demo.fr` | `Client123!` |
| Client | `lucas.bernard@demo.fr` | `Client123!` |
| Administratrice SAV (assigne les tickets) | `sarah.lefevre@demo.fr` | `Sav123!` |
| Agent SAV – produits défectueux | `karim.benali@demo.fr` | `Sav123!` |
| Agent SAV – livraison et colis | `julie.moreau@demo.fr` | `Sav123!` |
| Agent SAV – erreurs de préparation (mauvais article, article manquant) | `thomas.garnier@demo.fr` | `Sav123!` |
| Agent SAV – autres demandes | `ines.lambert@demo.fr` | `Sav123!` |

Chaque motif de ticket a son agent : Défectueux → Karim, Endommagé → Julie,
Mauvais article / Article manquant → Thomas, Autre → Inès.

---

## 2. Ce que fait l'application

**3 rôles** : le **client** crée et suit ses tickets ; l'**administrateur SAV** voit tous les tickets
et les **assigne** à un agent selon le problème ; l'**agent SAV** traite **uniquement les tickets qui
lui sont assignés** (il est le seul à pouvoir changer leur statut).
Le client voit **qui traite son ticket** (nom de l'agent et son service).
Détail des changements : [Documentation/Modifications_V1.1_agents.md](Documentation/Modifications_V1.1_agents.md).

| Réf. | Fonctionnalité | Qui | Fenêtre |
|---|---|---|---|
| F01 | S'authentifier | Tous | `FormConnexion` |
| F02 | Consulter ses commandes | Client | `FormCommandes` |
| F03 | Consulter une commande (articles, quantités, prix) | Client | `FormDetailCommande` |
| F04 | Créer un ticket SAV sur un article | Client | `FormCreerTicket` |
| F05 | Consulter ses tickets | Client | `FormMesTickets` |
| F06 / F10 | Consulter le détail d'un ticket | Tous (chacun les siens, l'admin tous) | `FormDetailTicket` |
| F09 | Consulter tous les tickets (filtre « Non assignés ») | Administrateur | `FormTicketsSav` |
| F14 | Assigner / réassigner un ticket à un agent | Administrateur | `FormDetailTicket` |
| F15 | Consulter les tickets qui lui sont assignés | Agent | `FormTicketsSav` |
| F12 | Accepter ou refuser une demande | Agent assigné | `FormDetailTicket` |
| F13 | Faire évoluer le statut | Agent assigné | `FormDetailTicket` |

**Prévu en V2** : messages (F07, F11) et pièces jointes (F08).
Les tables `message` et `piece_jointe` existent déjà dans la base.

**Cycle de vie d'un ticket** (seules ces transitions sont autorisées) :

```
Nouveau → En cours → Accepté → Résolu → Fermé
                   ↘ Refusé  ─────────→ Fermé
```

---

## 3. Organisation du code (architecture en couches)

```
SAV.sln                     ← la "solution" : regroupe les 3 projets
│
├── SAV.Metier/             ← le cœur : aucune fenêtre, uniquement la logique
│   ├── Modeles/            ← les classes du diagramme de classes
│   │   ├── User.cs, Order.cs, OrderLine.cs, Product.cs, SAVTicket.cs
│   │   ├── Enumerations.cs ← listes de valeurs (rôle, motif, état, solution, statut)
│   │   ├── Libelles.cs     ← textes en français affichés à l'écran
│   │   └── CycleTicket.cs  ← transitions de statut autorisées
│   ├── Donnees/            ← tout ce qui parle à la base SQLite
│   │   ├── schema.sql      ← script de création des tables
│   │   ├── BaseDeDonnees.cs← ouverture de la base, création au 1er lancement
│   │   ├── DonneesDemo.cs  ← données de démonstration
│   │   └── *Repository.cs  ← requêtes SQL de chaque table (Find, FindByUser, Create...)
│   └── Services/           ← règles de gestion (RG01 à RG11)
│       ├── AuthService.cs       ← connexion
│       ├── CommandeService.cs   ← "OrderController" des diagrammes de séquence
│       ├── TicketService.cs     ← "SAVController" des diagrammes de séquence
│       └── HachageMotDePasse.cs ← mots de passe hachés (PBKDF2)
│
├── SAV.WinForms/           ← l'interface : les fenêtres
│   ├── Program.cs          ← point de départ de l'application
│   ├── Formulaires/        ← 7 fenêtres (.cs = code, .Designer.cs = dessin)
│   └── Outils/             ← session de l'utilisateur connecté, aides d'affichage
│
├── SAV.Tests/              ← 57 tests automatiques des règles de gestion
│
└── Installeur/             ← fabrication du programme d'installation
    ├── SAV.iss             ← script Inno Setup
    └── creer-installeur.ps1
```

**Le chemin d'une action**, par exemple « Consulter ses tickets »
(cf. diagramme de séquence) :

```
FormMesTickets  →  TicketService.ConsulterTicketsClient()  →  TicketRepository.FindByUser()  →  SQLite
   (IHM)              (contrôle : RG02)                          (requête SQL)
```

**Sécurité :**
- Les mots de passe sont hachés (PBKDF2-SHA256 + sel), jamais stockés en clair.
- Toutes les requêtes SQL utilisent des paramètres (`@email`…), ce qui empêche les injections SQL.
- Chaque service vérifie le rôle et le propriétaire (un client ne voit que ses commandes et ses tickets).

---

## 4. Où est la base de données ?

`C:\Users\<vous>\AppData\Local\SAV\sav.db`

Pour **repartir de zéro** (retrouver les données de démo d'origine) : fermez l'application
puis supprimez ce fichier. Il sera recréé au prochain lancement.

Pour **regarder le contenu** de la base : ouvrez ce fichier avec *DB Browser for SQLite*.

---

## 5. Commandes utiles (PowerShell, dans le dossier du projet)

Lancer l'application :
```powershell
dotnet run --project SAV.WinForms
```

Lancer les tests automatiques :
```powershell
dotnet test
```

Fabriquer le programme d'installation (résultat : `Installeur\Sortie\Setup_SAV.exe`) :
```powershell
powershell -ExecutionPolicy Bypass -File .\Installeur\creer-installeur.ps1
```

Avec Visual Studio : ouvrir `SAV.sln`, puis appuyer sur **F5**.

---

## 6. Installer sur un autre ordinateur

1. Copier `Installeur\Sortie\Setup_SAV.exe` (clé USB, e-mail...).
2. Sur l'autre PC (Windows 10/11, 64 bits), double-cliquer dessus et suivre l'assistant.
   Aucun droit administrateur n'est nécessaire, et il n'y a rien d'autre à installer :
   .NET est inclus dans le programme.
3. L'application apparaît dans le menu Démarrer (et sur le Bureau si la case a été cochée).
4. Pour la désinstaller : *Paramètres Windows → Applications → Application SAV → Désinstaller*.
