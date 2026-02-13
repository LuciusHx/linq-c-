using ScreenSound_linq.Models;

namespace ScreenSound_linq.Filters
{
    internal class LinqOrder
    {
        public static void GetOrdainedArtists(List<Musica> musicas)
        {
            var OrdainedArtists = musicas
                .OrderBy(m => m.Artista)
                .Select(m => m.Artista)
                .Distinct()
                .ToList();
            Console.WriteLine($" -------- Artista Ordenados -------- ");
            Console.WriteLine($"{OrdainedArtists.Count()} Encontrados.");
            foreach (var artist in OrdainedArtists) {
                Console.WriteLine(artist);  
            }
            
            
        }
        
    }
}
