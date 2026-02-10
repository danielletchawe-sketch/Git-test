using gestion_personnel;

class Program
{
    static void Main()
    {
        //Creation des instances
        //Personne personne1 = new Personne();
        //Personne personne2 = new Personne("Danielle", 22);

        ////Appel de la methode AfficheInfo
        //personne1.AfficheInfo();
        //personne2.AfficheInfo();

        ////Manipulation des getters et des setters
        //Console.WriteLine($"Nom : {personne1.Nom}");
        //personne1.Age = 21;  //Setter
        //personne1.AfficheInfo();

        //Creation des rectangles
        //Rectangle rectangle = new Rectangle(8, 4);
        //rectangle.Affiche();
        //Console.WriteLine($"Surface : {rectangle.calculAire()}");
        //Console.ReadLine();

        //Exercice 4 CompteBancaire
        CompteBancaire compte=new CompteBancaire();
        compte.Deposer(10.2);




    }
}
