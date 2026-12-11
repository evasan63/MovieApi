using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

using MovieCore.DTOs;
using MovieCore.RequestFeatures;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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
            var url = $"api/movies/{id}" +
                      "?withDetails=true" +
                      "&withActors=true" +
                      "&withReviews=true";

            using var response = await _client.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content
                    .ReadAsStringAsync();

                throw new HttpRequestException(
                    $"GET {response.RequestMessage?.RequestUri} failed. " +
                    $"Status: {response.StatusCode}. " +
                    $"Response: {errorContent}",
                    null,
                    response.StatusCode);
            }

            return await response.Content
                .ReadFromJsonAsync<MovieDetailDto>();
        }
        //public async Task<MovieDetailDto?> GetMovieAsync(int id)
        //{
        //    var response = await _client.GetAsync(
        //        $"api/movies/{id}" +
        //        "?withDetails=tru & withActors=true & withReviews=true");

        //    if (response.StatusCode == HttpStatusCode.NotFound)
        //        return null;

        //    response.EnsureSuccessStatusCode();

        //    return await response.Content
        //        .ReadFromJsonAsync<MovieDetailDto>();
        //}

        // POST: api/movies
        public async Task<MovieDto?> CreateMovieAsync(
            MovieCreateDto dto)
        {
            using var response = await _client.PostAsJsonAsync(
                "api/movies", dto);

            if (!response.IsSuccessStatusCode)
            {
                ProblemDetails? problem = null;

                try
                {
                    problem = await response.Content
                        .ReadFromJsonAsync<ProblemDetails>();
                }
                catch (System.Text.Json.JsonException)
                {
                    // The response did not contain valid ProblemDetails.
                }
                catch (NotSupportedException)
                {
                    // The response format was not supported.
                }

                throw new HttpRequestException(
                    problem?.Detail ??
                    problem?.Title ??
                    "Unable to create movie.",
                    null,
                    response.StatusCode);
            }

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

        // PATCH: api/movies/5
        public async Task<bool> PatchMovieAsync(
            int id,
            JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            using var content = JsonContent.Create(
                patchDocument,
                mediaType: new System.Net.Http.Headers
                    .MediaTypeHeaderValue(
                        "application/json-patch+json"));

            using var response = await _client.PatchAsync(
                $"api/movies/{id}", content);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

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
                        ?? "Unable to patch movie.",
                    null,
                    response.StatusCode);
            }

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

        // GET: api/genres
        public async Task<List<GenreDto>> GetGenresAsync()
        {
            var genres = new List<GenreDto>();

            int page = 1;
            const int pageSize = 50;

            while (true)
            {
                var result = await _client
                    .GetFromJsonAsync<PagedResult<GenreDto>>(
                        $"api/genres?page={page}&pageSize={pageSize}");

                if (result is null)
                {
                    throw new InvalidOperationException(
                        "No genre data was returned from the API.");
                }

                genres.AddRange(result.Items);

                if (page >= result.Metadata.TotalPages)
                    break;

                page++;
            }

            return genres
                .OrderBy(g => g.Name)
                .ToList();
        }

        public async Task AddActorToMovieAsync(
            int movieId, int actorId)
        {
            using var response = await _client.PostAsync(
                $"api/movies/{movieId}/actors/{actorId}",
                null);

            await EnsureMovieRequestSucceededAsync(response);
        }

        public async Task RemoveActorFromMovieAsync(
            int movieId, int actorId)
        {
            using var response = await _client.DeleteAsync(
                $"api/movies/{movieId}/actors/{actorId}");

            await EnsureMovieRequestSucceededAsync(response);
        }

        public async Task AddReviewAsync(
            int movieId, ReviewCreateDto dto)
        {
            using var response = await _client.PostAsJsonAsync(
                $"api/movies/{movieId}/reviews", dto);

            await EnsureMovieRequestSucceededAsync(response);
        }

        public async Task CreateMovieDetailsAsync(
            int movieId, MovieDetailsInputDto dto)
        {
            using var response = await _client.PostAsJsonAsync(
                $"api/movies/{movieId}/details", dto);

            await EnsureMovieRequestSucceededAsync(response);
        }

        public async Task UpdateMovieDetailsAsync(
            int movieId, MovieDetailsInputDto dto)
        {
            using var response = await _client.PutAsJsonAsync(
                $"api/movies/{movieId}/details", dto);

            await EnsureMovieRequestSucceededAsync(response);
        }

        private static async Task EnsureMovieRequestSucceededAsync(
            HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            var message = response.StatusCode switch
            {
                System.Net.HttpStatusCode.NotFound =>
                    "The requested resource was not found.",

                System.Net.HttpStatusCode.Conflict =>
                    "The operation conflicts with existing data.",

                System.Net.HttpStatusCode.BadRequest =>
                    "The supplied information is invalid.",

                _ => "The API request failed."
            };

            try
            {
                var problem = await response.Content
                    .ReadFromJsonAsync<ProblemDetails>();

                message = problem?.Detail
                    ?? problem?.Title
                    ?? message;
            }
            catch (System.Text.Json.JsonException)
            {
                // The API may return a plain text error message.
            }
            catch (NotSupportedException)
            {
            }

            throw new HttpRequestException(
                message, null, response.StatusCode);
        }
    }
}
