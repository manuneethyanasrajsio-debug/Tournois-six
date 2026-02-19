using System;

namespace libtest
{
    public class Joueur
    { 
        private string nom;
        private string prenom;
        public bool blessure;
        public string poste;

       
        public Joueur(string nom, string prenom, string poste)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.poste = poste;
            this.blessure = false;
        }

        
        public string GetNom()
        {
            return nom;
        }

        public string GetPrenom()
        {
            return prenom;
        }

        public bool EstBlesse()
        {
            return blessure;
        }

        public void Blesser()
        {
            blessure = true;
        }

        public void Soigner()
        {
            blessure = false;
        }

        public override string ToString()
        {
            return prenom + " " + nom + " - Poste: " + poste + " - Blessé: " + blessure;
        }
    }
}
