using MovieCore.RequestFeatures;
using System.Text.Json;

namespace MovieApi.Extensions
{
    public static class PaginationExtensions
    {
        public static void AddPaginationHeader(this HttpResponse response,
                                               PaginationMetadata metadata)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy =
                    JsonNamingPolicy.CamelCase
            };

            response.Headers["X-Pagination"] =
                JsonSerializer.Serialize(
                    metadata, options);
        }
    }
}
