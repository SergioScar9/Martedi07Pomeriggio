// using System;
// using System.Collections.Generic;

// public class Veicolo
// {
//     public string Marca;
//     public string Modello;

//     public Veicolo(string marca, string modello)
//     {
//         Marca = marca;
//         Modello = modello;
//     }

//     public virtual void StampaInfo()
//     {
//         Console.WriteLine($"Marca: {Marca}");
//         Console.WriteLine($"Modello: {Modello}");
//     }
// }

// public class Auto : Veicolo
// {
//     public int NumeroPorte;

//     public Auto(string marca, string modello, int numeroPorte) : base(marca, modello)
//     {
//         NumeroPorte = numeroPorte;
//     }

//     public override void StampaInfo()
//     {
//         Console.WriteLine($"\n === AUTO ===");
//         base.StampaInfo();
//         Console.WriteLine($"Numero porte: {NumeroPorte}");
//         Console.WriteLine($"==============");
//     }
// }

// public class Moto : Veicolo
// {
//     public string TipoManubrio;

//     public Moto(string marca, string modello, string tipoManubrio) : base(marca, modello)
//     {
//         TipoManubrio = tipoManubrio;
//     }

//     public override void StampaInfo()
//     {
//         Console.WriteLine($"\n=== MOTO ===");
//         base.StampaInfo();
//         Console.WriteLine($"Tipo manubrio: {TipoManubrio}");
//         Console.WriteLine($"==========");
//     }
// }

// public class Programma
// {
//     public static void Main()
//     {
//         Console.WriteLine($"=== GARAGE ===\n");
//         List<Veicolo> garage = new List<Veicolo>();

//         while (true)
//         {
//             Console.WriteLine($"\n MENU ");
//             Console.WriteLine($"Scegli un'opzione:");
//             Console.WriteLine($"1. Inserisci un nuovo veicolo");
//             Console.WriteLine($"2. Visualizza tutti i veicoli");
//             Console.WriteLine($"3. Uscire");
//             Console.Write("Scelta: ");
            
//             string scelta = Console.ReadLine().Trim(); 
//             if (scelta == "1")
//             {
//                 InserisciVeicolo(garage);
//             }
//             else if (scelta == "2")
//             {
//                 VisualizzaVeicoli(garage);
//             }
//             else if (scelta == "3")
//             {
//                 Console.WriteLine($"\nArrivederci!");
//                 break;
//             }
//             else
//             {
//                 Console.WriteLine($"\nOpzione non valida! Hai inserito: '{scelta}'");
//             }
//         }
//     }

//     static void InserisciVeicolo(List<Veicolo> garage)
//     {
//         Console.WriteLine("\n=== NUOVO VEICOLO ===");
//         Console.WriteLine("Che tipo di veicolo vuoi inserire?");
//         Console.WriteLine("1. Auto");
//         Console.WriteLine("2. Moto");
//         Console.Write("Scelta: ");

//         string tipo = Console.ReadLine().Trim(); 

//         Console.WriteLine($"🔍 DEBUG: tipo = '{tipo}'");

//         Console.Write("\nMarca: ");
//         string marca = Console.ReadLine().Trim(); 

//         Console.Write("Modello: ");
//         string modello = Console.ReadLine().Trim(); 

//         if (tipo == "1")
//         {
//             Console.Write("Numero porte: ");
//             int porte = int.Parse(Console.ReadLine().Trim()); 

//             Auto nuovaAuto = new Auto(marca, modello, porte);
//             garage.Add(nuovaAuto);

//             Console.WriteLine("\nAuto aggiunta al garage!");
            
//         }
//         else if (tipo == "2")
//         {
//             Console.Write("Tipo manubrio (es. Sportivo, Classico): ");
//             string manubrio = Console.ReadLine().Trim();

//             Moto nuovaMoto = new Moto(marca, modello, manubrio);
//             garage.Add(nuovaMoto);

//             Console.WriteLine("\nMoto aggiunta al garage!");
        
//         }
//         else
//         {
//             Console.WriteLine($"\nTipo non valido! Hai inserito: '{tipo}'");
//         }
//     }

//     static void VisualizzaVeicoli(List<Veicolo> garage)
//     {
        
//         if (garage.Count == 0)
//         {
//             Console.WriteLine("\nIl garage è vuoto!");
//             Console.WriteLine("\nPremi INVIO per tornare al menu...");
//             Console.ReadLine();
//             return;
//         }

//         Console.WriteLine($"\n=== VEICOLI NEL GARAGE ({garage.Count} totali) ===");

//         foreach (Veicolo veicolo in garage)
//         {
//             veicolo.StampaInfo();
//         }

//         Console.WriteLine("\nPremi INVIO per tornare al menu...");
//         Console.ReadLine();
//     }
// }