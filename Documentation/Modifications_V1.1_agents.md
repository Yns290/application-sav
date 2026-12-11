# Version 1.1 – Assignation des tickets aux agents SAV

## 1. La demande du professeur

> Dans la V1, l'employé SAV traitait lui-même tous les tickets.
> En réalité, **l'administrateur assigne chaque ticket à un agent** selon le problème,
> et **c'est l'agent assigné qui fait évoluer le statut** du ticket.
> Il faut donc ajouter un **profil Agent**.

---

## 2. Ce qui change pour les utilisateurs

| Rôle | Compte de démo | Ce qu'il peut faire |
|---|---|---|
| **Client** | Alice, Bruno | Inchangé. Il voit en plus **quel agent** s'occupe de son ticket. |
| **Administrateur SAV** *(ancien « employé SAV »)* | Sarah | Voit **tous** les tickets, filtre « Non assignés », **assigne / réassigne** un ticket à un agent. **Ne change plus les statuts.** |
| **Agent SAV** *(nouveau)* | Karim (produits défectueux), Julie (livraison et colis) | Voit **uniquement ses tickets**, les **accepte / refuse** et fait **évoluer leur statut**. |

**Déroulement d'un ticket :**

```
1. Client       crée le ticket            → statut « Nouveau », aucun agent
2. Administrateur l'assigne à un agent    → statut toujours « Nouveau », agent = Karim
3. Agent        le traite                 → En cours → Accepté / Refusé → Résolu → Fermé
```

L'assignation **ne change pas le statut** : tous les changements de statut viennent de l'agent.
La **spécialité** de l'agent est affichée dans la liste pour aider l'administrateur à choisir ;
c'est lui qui décide (pas d'assignation automatique).

---

## 3. Règles de gestion

| Réf. | Règle | Où c'est vérifié |
|---|---|---|
| **RG11** *(modifiée)* | Seul **l'agent assigné** au ticket peut modifier son statut. | `TicketService.ChangerStatut` |
| **RG13** *(nouvelle)* | Seul l'administrateur peut assigner un ticket, et **uniquement à un agent SAV**. | `TicketService.AssignerTicket` |
| **RG14** *(nouvelle)* | Un ticket est assigné à **un seul agent au maximum** ; il peut être réassigné tant qu'il n'est pas fermé. | `TicketService.AssignerTicket` + colonne `id_agent` |
| **RG15** *(nouvelle)* | Un agent ne voit **que les tickets qui lui sont assignés**. | `TicketService.ConsulterTicketsAgent` et `ConsulterTicket` |

---

## 4. Fichiers modifiés (ce que j'ai touché)

### Couche « Données » (base SQLite)

| Fichier | Modification | Pourquoi |
|---|---|---|
| `SAV.Metier/Donnees/schema.sql` | Rôles possibles : `Client`, `Administrateur`, `AgentSav`. Nouvelle colonne `utilisateur.specialite`. Nouvelle colonne `ticket_sav.id_agent` (clé étrangère vers `utilisateur`, vide si pas assigné). | Stocker le rôle « agent », sa spécialité et l'agent de chaque ticket. |
| `SAV.Metier/Donnees/BaseDeDonnees.cs` | Numéro de **version du schéma** (`VersionSchema = 2`). Si la base sur le disque est plus ancienne, elle est supprimée puis recréée. | La structure a changé : une base V1 n'aurait pas les nouvelles colonnes. |
| `SAV.Metier/Donnees/DonneesDemo.cs` | Sarah devient administratrice. Ajout des agents Karim et Julie. Le ticket d'Alice est assigné à Karim, celui de Bruno n'est pas assigné. | Avoir des données pour la démonstration. |
| `SAV.Metier/Donnees/UserRepository.cs` | Lecture de la spécialité + nouvelle méthode `FindAgents()`. | Remplir la liste « Agent » de l'administrateur. |
| `SAV.Metier/Donnees/TicketRepository.cs` | La requête lit aussi l'agent (`LEFT JOIN` : le ticket est trouvé même sans agent). Nouvelles méthodes `FindByAgent()` et `Assign()`. | Afficher l'agent, lister les tickets d'un agent, enregistrer une assignation. |

### Couche « Modèles »

| Fichier | Modification |
|---|---|
| `SAV.Metier/Modeles/Enumerations.cs` | `Role` : `Client`, `Administrateur`, `AgentSav` (au lieu de `Client`, `EmployeSav`). |
| `SAV.Metier/Modeles/Libelles.cs` | Textes affichés pour les 3 rôles. |
| `SAV.Metier/Modeles/User.cs` | Nouvelle propriété `Specialite`. |
| `SAV.Metier/Modeles/SAVTicket.cs` | Nouvelles propriétés `IdAgent` (`int?` = peut être vide), `NomAgent`, `EstAssigne`. |

### Couche « Services » (règles de gestion)

| Fichier | Modification |
|---|---|
| `SAV.Metier/Services/TicketService.cs` | Nouvelles méthodes `AssignerTicket()`, `ListerAgents()`, `ConsulterTicketsAgent()`. `ChangerStatut()` vérifie maintenant que c'est **l'agent assigné**. `ConsulterTicket()` empêche un agent d'ouvrir le ticket d'un autre. `ConsulterTousLesTickets()` est réservé à l'administrateur. |

### Couche « Fenêtres »

| Fichier | Modification |
|---|---|
| `SAV.WinForms/Outils/AppServices.cs` | `TicketService` reçoit aussi `UserRepository` (pour la liste des agents). |
| `SAV.WinForms/Formulaires/FormConnexion.cs` | Commentaire : admin et agent ouvrent la même fenêtre d'accueil. |
| `SAV.WinForms/Formulaires/FormTicketsSav.cs` + `.Designer.cs` | La fenêtre s'adapte au rôle : **admin** = tous les tickets, colonne « Agent », filtre « Non assignés » ; **agent** = ses tickets seulement. |
| `SAV.WinForms/Formulaires/FormDetailTicket.cs` + `.Designer.cs` | Nouvelle ligne « Agent assigné ». Nouvelle zone **« Affectation à un agent »** (admin). La zone **« Traitement SAV »** n'est plus visible que pour l'agent. Fenêtre plus compacte pour tenir sur un écran d'ordinateur portable. |

### Tests et installation

| Fichier | Modification |
|---|---|
| `SAV.Tests/AffectationTests.cs` *(nouveau)* | 12 tests des règles RG11, RG13, RG14, RG15. |
| `SAV.Tests/BaseDeDonneesTests.cs` *(nouveau)* | Vérifie que relancer l'appli garde les données, et qu'une base V1 est bien recréée. |
| `SAV.Tests/TicketServiceTests.cs`, `AuthentificationTests.cs`, `BaseDeTest.cs` | Adaptés aux nouveaux rôles (c'est Karim, l'agent, qui change les statuts). **55 tests au total, tous réussis.** |
| `SAV.WinForms/SAV.WinForms.csproj`, `Installeur/SAV.iss` | Version 1.1.0. |

---

## 5. À reporter dans les documents de conception

### Cahier des charges
- **Partie 4 – Acteurs** : remplacer « Employé SAV » par **Administrateur SAV** (assigne les tickets) et ajouter **Agent SAV** (traite les tickets qui lui sont assignés).
- **Partie 8 – Besoins fonctionnels** :
  - F09 « Consulter les tickets » → acteur **Administrateur SAV** ;
  - F10 « Consulter le détail d'un ticket » → **Administrateur SAV / Agent SAV** ;
  - F11, F12, F13 → acteur **Agent SAV** ;
  - **F14 (nouveau)** – Administrateur SAV – *Assigner un ticket* – choisir l'agent qui traitera la demande ;
  - **F15 (nouveau)** – Agent SAV – *Consulter ses tickets* – afficher les tickets qui lui sont assignés.
- **Partie 9 – Règles de gestion** : modifier RG11, ajouter RG13, RG14, RG15 (tableau ci-dessus).
- **Partie 10 – Données** : Utilisateur → rôle CLIENT, ADMINISTRATEUR ou AGENT_SAV + spécialité ; Ticket SAV → agent assigné.

### Diagramme de cas d'utilisation
- 3 acteurs : **Client**, **Administrateur SAV**, **Agent SAV**.
- Administrateur : S'authentifier, Consulter les tickets, Consulter le détail d'un ticket, **Assigner un ticket**.
- Agent : S'authentifier, **Consulter ses tickets**, Consulter le détail d'un ticket, Accepter ou refuser une demande, Modifier le statut (et Répondre au client en V2).

### Diagramme de classes
- `User` : `role : enum(client, administrateur, agent_sav)` + **`specialite : string`** ; méthode **`findAgents() : array`**.
- `SAVTicket` : **`id_agent : int`** (peut être vide) ; méthodes **`findByAgent(agentId) : array`** et **`assign(id, agentId) : bool`**.
- Nouvelle association **User 0..1 —— « est assigné à » —— 0..\* SAVTicket**
  (un ticket a 0 ou 1 agent ; un agent a 0 ou plusieurs tickets).

### Diagrammes de séquence
- « Modifier le statut » : l'acteur devient **Agent SAV**, et ajouter la vérification
  *« le ticket est-il assigné à cet agent ? »* avant `updateStatus`.
- **Nouveau** diagramme « Assigner un ticket » :
  `Administrateur → IHM Ticket : choisir un agent` → `IHM → SAVController : assignerTicket(ticketId, agentId)`
  → `SAVController → User : find(agentId)` (vérifier que c'est un agent)
  → `SAVController → SAVTicket : assign(ticketId, agentId)` → confirmation → afficher l'agent assigné.

---

## 6. Démonstration (3 minutes)

1. **Sarah (admin)** : filtre « Non assignés » → ouvrir le ticket de Bruno (clavier endommagé)
   → choisir **Julie – Livraison et colis** → **Assigner**. Montrer qu'il n'y a pas de bouton pour changer le statut.
2. **Karim (agent)** : il ne voit **que** le ticket d'Alice, pas celui de Bruno.
3. **Julie (agent)** : elle voit le ticket de Bruno → « En cours » → Accepter → Résolu → Fermé.
4. **Bruno (client)** : son ticket est « Fermé », pris en charge par Julie Moreau.

## 7. Questions probables

- **« Pourquoi une seule fenêtre pour l'admin et l'agent ? »**
  Les deux affichent une liste de tickets ; seules les données et les boutons changent selon le rôle.
  Ça évite de dupliquer le code.
- **« Où est vérifié que seul l'agent assigné change le statut ? »**
  Dans `TicketService.ChangerStatut` : `if (ticket.IdAgent != agent.Id)` → refus. La fenêtre cache aussi
  les boutons, mais la vraie sécurité est dans le service, et un test (`AffectationTests`) le vérifie.
- **« Pourquoi `LEFT JOIN` pour l'agent ? »**
  Avec un `JOIN` normal, un ticket **sans agent** ne serait pas trouvé. Le `LEFT JOIN` garde le ticket et
  met le nom de l'agent à vide.
- **« Pourquoi `int?` pour `IdAgent` ? »**
  Le `?` signifie que la valeur peut être vide (`null`) : c'est le cas tant que le ticket n'est pas assigné.
