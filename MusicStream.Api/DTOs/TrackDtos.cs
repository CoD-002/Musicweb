using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicStream.Api.DTOs;

public class SearchRequestDto : IValidatableObject
{
    [MaxLength(100)]
    public string? Q { get; set; }

    [MaxLength(100)]
    public string? Genre { get; set; }

    [MaxLength(300)]
    public string? Artist { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var q = Q?.Trim();
        var hasQuery = !string.IsNullOrEmpty(q);
        var hasFilter = !string.IsNullOrWhiteSpace(Genre) || !string.IsNullOrWhiteSpace(Artist);

        if (!hasQuery && !hasFilter)
        {
            yield return new ValidationResult(
                "Введите поисковый запрос (от 2 символов) или выберите жанр / исполнителя",
                new[] { nameof(Q) });
        }
        else if (hasQuery && q!.Length < 2)
        {
            yield return new ValidationResult(
                "Запрос должен содержать не менее 2 символов",
                new[] { nameof(Q) });
        }
    }
}

public class TrackDto
{
    public int Id { get; set; }
    public string JamendoId { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Artist { get; set; } = string.Empty;
    public string Genre { get; set; } = "Unknown";
    public string AudioUrl { get; set; } = string.Empty;
    public string CoverUrl { get; set; } = string.Empty;
    public int Duration { get; set; }
    public bool IsLiked { get; set; }
}

public class JamendoResponse
{
    [JsonPropertyName("headers")]
    public JamendoHeadersDto? Headers { get; set; }

    [JsonPropertyName("results")]
    public List<JamendoTrackDto> Results { get; set; } = new();
}

public class JamendoHeadersDto
{
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }
}

public class JamendoTrackDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("artist_name")]
    public string ArtistName { get; set; } = string.Empty;

    [JsonPropertyName("genre")]
    public string? Genre { get; set; }

    [JsonPropertyName("audio")]
    public string Audio { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public string Image { get; set; } = string.Empty;

    [JsonPropertyName("album_image")]
    public string? AlbumImage { get; set; }

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("musicinfo")]
    public JamendoMusicInfoDto? MusicInfo { get; set; }
}

public class JamendoMusicInfoDto
{
    [JsonPropertyName("tags")]
    public JamendoTagsDto? Tags { get; set; }
}

public class JamendoTagsDto
{
    [JsonPropertyName("genres")]
    [JsonConverter(typeof(JamendoTagListConverter))]
    public List<string>? Genres { get; set; }

    [JsonPropertyName("vartags")]
    [JsonConverter(typeof(JamendoTagListConverter))]
    public List<string>? VarTags { get; set; }
}

public sealed class JamendoTagListConverter : JsonConverter<List<string>?>
{
    public override List<string>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        if (reader.TokenType == JsonTokenType.String)
        {
            var raw = reader.GetString();
            if (string.IsNullOrWhiteSpace(raw))
                return new List<string>();

            return raw.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      .ToList();
        }

        if (reader.TokenType == JsonTokenType.StartArray)
        {
            var list = new List<string>();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    return list;
                if (reader.TokenType == JsonTokenType.String)
                {
                    var val = reader.GetString();
                    if (!string.IsNullOrWhiteSpace(val))
                        list.Add(val.Trim());
                }
            }
            return list;
        }

        reader.Skip();
        return null;
    }

    public override void Write(Utf8JsonWriter writer, List<string>? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStartArray();
        foreach (var item in value)
            writer.WriteStringValue(item);
        writer.WriteEndArray();
    }
}
