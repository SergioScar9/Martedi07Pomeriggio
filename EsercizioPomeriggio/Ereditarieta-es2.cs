// // Classe base
// public class Animale
// {
//     public virtual void FaiVerso()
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
//     public override void FaiVerso()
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