using System.Threading.Channels;

namespace es_19._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nomi = new List<string>() { "federica", "antonio", "maria", "greta", "serena", "sandra" };
            Console.WriteLine("Inserire un nome");
            string nome = Console.ReadLine().ToLower();
            int posizione = -1;
            for (int i = 0; i < nomi.Count; i++)
            {
                if (nomi[i] == nome)
                {
                    posizione = i;
                }
            }
            if (posizione == -1)
                Console.WriteLine("Nome non trovato");
            else
                Console.WriteLine($"Il nome {nomi[posizione]} si trova in posizione {posizione+1}");
        }
    }
}
