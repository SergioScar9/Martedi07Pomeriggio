// // Classe base
// public class Animale
// {
//     public  void FaiVerso() // TOLGO VITUAL PER USARE NEW PRCHè NON SERVE CON IL METODO NEW (visto che va a perdere con new l'ereditarietà del padre e lo sovrascriviamo)
//     {
//         Console.WriteLine("L'animale fa un verso.");
//     }
// }

// // Classe derivata
// public class Cane : Animale
// {
//     // Metodo specifico della classe derivata
//     public void Scodinzola()
//     {
//         Console.WriteLine("Il cane scodinzola.");
//     }
//     public new void FaiVerso() // metodo NEW 
//     {
//         Console.WriteLine($"L'animale fa tanti versi");
        
//     }
// }

// // Programma principale
// public class Programma
// {
//     public static void Main()
//     {
//         Cane mioCane = new Cane();  // Creazione di un oggetto della classe derivata
//         mioCane.FaiVerso();         // Metodo ereditato dalla classe base
//         mioCane.Scodinzola();   
//     }
// }