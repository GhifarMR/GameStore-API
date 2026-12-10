using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto
(
    [Required][MaxLength(50)] string Name,
    [Required][MaxLength(50)] string Genre,
    [Required][Range(0, 10_000)] decimal Price,
    [Required] DateOnly ReleaseDate
);
