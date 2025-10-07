using System;
using System.Collections.Generic;
using System.Linq;


public class Corso
{
    // Attributi comuni a tutti i corsi
    public string NomeCorso;
    public int DurataOre;
    public string Docente;
    public List<string> Studenti;

    // Costruttore
    public Corso(string nomeCorso, int durataOre, string docente)
    {
        NomeCorso = nomeCorso;
        DurataOre = durataOre;
        Docente = docente;
        Studenti = new List<string>();
    }

    
    public void AggiungiStudente(string nomeStudente)
    {
        Studenti.Add(nomeStudente);
        Console.WriteLine($"Studente '{nomeStudente}' aggiunto al corso!");
    }

   
    public virtual string ToString()
    {
        return $"Corso: {NomeCorso}\n" +
               $"Durata: {DurataOre} ore\n" +
               $"Docente: {Docente}\n" +
               $"Studenti iscritti: {Studenti.Count}";
    }

    
    public virtual void MetodoSpeciale()
    {
        Console.WriteLine("Metodo generico del corso");
    }
}


public class CorsoMusica : Corso
{
    
    public string Strumento;


    public CorsoMusica(string nomeCorso, int durataOre, string docente, string strumento) 
        : base(nomeCorso, durataOre, docente)
    {
        Strumento = strumento;
    }

    public override string ToString()
    {
        return $"=== CORSO DI MUSICA ===\n" +
        base.ToString()+ $"\nStrumento: {Strumento}";
    }

    public override void MetodoSpeciale()
    {
        Console.WriteLine($" Si tiene una prova pratica dello strumento: {Strumento}");
    }
}


public class CorsoPittura : Corso
{
    public string Tecnica;

    // Costruttore
    public CorsoPittura(string nomeCorso, int durataOre, string docente, string tecnica)
        : base(nomeCorso, durataOre, docente)
    {
        Tecnica = tecnica;
    }

    // Override del ToString
    public override string ToString()
    {
        return $" === CORSO DI PITTURA ===\n" +
               base.ToString() +
               $"\nTecnica: {Tecnica}";
    }

    public override void MetodoSpeciale()
    {
        Console.WriteLine($"Si lavora su una tela con tecnica: {Tecnica}");
    }
}


public class CorsoDanza : Corso
{
    public string Stile;

    // Costruttore
    public CorsoDanza(string nomeCorso, int durataOre, string docente, string stile)
        : base(nomeCorso, durataOre, docente)
    {
        Stile = stile;
    }

    
    public override string ToString()
    {
        return $" === CORSO DI DANZA ===\n" +
               base.ToString() +
               $"\nStile: {Stile}";
    }

    // Override del MetodoSpeciale
    public override void MetodoSpeciale()
    {
        Console.WriteLine($" Esecuzione coreografia nello stile: {Stile}");
    }
}


public class Programma
{
    public static void Main()
    {
        Console.WriteLine("=== SCUOLA ARTISTICA MULTIDISCIPLINARE ===\n");

        List<Corso> corsi = new List<Corso>();

        
        while (true)
        {
            MostraMenu();
            
            string scelta = Console.ReadLine().Trim();

            if (scelta == "1")
            {
                AggiungiCorsoMusica(corsi);
            }
            else if (scelta == "2")
            {
                AggiungiCorsoPittura(corsi);
            }
            else if (scelta == "3")
            {
                AggiungiCorsoDanza(corsi);
            }
            else if (scelta == "4")
            {
                AggiungiStudenteACorso(corsi);
            }
            else if (scelta == "5")
            {
                VisualizzaTuttiICorsi(corsi);
            }
            else if (scelta == "6")
            {
                CercaCorsiPerDocente(corsi);
            }
            else if (scelta == "7")
            {
                EseguiMetodoSpeciale(corsi);
            }
            else if (scelta == "0")
            {
                Console.WriteLine("\n Arrivederci!");
                break;
            }
            else
            {
                Console.WriteLine("\n Opzione non valida!");
            }
        }
    }

 

    static void MostraMenu()
    {
                Console.WriteLine("MENU PRINCIPALE");
        Console.WriteLine("[1] Aggiungi un corso di Musica");
        Console.WriteLine("[2] Aggiungi un corso di Pittura");
        Console.WriteLine("[3] Aggiungi un corso di Danza");
        Console.WriteLine("[4] Aggiungi studente a un corso (con selezione per indice)");
        Console.WriteLine("[5] Visualizza tutti i corsi");
        Console.WriteLine("[6] Cerca corsi per nome docente");
        Console.WriteLine("[7] Esegui metodo speciale di un corso (selezionato per indice)");
        Console.WriteLine("[0] Esci");
        Console.Write("Scelta: ");
    }

    static void AggiungiCorsoMusica(List<Corso> corsi)
    {
        Console.WriteLine("\n=== NUOVO CORSO DI MUSICA ===");
        
        Console.Write("Nome corso: ");
        string nome = Console.ReadLine().Trim();
        
        Console.Write("Durata (ore): ");
        int durata = int.Parse(Console.ReadLine().Trim());
        
        Console.Write("Nome docente: ");
        string docente = Console.ReadLine().Trim();
        
        Console.Write("Strumento: ");
        string strumento = Console.ReadLine().Trim();

        CorsoMusica nuovoCorso = new CorsoMusica(nome, durata, docente, strumento);
        corsi.Add(nuovoCorso);

        Console.WriteLine("\nCorso di Musica aggiunto con successo!");
    }

    static void AggiungiCorsoPittura(List<Corso> corsi)
    {
        Console.WriteLine("\n=== NUOVO CORSO DI PITTURA ===");
        
        Console.Write("Nome corso: ");
        string nome = Console.ReadLine().Trim();
        
        Console.Write("Durata (ore): ");
        int durata = int.Parse(Console.ReadLine().Trim());
        
        Console.Write("Nome docente: ");
        string docente = Console.ReadLine().Trim();
        
        Console.Write("Tecnica: ");
        string tecnica = Console.ReadLine().Trim();

        CorsoPittura nuovoCorso = new CorsoPittura(nome, durata, docente, tecnica);
        corsi.Add(nuovoCorso);

        Console.WriteLine("\nCorso di Pittura aggiunto con successo!");
    }

    static void AggiungiCorsoDanza(List<Corso> corsi)
    {
        Console.WriteLine("\n=== NUOVO CORSO DI DANZA ===");
        
        Console.Write("Nome corso: ");
        string nome = Console.ReadLine().Trim();
        
        Console.Write("Durata (ore): ");
        int durata = int.Parse(Console.ReadLine().Trim());
        
        Console.Write("Nome docente: ");
        string docente = Console.ReadLine().Trim();
        
        Console.Write("Stile: ");
        string stile = Console.ReadLine().Trim();

        CorsoDanza nuovoCorso = new CorsoDanza(nome, durata, docente, stile);
        corsi.Add(nuovoCorso);

        Console.WriteLine("\n Corso di Danza aggiunto con successo!");
    }

    static void AggiungiStudenteACorso(List<Corso> corsi)
    {
        if (corsi.Count == 0)
        {
            Console.WriteLine("\n Nessun corso disponibile! Aggiungi prima un corso.");
            return;
        }

        Console.WriteLine("\n=== AGGIUNGI STUDENTE A CORSO ===");
        Console.WriteLine("\nCorsi disponibili:");
        
        for (int i = 0; i < corsi.Count; i++)
        {
            Console.WriteLine($"[{i}] {corsi[i].NomeCorso} - Docente: {corsi[i].Docente}");
        }

        Console.Write("\nSeleziona l'indice del corso: ");
        int indice = int.Parse(Console.ReadLine().Trim());

        if (indice < 0 || indice >= corsi.Count)
        {
            Console.WriteLine("\nIndice non valido!");
            return;
        }

        Console.Write("Nome dello studente: ");
        string nomeStudente = Console.ReadLine().Trim();

        corsi[indice].AggiungiStudente(nomeStudente);
    }

    static void VisualizzaTuttiICorsi(List<Corso> corsi)
    {
        if (corsi.Count == 0)
        {
            Console.WriteLine("\nNessun corso disponibile!");
            Console.WriteLine("\nPremi INVIO per continuare...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"TUTTI I CORSI ({corsi.Count} totali)");

        for (int i = 0; i < corsi.Count; i++)
        {
            Console.WriteLine($"\n--- CORSO #{i} ---");
            Console.WriteLine(corsi[i].ToString());
            
            if (corsi[i].Studenti.Count > 0)
            {
                Console.WriteLine("\nStudenti iscritti:");
                foreach (string studente in corsi[i].Studenti)
                {
                    Console.WriteLine($"  • {studente}");
                }
            }
            else
            {
                Console.WriteLine("\nNessuno studente iscritto ancora.");
            }
        }

        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("Premi INVIO per continuare...");
        Console.ReadLine();
    }

    static void CercaCorsiPerDocente(List<Corso> corsi)
    {
        if (corsi.Count == 0)
        {
            Console.WriteLine("\n Nessun corso disponibile!");
            return;
        }

        Console.Write("\nInserisci il nome del docente da cercare: ");
        string nomeDocente = Console.ReadLine().Trim().ToLower();

        Console.WriteLine($"\n=== CORSI DEL DOCENTE '{nomeDocente}' ===");

        int trovati = 0;
        foreach (Corso corso in corsi)
        {
            if (corso.Docente.ToLower().Contains(nomeDocente))
            {
                Console.WriteLine($"\n{corso.ToString()}");
                Console.WriteLine(new string('-', 40));
                trovati++;
            }
        }

        if (trovati == 0)
        {
            Console.WriteLine($"\nNessun corso trovato per il docente '{nomeDocente}'");
        }
        else
        {
            Console.WriteLine($"\nTrovati {trovati} corsi");
        }

        Console.WriteLine("\nPremi INVIO per continuare...");
        Console.ReadLine();
    }

    static void EseguiMetodoSpeciale(List<Corso> corsi)
    {
        if (corsi.Count == 0)
        {
            Console.WriteLine("\nNessun corso disponibile!");
            return;
        }

        Console.WriteLine("\n=== ESEGUI METODO SPECIALE ===");
        Console.WriteLine("\nCorsi disponibili:");
        
        for (int i = 0; i < corsi.Count; i++)
        {
            Console.WriteLine($"[{i}] {corsi[i].NomeCorso}");
        }

        Console.Write("\nSeleziona l'indice del corso: ");
        int indice = int.Parse(Console.ReadLine().Trim());

        if (indice < 0 || indice >= corsi.Count)
        {
            Console.WriteLine("\nIndice non valido!");
            return;
        }

        Console.WriteLine();
        corsi[indice].MetodoSpeciale();

        Console.WriteLine("\nPremi INVIO per continuare...");
        Console.ReadLine();
    }
}