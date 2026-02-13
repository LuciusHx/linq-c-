using ScreenSound_linq.Models;

namespace ScreenSound_linq.Filters
{
    internal class LinqFilter
    {
        public static void AllGenres(List<Musica> musicas) {
            var allGen = musicas.Select(gen => gen.Genero).Distinct().ToList();
            foreach (var m in allGen)
            {
                Console.WriteLine($"- {m} ");
            }
        }

        public static void FilterByArtist(List<Musica> musicas, string artist) {
            var FilteredArtist = musicas.Where(a => a.Artista.Equals(artist)).ToList();
            foreach (var a in FilteredArtist)
            {
                Console.WriteLine($"- {a.Titulo}");
            }
        }

        public static void FilterArtistByGen(List<Musica> musicas, string genre) 
        {
            var artistForGen = musicas
                .Where(m => m.Genero.Contains(genre))
                .Select(m => m.Artista)
                .Distinct()
                .ToList();
            foreach (var a in artistForGen) {
                Console.WriteLine(a);
            }
        }
    }
}
 