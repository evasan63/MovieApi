using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MovieCore.DomainContracts;
using MovieCore.Exceptions;
using MovieCore.Models;
using Xunit;

namespace MovieService.Tests
{
    public class GenreServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IGenreRepository> _genreRepositoryMock;
        private readonly GenreService _genreService;

        //***************************************************************************
        // Constructor sets up the mocks and initializes the GenreService for testing.
        //***************************************************************************
        public GenreServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _genreRepositoryMock =
                new Mock<IGenreRepository>();

            _unitOfWorkMock
                .Setup(u => u.Genres)
                .Returns(_genreRepositoryMock.Object);

            _genreService = new GenreService(
                _unitOfWorkMock.Object,
                NullLogger<GenreService>.Instance);
        }

        //***************************************************************************
        // Test GetAsync with a non-existing genre should throw 
        // GenreResourceNotFoundException
        //***************************************************************************
        [Fact]
        public async Task GetAsync_NonExistingGenre_ThrowsException()
        {
            // Arrange
            int genreId = 999;

            _genreRepositoryMock
                .Setup(r => r.GetAsync(genreId))
                .ReturnsAsync((Genre?)null);

            // Act & Assert
            await Assert.ThrowsAsync<GenreResourceNotFoundException>(
                () => _genreService.GetAsync(genreId));
        }
    }
}
