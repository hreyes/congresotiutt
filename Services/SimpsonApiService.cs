using System;
using System.Text.Json;
using Refit;
using SimpsonsApp.Interfaces;
using SimpsonsApp.Models;

namespace SimpsonsApp.Services;

public class SimpsonApiService : ISimpsonApi
{
    private readonly IApi _api;

    public SimpsonApiService()
    {
        var refitSettings = new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            })
        };

        _api = RestService.For<IApi>(Constants.SimpsonsUrl, refitSettings);
    }

    public async Task<CharactersResponse> GetCharacters(int page)
    {
        try
        {
            var response = await _api.GetCharacters(page);
            return response;
        }
        catch (Exception ex)
        {
            return new CharactersResponse
            {
                Count = 0,
                Next = null,
                Prev = null,
                Pages = 0,
                Results = new List<Character>()
            };
        }
    }

    public async Task<Character> GetCharacter(int id)
    {
        try
        {
            return await _api.GetCharacter(id);
        }
        catch (Exception ex)
        {
            return await Task.FromResult<Character>(null);
        }
    }
}
