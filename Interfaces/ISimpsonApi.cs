using System;
using SimpsonsApp.Models;

namespace SimpsonsApp.Interfaces;

public interface ISimpsonApi
{
    Task<CharactersResponse> GetCharacters(int page);
    Task<Character> GetCharacter(int id);
}
