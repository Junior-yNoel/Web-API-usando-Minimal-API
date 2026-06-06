using Microsoft.AspNetCore.Mvc;
using NomadaDigital.Api.Models;
using NomadaDigital.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Lista en memoria
var songs = new List<Song>();
var idCounter = 1;

// 1. POST: Crear
app.MapPost("/api/songs", (CreateSongDto dto) => {
    if (string.IsNullOrEmpty(dto.Title) || string.IsNullOrEmpty(dto.Artist))
        return Results.BadRequest("Título y Artista son obligatorios.");
    
    if (songs.Any(s => s.Title == dto.Title && s.Artist == dto.Artist))
        return Results.BadRequest("La canción ya existe.");

    var newSong = new Song {
        Id = idCounter++,
        Title = dto.Title,
        Artist = dto.Artist,
        Album = dto.Album,
        DurationSeconds = dto.DurationSeconds,
        ReleaseYear = dto.ReleaseYear
    };
    songs.Add(newSong);
    return Results.Created($"/api/songs/{newSong.Id}", newSong);
});





// 2. GET: Consultar todos (con filtro opcional)
app.MapGet("/api/songs", ([FromQuery] string? title) => {
    if (!string.IsNullOrEmpty(title)) {
        var filtered = songs.Where(s => s.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        return Results.Ok(filtered);
    }
    return Results.Ok(songs);
});





// 3. GET: Por ID
app.MapGet("/api/songs/{id}", (int id) => {
    var song = songs.FirstOrDefault(s => s.Id == id);
    return song is not null ? Results.Ok(song) : Results.NotFound();
});




// 4. PUT: Actualización completa
app.MapPut("/api/songs/{id}", (int id, UpdateSongDto dto) => {
    var song = songs.FirstOrDefault(s => s.Id == id);
    if (song is null) return Results.NotFound();

    if (string.IsNullOrEmpty(dto.Title) || string.IsNullOrEmpty(dto.Artist))
        return Results.BadRequest("Título y Artista son obligatorios.");
    
    song.Title = dto.Title;
    song.Artist = dto.Artist;
    song.Album = dto.Album;
    song.DurationSeconds = dto.DurationSeconds;
    song.ReleaseYear = dto.ReleaseYear;
    
    return Results.Ok(song);
});





// 6. DELETE: Eliminar
app.MapDelete("/api/songs/{id}", (int id) => {
    var song = songs.FirstOrDefault(s => s.Id == id);
    if (song is null) return Results.NotFound();
    songs.Remove(song);
    return Results.Ok(song);
});

app.Run();