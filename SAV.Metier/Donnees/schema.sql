-- =====================================================================
--  Application SAV - Script de création de la base de données SQLite
--  BTS SIO SLAM
--
--  Ce script est exécuté automatiquement au démarrage de l'application.
--  "IF NOT EXISTS" : si les tables existent déjà, rien n'est modifié.
--
--  Version du schéma : 3 (V1.1 - ajout des agents SAV et de l'assignation ;
--                         V1.2 - données de démonstration enrichies).
--  Si la base sur le disque est d'une version plus ancienne, l'application
--  la supprime et la recrée (voir BaseDeDonnees.cs).
--
--  Les tables "message" et "piece_jointe" sont créées dès la V1 pour que
--  la base n'ait pas à être modifiée en V2, mais elles ne sont pas
--  encore utilisées par l'application.
-- =====================================================================

-- Utilisateur : un client, l'administrateur SAV ou un agent SAV.
-- Le mot de passe est stocké haché (jamais en clair).
-- "specialite" n'est remplie que pour les agents (ex. "Produits défectueux").
CREATE TABLE IF NOT EXISTS utilisateur (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    nom           TEXT    NOT NULL,
    prenom        TEXT    NOT NULL,
    email         TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    mot_de_passe  TEXT    NOT NULL,
    role          TEXT    NOT NULL CHECK (role IN ('Client', 'Administrateur', 'AgentSav')),
    specialite    TEXT
);

-- Produit vendu par l'entreprise.
CREATE TABLE IF NOT EXISTS produit (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    reference    TEXT    NOT NULL UNIQUE,
    nom          TEXT    NOT NULL,
    description  TEXT,
    prix         REAL    NOT NULL CHECK (prix >= 0)
);

-- Commande : appartient à un seul client (RG03).
CREATE TABLE IF NOT EXISTS commande (
    id              INTEGER PRIMARY KEY AUTOINCREMENT,
    id_utilisateur  INTEGER NOT NULL REFERENCES utilisateur(id),
    numero          TEXT    NOT NULL UNIQUE,
    date_commande   TEXT    NOT NULL,
    statut          TEXT    NOT NULL
);

-- Ligne de commande : un produit acheté dans une commande, avec sa quantité (RG04).
CREATE TABLE IF NOT EXISTS ligne_commande (
    id             INTEGER PRIMARY KEY AUTOINCREMENT,
    id_commande    INTEGER NOT NULL REFERENCES commande(id),
    id_produit     INTEGER NOT NULL REFERENCES produit(id),
    quantite       INTEGER NOT NULL CHECK (quantite > 0),
    prix_unitaire  REAL    NOT NULL CHECK (prix_unitaire >= 0)
);

-- Ticket SAV : concerne exactement une ligne de commande (RG05).
-- La règle "quantité <= quantité achetée" (RG06) est vérifiée par l'application.
-- "id_agent" : l'agent SAV à qui l'administrateur a assigné le ticket.
--              Vide (NULL) tant que le ticket n'est assigné à personne (RG14).
CREATE TABLE IF NOT EXISTS ticket_sav (
    id                    INTEGER PRIMARY KEY AUTOINCREMENT,
    id_ligne_commande     INTEGER NOT NULL REFERENCES ligne_commande(id),
    id_agent              INTEGER REFERENCES utilisateur(id),
    quantite              INTEGER NOT NULL CHECK (quantite > 0),
    motif                 TEXT    NOT NULL CHECK (motif IN ('Defectueux', 'Endommage', 'MauvaisArticle', 'ArticleManquant', 'Autre')),
    etat_article          TEXT    NOT NULL CHECK (etat_article IN ('NonOuvert', 'Ouvert', 'Endommage')),
    description           TEXT    NOT NULL,
    resolution_souhaitee  TEXT    NOT NULL CHECK (resolution_souhaitee IN ('Echange', 'Remboursement')),
    statut                TEXT    NOT NULL CHECK (statut IN ('Nouveau', 'EnCours', 'Accepte', 'Refuse', 'Resolu', 'Ferme')),
    date_creation         TEXT    NOT NULL,
    date_modification     TEXT    NOT NULL
);

-- Message échangé sur un ticket (utilisé en V2).
CREATE TABLE IF NOT EXISTS message (
    id              INTEGER PRIMARY KEY AUTOINCREMENT,
    id_ticket       INTEGER NOT NULL REFERENCES ticket_sav(id),
    id_utilisateur  INTEGER NOT NULL REFERENCES utilisateur(id),
    contenu         TEXT    NOT NULL,
    date_envoi      TEXT    NOT NULL
);

-- Pièce jointe d'un ticket, par exemple une photo (utilisé en V2).
CREATE TABLE IF NOT EXISTS piece_jointe (
    id              INTEGER PRIMARY KEY AUTOINCREMENT,
    id_ticket       INTEGER NOT NULL REFERENCES ticket_sav(id),
    nom_fichier     TEXT    NOT NULL,
    chemin_fichier  TEXT    NOT NULL,
    date_ajout      TEXT    NOT NULL
);
