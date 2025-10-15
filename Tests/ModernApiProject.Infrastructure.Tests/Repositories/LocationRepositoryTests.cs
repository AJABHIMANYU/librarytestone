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
    /// Unit tests for the LocationRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class LocationRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsCorrectEntity()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var location = new Location { Address = "123 Main St" };
                    await context.Locations.AddAsync(location);
                    await context.SaveChangesAsync();

                    var repository = new LocationRepository(context);

                    var result = await repository.GetByIdAsync("123 Main St");

                    Assert.NotNull(result);
                    Assert.Equal("123 Main St", result.Address);
                }
            }
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new LocationRepository(context);

                    var result = await repository.GetByIdAsync("NonExistent");

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAll()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var locations = new List<Location>
                    {
                        new Location { Address = "123 Main St" },
                        new Location { Address = "456 Elm St" }
                    };

                    await context.Locations.AddRangeAsync(locations);
                    await context.SaveChangesAsync();

                    var repository = new LocationRepository(context);

                    var result = await repository.GetAllAsync();

                    Assert.Equal(2, result.Count());
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyCollection()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new LocationRepository(context);

                    var result = await repository.GetAllAsync();

                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public async Task AddAsync_ValidEntity_PersistsSuccessfully()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new LocationRepository(context);

                    var location = new Location { Address = "789 Pine St" };
                    await repository.AddAsync(location);

                    var result = await context.Locations.FindAsync("789 Pine St");

                    Assert.NotNull(result);
                    Assert.Equal("789 Pine St", result.Address);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingEntity_ChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var location = new Location { Address = "101 Maple St" };
                    await context.Locations.AddAsync(location);
                    await context.SaveChangesAsync();

                    var repository = new LocationRepository(context);

                    location.Address = "101 Updated Maple St";
                    await repository.UpdateAsync(location);

                    var result = await context.Locations.FindAsync("101 Updated Maple St");

                    Assert.NotNull(result);
                    Assert.Equal("101 Updated Maple St", result.Address);
                }
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentEntity_NoChangesPersist()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new LocationRepository(context);

                    var location = new Location { Address = "NonExistent" };
                    await repository.UpdateAsync(location);

                    var result = await context.Locations.FindAsync("NonExistent");

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingEntity_RemovedFromDatabase()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var location = new Location { Address = "202 Birch St" };
                    await context.Locations.AddAsync(location);
                    await context.SaveChangesAsync();

                    var repository = new LocationRepository(context);

                    await repository.DeleteAsync("202 Birch St");

                    var result = await context.Locations.FindAsync("202 Birch St");

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentEntity_NoExceptionThrown()
        {
            using (var connection = new SqliteConnection("DataSource=:memory:"))
            {
                await connection.OpenAsync();

                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlite(connection)
                    .Options;

                using (var context = new ApplicationDbContext(options))
                {
                    await context.Database.EnsureCreatedAsync();

                    var repository = new LocationRepository(context);

                    await repository.DeleteAsync("NonExistent");

                    // No exception should be thrown, and the test should pass
                }
            }
        }
    }
}
