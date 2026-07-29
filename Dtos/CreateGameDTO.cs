using System.ComponentModel.DataAnnotations; // Used in validations of properties
namespace GameStore.Api.Dtos;

public record CreateGameDTO
{
    [Required][StringLength(50)] string Name{get;set;}
    [Required][StringLength(20)] string Genre{get;set;}
    [Required][Range(1,100)]public decimal Price{get;set;}
    [Required]public DateOnly ReleaseDate{get;set;}
    public CreateGameDTO(
        string name,
        string genre,
        decimal price,
        DateOnly releaseDate)
    {
        Name = name;
        Genre = genre;
        Price = price;
        ReleaseDate = releaseDate;
    }

    public void Deconstruct(out string name, out string genre, out decimal price, out DateOnly releaseDate)
    {
        name = Name;
        genre = Genre;
        price = Price;
        releaseDate = ReleaseDate;
    }
};