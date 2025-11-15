
using Refit;
using SimpsonsApp.Models;

namespace SimpsonsApp.Interfaces;

public interface IApi
{
    [Get("/api/characters?page={page}")]
    Task<CharactersResponse> GetCharacters(int page);
    
    [Get("/api/characters/{id}")]
    Task<Character> GetCharacter(int id);
}
