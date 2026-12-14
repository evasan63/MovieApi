using Microsoft.Extensions.Logging.Abstractions;
using MockQueryable.Moq;
using Moq;
using Xunit;

using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;

namespace MovieService.Tests
{
    public class ActorServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IActorRepository> _actorRepositoryMock;
        private readonly ActorService _actorService;

        //***************************************************************************
        // Constructor sets up the mocks and initializes the ActorService for testing.
        //***************************************************************************
        public ActorServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _actorRepositoryMock =
                new Mock<IActorRepository>();

            _unitOfWorkMock
                .Setup(u => u.Actors)
                .Returns(_actorRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _actorService = new ActorService(
                _unitOfWorkMock.Object,
                NullLogger<ActorService>.Instance);
        }

        //***************************************************************************
        // Test GetAsync with an existing actor should return the correct ActorDto
        //***************************************************************************
        [Fact]
        public async Task GetAsync_ExistingActor_ReturnsActorDto()
        {
            // Arrange
            var actors = new List<Actor>
            {
                new Actor
                {
                    Id = 1,
                    Name = "Harrison Ford",
                    BirthYear = 1942
                }
            };

            var mockDbSet = actors.BuildMockDbSet();

            _actorRepositoryMock
                .Setup(r => r.Query())
                .Returns(mockDbSet.Object);

            // Act
            var result = await _actorService.GetAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Harrison Ford", result.Name);
            Assert.Equal(1942, result.BirthYear);
        }

        //***************************************************************************
        // Test GetAsync with a non-existing actor should throw ActorNotFoundException
        //***************************************************************************
        [Fact]
        public async Task GetAsync_NonExistingActor_ThrowsException()
        {
            // Arrange
            var actors = new List<Actor>();

            var mockDbSet = actors.BuildMockDbSet();

            _actorRepositoryMock
                .Setup(r => r.Query())
                .Returns(mockDbSet.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ActorNotFoundException>(
                () => _actorService.GetAsync(999));
        }

        //***************************************************************************
        // Test CreateAsync with valid input should create a new actor and
        // return the ActorDto
        //***************************************************************************
        [Fact]
        public async Task CreateAsync_ValidActor_ReturnsActorDto()
        {
            // Arrange
            var dto = new ActorCreateDto
            {
                Name = "Tom Hanks",
                BirthYear = 1956
            };

            _actorRepositoryMock
                .Setup(r => r.Add(It.IsAny<Actor>()))
                .Callback<Actor>(actor => actor.Id = 10);

            // Act
            var result = await _actorService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("Tom Hanks", result.Name);
            Assert.Equal(1956, result.BirthYear);

            _actorRepositoryMock.Verify(
                r => r.Add(It.Is<Actor>(a =>
                    a.Name == dto.Name &&
                    a.BirthYear == dto.BirthYear)),
                Times.Once);

            _unitOfWorkMock.Verify(
                u => u.CompleteAsync(),
                Times.Once);
        }
    }
}
