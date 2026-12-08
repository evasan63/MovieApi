namespace MovieCore.RequestFeatures
{
    public class PagedList<T>
    {
        public List<T> Items { get; }

        public PaginationMetadata Metadata { get; }

        public PagedList(
            List<T> items,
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
