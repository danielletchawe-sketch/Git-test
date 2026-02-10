using System;
using System.Collections.Generic;
using System.Text;

namespace gestion_personnel
{
    internal class CompteBancaire
    {
        private double solde;

        public double Solde
        {
            get
            {
                return this.solde;
            }
            set { solde = value; }
        }
        //Constructeur
        public CompteBancaire(double solde)
            { this.solde = solde; }
        
        public double Deposer(double montant) 
        {
            this.solde += montant;
            return solde;
        }

        public double Retirer(double montant)
        {
            if (solde <= montant)
            {
                solde -= montant;
                return solde;
            }
            else
            {
                return 0;
            }
        }

    }
}
