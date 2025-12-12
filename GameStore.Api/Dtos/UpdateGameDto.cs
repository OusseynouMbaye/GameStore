using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class UpdateGameDto(
    [Required][StringLength(100)] string Name,
    [Required][StringLength(50)] string Genre,
    [Range(1, 200)] decimal Price,
    DateOnly ReleaseDate,
    [Url][StringLength(200)] string ImageUrl
);