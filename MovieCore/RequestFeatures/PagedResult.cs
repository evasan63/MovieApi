using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.RequestFeatures
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; }

        public PaginationMetadata Metadata { get; }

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
