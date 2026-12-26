using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto
(
    [Required][MaxLength(50)] string Name,
    [Range(1, 50)] int GenreId,
    [Required][Range(0, 10_000)] decimal Price,
    [Required] DateOnly ReleaseDate
);
