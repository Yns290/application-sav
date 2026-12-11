# Versions 1.1 et 1.2 – Assignation des tickets aux agents SAV

> **V1.1** : rôles administrateur / agent et assignation (parties 1 à 5).
> **V1.2** : le client voit qui traite son ticket, 4 agents, données de démo enrichies (partie 6).

## 1. La demande du professeur

> Dans la V1, l'employé SAV traitait lui-même tous les tickets.
> En réalité, **l'administrateur assigne chaque ticket à un agent** selon le problème,
> et **c'est l'agent assigné qui fait évoluer le statut** du ticket.
> Il faut donc ajouter un **profil Agent**.

---

## 2. Ce qui change pour les utilisateurs

| Rôle | Compte de démo | Ce qu'il peut faire |
|---|---|---|
| **Client** | Alice, Bruno, Chloé, Lucas | Inchangé. Il voit en plus **quel agent** s'occupe de son ticket. |
| **Administrateur SAV** *(ancien « employé SAV »)* | Sarah | Voit **tous** les tickets, filtre « Non assignés », **assigne / réassigne** un ticket à un agent. **Ne change plus les statuts.** |
| **Agent SAV** *(nouveau)* | Karim (produits défectueux), Julie (livraison et colis), Thomas (erreurs de préparation), Inès (autres demandes) | Voit **uniquement ses tickets**, les **accepte / refuse** et fait **évoluer leur statut**. |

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

## 6. Version 1.2 – ce qui a été ajouté

### Le client voit qui traite son ticket
- Liste « Mes tickets » : nouvelle colonne **« Pris en charge par »**, par exemple
  *Julie Moreau (Livraison et colis)*, ou *En attente d'attribution* tant que l'administrateur
  n'a pas choisi d'agent.
- Détail du ticket : la ligne **« Pris en charge par »** affiche *Karim Benali – Agent SAV, service « Produits défectueux »*.

### 4 agents au lieu de 2
Avec 2 agents, les motifs « Mauvais article », « Article manquant » et « Autre » n'avaient pas de
spécialiste. Il y a maintenant un agent pour chaque type de problème :

| Motif du ticket | Agent | Spécialité |
|---|---|---|
| Défectueux | Karim Benali | Produits défectueux |
| Endommagé | Julie Moreau | Livraison et colis |
| Mauvais article, Article manquant | Thomas Garnier | Erreurs de préparation |
| Autre | Inès Lambert | Autres demandes |

### Plus de données pour la démonstration
4 clients (Alice, Bruno, Chloé, Lucas), 12 produits, 6 commandes et **10 tickets**.
Chaque statut est représenté (Nouveau, En cours, Accepté, Refusé, Résolu, Fermé), et
**3 tickets ne sont pas encore assignés**, pour que l'administratrice puisse les distribuer.

### Fichiers modifiés en V1.2

| Fichier | Modification |
|---|---|
| `SAV.Metier/Modeles/SAVTicket.cs` | Nouvelle propriété `SpecialiteAgent`. |
| `SAV.Metier/Donnees/TicketRepository.cs` | La requête lit aussi `a.specialite` (la spécialité de l'agent, grâce au même `LEFT JOIN`). |
| `SAV.Metier/Donnees/DonneesDemo.cs` | 2 clients, 2 agents, 6 produits, 3 commandes et 8 tickets en plus. Les tickets ont maintenant une date de modification différente de leur date de création. |
| `SAV.Metier/Donnees/BaseDeDonnees.cs`, `schema.sql` | Version de schéma **3** : la base est recréée une fois pour charger les nouvelles données de démo. La structure des tables n'a pas changé. |
| `SAV.WinForms/Outils/Affichage.cs` | Méthodes `AgentCourt()` et `AgentComplet()` : elles écrivent le nom et le service de l'agent, ou « En attente d'attribution ». |
| `SAV.WinForms/Formulaires/FormMesTickets.cs` + `.Designer.cs` | Colonne « Pris en charge par » ; fenêtre élargie. |
| `SAV.WinForms/Formulaires/FormDetailTicket.cs` + `.Designer.cs` | Ligne « Pris en charge par » avec le service de l'agent. |
| `SAV.Tests/AffectationTests.cs` | 2 tests en plus : le client voit le nom et le service de l'agent ; un ticket non assigné n'a pas d'agent. **57 tests au total.** |

## 7. Démonstration (5 minutes)

1. **Lucas (client)** : `lucas.bernard@demo.fr`, « Mes tickets ». Il voit que son ticket « Webcam »
   est pris en charge par **Inès Lambert (Autres demandes)**, et que celui de l'enceinte a été refusé par Julie.
2. **Sarah (administratrice)** : filtre « Non assignés ». Il y a 3 tickets.
   - Clavier de Bruno (Endommagé) → **Julie**
   - Cartouches de Chloé (Article manquant) → **Thomas**
   - Écran d'Alice (Défectueux) → **Karim**

   Montrer qu'elle n'a aucun bouton pour changer le statut.
3. **Karim (agent)** : il voit **uniquement ses tickets** : câble, smartphone et écran. Son ticket SSD, déjà fermé,
   apparaît avec le filtre « Tous les tickets ».
   Ouvrir l'écran d'Alice → « En cours » → Accepter.
4. **Alice (client)** : son ticket « Écran » affiche maintenant *Karim Benali – Agent SAV, service
   « Produits défectueux »* et le statut « Accepté ».
5. *(Bonus)* **Julie** essaie d'ouvrir un ticket de Karim : impossible, il n'apparaît pas dans sa liste.


## 8. Questions probables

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
