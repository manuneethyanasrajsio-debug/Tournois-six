/*
====================================================
RÉPONSES AUX QUESTIONS DU TP N°1 - Cas Tournois Six
====================================================

--- QUESTION 1 : Les 3 erreurs dans la classe Competition ---

Code avec erreurs :
    public class Competition
    {
        private string nom;
        private int poste;        // ERREUR 1
        private bool blesse;

        public Competition(string nom, string poste)  // ERREUR 2
        {
            this.nom = nom;
            this.blesse = false;  // ERREUR 3
        }
    }

ERREUR 1 : "private int poste;" → poste doit être un string, pas un int
ERREUR 2 : Le constructeur ne prend que 2 paramètres au lieu de 3
ERREUR 3 : "this.blesse = false;" → on n'affecte pas le paramètre blesse reçu

--- QUESTION 2 : Combien de paramètres devrait avoir le constructeur ? ---

Le constructeur devrait avoir 3 paramètres :
    - string nom
    - string poste
    - bool blesse

// QUESTION 3, 4, 5, 6 :
namespace MesCompetitions
{
    public class Competition
    {
        // QUESTION 5 : Attributs
        private string nom;
        private string poste;
        private bool blesse;

        // QUESTION 4 : Constructeur corrigé avec 3 paramètres (Question 2)
        public Competition(string nom, string poste, bool blesse)
        {
            this.nom = nom;
            this.poste = poste;
            this.blesse = blesse;
        }

        // QUESTION 6 : Méthodes (Getters et Setters)
        public string GetNom()
        {
            return nom;
        }

        public string GetPoste()
        {
            return poste;
        }

        public bool GetBlesse()
        {
            return blesse;
        }

        public void SetNom(string nom)
        {
            this.nom = nom;
        }

        public void SetPoste(string poste)
        {
            this.poste = poste;
        }

        public void SetBlesse(bool blesse)
        {
            this.blesse = blesse;
        }

        public override string ToString()
        {
            string etat = blesse ? "Blessé" : "En Forme";
            return $"Nom : {nom}\nPoste : {poste}\nBlessé : {etat}";
        }
    }
}

// QUESTION 7 :
using System;
using MesCompetitions;

class Program
{
    static void Main(string[] args)
    {
        // Création d'un joueur de compétition
        Competition joueur1 = new Competition("Ronaldo", "Attaquant", false);
        Console.WriteLine(joueur1.ToString());

        Console.WriteLine("---");

        // Deuxième joueur blessé
        Competition joueur2 = new Competition("Mbappe", "Milieu", true);
        Console.WriteLine(joueur2.ToString());

        Console.WriteLine("---");

        // Modifier un attribut avec un setter
        joueur2.SetBlesse(false);
        Console.WriteLine("Après guérison :");
        Console.WriteLine(joueur2.ToString());
    }
}

/*
Affiche :
Nom : Ronaldo
Poste : Attaquant
Blessé : En Forme
---
Nom : Mbappe
Poste : Milieu
Blessé : Blessé
---
Après guérison :
Nom : Mbappe
Poste : Milieu
Blessé : En Forme
*/