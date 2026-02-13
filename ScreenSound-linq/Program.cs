using ScreenSound_linq.Models;
using ScreenSound_linq.Filters;
using System.Text.Json;

using (HttpClient client = new HttpClient())
{
    try
    {
        string res = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(res)!;
        //LinqFilter.AllGenres(musicas);
        LinqFilter.FilterByArtist(musicas, "Kendrick Lamar");
        //LinqOrder.GetOrdainedArtists(musicas);
        //LinqFilter.FilterArtistByGen(musicas, "rock");
    } catch (Exception ex){ 
        Console.WriteLine(ex.Message);   
    }

}
