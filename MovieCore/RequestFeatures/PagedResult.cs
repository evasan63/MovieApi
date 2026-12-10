using System.Text.Json.Serialization;

namespace MovieCore.RequestFeatures
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; }

        public PaginationMetadata Metadata { get; }

        // Constructor for JSON deserialization
        [JsonConstructor]
        public PagedResult(
            IReadOnlyList<T> items,
            PaginationMetadata metadata)
        {
            Items = items;
            Metadata = metadata;
        }

        // Constructor for pagination
        public PagedResult(
            IReadOnlyList<T> items,
            int totalItems,
            int page,
            int pageSize)
        {
            Items = items;

            Metadata = new PaginationMetadata
            {
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    totalItems / (double)pageSize)
            };
        }
    }
}
