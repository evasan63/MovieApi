using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;

namespace MovieService.Tests
{
    public class MovieServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMovieRepository> _movieRepositoryMock;
        private readonly Mock<IGenreRepository> _genreRepositoryMock;
        private readonly MovieService _movieService;

        //***************************************************************************
        // Constructor sets up the mocks and initializes the MovieService for testing.
        //***************************************************************************
        public MovieServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _movieRepositoryMock =
                new Mock<IMovieRepository>();

            _genreRepositoryMock =
                new Mock<IGenreRepository>();

            _unitOfWorkMock
                .Setup(u => u.Movies)
                .Returns(_movieRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(u => u.Genres)
                .Returns(_genreRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _movieService = new MovieService(
                _unitOfWorkMock.Object,
                NullLogger<MovieService>.Instance);
        }

        //***************************************************************************
        // Test CreateAsync with an invalid genre should throw GenreNotFoundException
        //***************************************************************************
        [Fact]
        public async Task CreateAsync_InvalidGenre_ThrowsException()
        {
            // Arrange
            var dto = new MovieCreateDto
            {
                Title = "Test Movie",
                Year = 2025,
                Duration = 120,
                GenreId = 999
            };

            _genreRepositoryMock
                .Setup(r => r.GetAsync(dto.GenreId))
                .ReturnsAsync((Genre?)null);

            // Act & Assert
            var exception =
                await Assert.ThrowsAsync<GenreNotFoundException>(
                    () => _movieService.CreateAsync(dto));

            Assert.Equal(999, exception.GenreId);

            _movieRepositoryMock.Verify(
                r => r.Add(It.IsAny<Movie>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                u => u.CompleteAsync(),
                Times.Never);
        }
    }
}
