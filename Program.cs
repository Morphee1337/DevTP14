using System;
using System.Collections.Generic;

namespace DevTP14
{
    class Program
    {
        static void Main(string[] args)
        {
            Personne p1 = new Personne { Nom = "Alice", Age = 20 };
            Personne p2 = new Personne { Nom = "Alice", Age = 20 };
            Etudiant e1 = new Etudiant { Nom = "Bob", Age = 22, Formation = "BTS SIO" };
            Etudiant e2 = new Etudiant { Nom = "Bob", Age = 22, Formation = "BTS SIO" };

            Console.WriteLine("=== ToString() ===");
            Console.WriteLine(p1);
            Console.WriteLine(e1);

            Console.WriteLine("\n=== Equals() ===");
            Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
            Console.WriteLine($"e1.Equals(e2) = {e1.Equals(e2)}");

            Console.WriteLine("\n=== GetHashCode() ===");
            Console.WriteLine($"p1 hash = {p1.GetHashCode()}");
            Console.WriteLine($"p2 hash = {p2.GetHashCode()}");
            Console.WriteLine($"e1 hash = {e1.GetHashCode()}");
            Console.WriteLine($"e2 hash = {e2.GetHashCode()}");

            Console.WriteLine("\n=== GetType() ===");
            Console.WriteLine($"p1 type = {p1.GetType()}");
            Console.WriteLine($"e1 type = {e1.GetType()}");

            Console.WriteLine("\n=== Dictionary with Personne keys ===");
            var dict = new Dictionary<Personne, string>();
            dict[p1] = "Personne 1";
            Console.WriteLine($"dict contains p2? {dict.ContainsKey(p2)}");

            Console.WriteLine("\n=== HashSet with Etudiant ===");
            var set = new HashSet<Etudiant> { e1 };
            Console.WriteLine($"set contains e2? {set.Contains(e2)}");

            Console.WriteLine("\n=== Héritage ===");
            Personne pe = e1;
            Console.WriteLine($"objet pe est de type réel {pe.GetType()} et valeur {pe}");
        }
    }
}
