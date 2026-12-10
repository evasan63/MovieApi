using MovieCore.DTOs;
using MovieCore.RequestFeatures;

using System.Net;
using System.Net.Http.Json;

namespace BlazorWebAppMovieAPI.Services
{
    public class MovieApiService : IMovieApiService
    {
        private readonly HttpClient _client;

        public MovieApiService(
            IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("MovieApi");
        }

        // GET: api/movies
        public async Task<PagedResult<MovieDto>> GetMoviesAsync(
            int page = 1,
            int pageSize = 10)
        {
            var result = await _client
                .GetFromJsonAsync<PagedResult<MovieDto>>(
                    $"api/movies?page={page}&pageSize={pageSize}");

            return result ?? throw new InvalidOperationException(
                "No movie data was returned from the API.");
        }

        // GET: api/movies/5
        public async Task<MovieDetailDto?> GetMovieAsync(int id)
        {
            var response = await _client.GetAsync(
                $"api/movies/{id}" +
                "?withDetails=true&withActors=true&withReviews=true");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<MovieDetailDto>();
        }

        // POST: api/movies
        public async Task<MovieDto?> CreateMovieAsync(
            MovieCreateDto dto)
        {
            var response = await _client.PostAsJsonAsync(
                "api/movies", dto);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<MovieDto>();
        }

        // PUT: api/movies/5
        public async Task<bool> UpdateMovieAsync(
            int id,
            MovieUpdateDto dto)
        {
            var response = await _client.PutAsJsonAsync(
                $"api/movies/{id}", dto);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();

            return true;
        }

        // DELETE: api/movies/5
        public async Task<bool> DeleteMovieAsync(int id)
        {
            var response = await _client.DeleteAsync(
                $"api/movies/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();

            return true;
        }
    }
}
