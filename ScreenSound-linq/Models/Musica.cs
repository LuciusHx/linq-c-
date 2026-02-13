using System.Text.Json.Serialization;

namespace ScreenSound_linq.Models;


class Musica
{

    [JsonPropertyName("song")]
    public string Titulo { get; set; }

    [JsonPropertyName("artist")]
    public string Artista { get; set; }

    [JsonPropertyName("duration_ms")]
    public int Duracao { get; set; }

    [JsonPropertyName("genre")]
    public string Genero { get; set; }

    public void getDetailMusic()
    {
        Console.WriteLine(Artista, Titulo, Genero);
    }
}
