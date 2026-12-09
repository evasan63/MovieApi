using System;
using System.Collections.Generic;
using System.Text;

namespace MovieService.Contracts
{
    public interface IReviewCleanupService
    {
        Task<int> CleanupAsync(
            CancellationToken cancellationToken);
    }
}
