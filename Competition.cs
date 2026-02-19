using System;

namespace libtest
{
    public class Competition
    {
        private string nom;
        private int poste;
        private bool blesse;

        // Constructeur corrigé
        public Competition(string nom, int poste, bool blesse)
        {
            this.nom = nom;
            this.poste = poste;
            this.blesse = false;
        }
    }
}