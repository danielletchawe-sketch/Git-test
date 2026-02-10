using System;
using System.Collections.Generic;
using System.Text;

namespace gestion_personnel
{
    internal class Personne
    {
        //Definition de la classe
        private string nom;
        private int age;

        //Definition des getters et setters
        public string Nom
        {
            get { return nom; }     
            set { nom = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }

       
        //Constructeur sans argument ou par defaut
        public Personne()
        {
            nom = "Inconnu";
            age = 0;
        }

        //Constructeur d'initialisation
        public Personne(string nom,int age) //Variable locale
        {
            this.nom = nom;
            this.age = age;
        }

        //Affichage

        public void AfficheInfo() 
        {
            Console.WriteLine($"Nom: {nom},Age:{age}");
        }
    }
    //Definition du programme principal
    
}
