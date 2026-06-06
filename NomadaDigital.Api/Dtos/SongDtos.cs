namespace NomadaDigital.Api.Dtos;

public record CreateSongDto(string Title, string Artist, string Album, int DurationSeconds, int ReleaseYear);
public record UpdateSongDto(string Title, string Artist, string Album, int DurationSeconds, int ReleaseYear);
public record PatchSongDto(string? Title, string? Artist);