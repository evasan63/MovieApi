using Microsoft.AspNetCore.Mvc;

using MovieCore.DTOs;
using MovieCore.RequestFeatures;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BlazorWebAppMovieAPI.Services
{
    public class ActorApiService : IActorApiService
    {
        private readonly HttpClient _client;

        public ActorApiService(
            IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("MovieApi");
        }

        // GET: api/actors
        public async Task<List<ActorDto>> GetActorsAsync(
            string? name = null)
        {
            var actors = new List<ActorDto>();

            int page = 1;
            const int pageSize = 50;

            while (true)
            {
                var url = $"api/v1/actors?page={page}&pageSize={pageSize}";

                if (!string.IsNullOrWhiteSpace(name))
                {
                    url += $"&name={Uri.EscapeDataString(name.Trim())}";
                }

                var result = await _client
                    .GetFromJsonAsync<PagedResult<ActorDto>>(url);

                if (result is null)
                {
                    throw new InvalidOperationException(
                        "No actor data was returned from the API.");
                }

                actors.AddRange(result.Items);

                if (page >= result.Metadata.TotalPages)
                    break;

                page++;
            }

            return actors.OrderBy(a => a.Name).ToList();
        }

        // GET: api/actors/5
        public async Task<ActorDto?> GetActorAsync(int id)
        {
            using var response = await _client
                .GetAsync($"api/v1/actors/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ActorDto>();
        }

        // POST: api/actors
        public async Task<ActorDto?> CreateActorAsync(
            ActorCreateDto dto)
        {
            using var response = await _client
                .PostAsJsonAsync("api/v1/actors", dto);

            if (!response.IsSuccessStatusCode)
            {
                ProblemDetails? problem = null;

                try
                {
                    problem = await response.Content
                        .ReadFromJsonAsync<ProblemDetails>();
                }
                catch (JsonException)
                {
                }
                catch (NotSupportedException)
                {
                }

                throw new HttpRequestException(
                    problem?.Detail
                        ?? problem?.Title
                        ?? "Unable to create actor.",
                    null,
                    response.StatusCode);
            }

            return await response.Content
                .ReadFromJsonAsync<ActorDto>();
        }
    }
}
