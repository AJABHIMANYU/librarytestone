using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Infrastructure;
using ModernApiProject.Infrastructure.Repositories;
using Xunit;

namespace ModernApiProject.Infrastructure.Tests.Repositories
{
    /// <summary>
    /// Unit tests for the VideoRepository class, ensuring correct behavior of CRUD operations.
    /// </summary>
    public class VideoRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var video = new Video
                {
                    VideoID = "vid1",
                    Title = "Test Video",
                    Year = 2021,
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Test St"
                };

                await context.Videos.AddAsync(video);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var result = await repository.GetByIdAsync("vid1");

                Assert.NotNull(result);
                Assert.Equal("vid1", result.VideoID);
                Assert.Equal("Test Video", result.Title);
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var result = await repository.GetByIdAsync("nonexistent");

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAll()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var videos = new List<Video>
                {
                    new Video { VideoID = "vid1", Title = "Video 1", Year = 2020, State = "New", Avalability = "Available", DebyCost = 10.0m, LostCost = 50.0m, Address = "123 Test St" },
                    new Video { VideoID = "vid2", Title = "Video 2", Year = 2021, State = "Used", Avalability = "Available", DebyCost = 8.0m, LostCost = 40.0m, Address = "456 Test Ave" }
                };

                await context.Videos.AddRangeAsync(videos);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var result = await repository.GetAllAsync();

                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var result = await repository.GetAllAsync();

                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var video = new Video
                {
                    VideoID = "vid1",
                    Title = "New Video",
                    Year = 2022,
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 12.0m,
                    LostCost = 60.0m,
                    Address = "789 Test Blvd"
                };

                var repository = new VideoRepository(context);
                await repository.AddAsync(video);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var videoInDb = await context.Videos.FindAsync("vid1");

                Assert.NotNull(videoInDb);
                Assert.Equal("New Video", videoInDb.Title);
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var video = new Video
                {
                    VideoID = "vid1",
                    Title = "Old Title",
                    Year = 2020,
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Test St"
                };

                await context.Videos.AddAsync(video);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var videoToUpdate = await repository.GetByIdAsync("vid1");
                videoToUpdate.Title = "Updated Title";

                await repository.UpdateAsync(videoToUpdate);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var updatedVideo = await context.Videos.FindAsync("vid1");

                Assert.NotNull(updatedVideo);
                Assert.Equal("Updated Title", updatedVideo.Title);
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                var nonExistentVideo = new Video
                {
                    VideoID = "nonexistent",
                    Title = "Nonexistent Video",
                    Year = 2022,
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 15.0m,
                    LostCost = 70.0m,
                    Address = "999 Test Rd"
                };

                await repository.UpdateAsync(nonExistentVideo);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var videoInDb = await context.Videos.FindAsync("nonexistent");

                Assert.Null(videoInDb);
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var video = new Video
                {
                    VideoID = "vid1",
                    Title = "Video to Delete",
                    Year = 2020,
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Test St"
                };

                await context.Videos.AddAsync(video);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                await repository.DeleteAsync("vid1");
            }

            using (var context = new ApplicationDbContext(options))
            {
                var videoInDb = await context.Videos.FindAsync("vid1");

                Assert.Null(videoInDb);
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoExceptionThrown()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new VideoRepository(context);
                await repository.DeleteAsync("nonexistent");
            }

            // No assertion needed as we are testing that no exception is thrown
        }
    }
}
