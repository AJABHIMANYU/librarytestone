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
    /// Unit tests for the CardRepository class, ensuring correct CRUD operations using an in-memory SQLite database.
    /// </summary>
    public class CardRepositoryTests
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

                    var card = new Card { CardID = 1, Status = "Active", Fines = 0.0m };
                    await context.Cards.AddAsync(card);
                    await context.SaveChangesAsync();

                    var repository = new CardRepository(context);

                    var result = await repository.GetByIdAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal(1, result.CardID);
                    Assert.Equal("Active", result.Status);
                    Assert.Equal(0.0m, result.Fines);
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

                    var repository = new CardRepository(context);

                    var result = await repository.GetByIdAsync(999);

                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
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

                    var cards = new List<Card>
                    {
                        new Card { CardID = 1, Status = "Active", Fines = 0.0m },
                        new Card { CardID = 2, Status = "Inactive", Fines = 5.0m }
                    };

                    await context.Cards.AddRangeAsync(cards);
                    await context.SaveChangesAsync();

                    var repository = new CardRepository(context);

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

                    var repository = new CardRepository(context);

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

                    var repository = new CardRepository(context);

                    var card = new Card { CardID = 1, Status = "Active", Fines = 0.0m };
                    await repository.AddAsync(card);

                    var result = await context.Cards.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Active", result.Status);
                    Assert.Equal(0.0m, result.Fines);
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

                    var card = new Card { CardID = 1, Status = "Active", Fines = 0.0m };
                    await context.Cards.AddAsync(card);
                    await context.SaveChangesAsync();

                    var repository = new CardRepository(context);

                    card.Status = "Inactive";
                    card.Fines = 10.0m;
                    await repository.UpdateAsync(card);

                    var result = await context.Cards.FindAsync(1);

                    Assert.NotNull(result);
                    Assert.Equal("Inactive", result.Status);
                    Assert.Equal(10.0m, result.Fines);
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

                    var card = new Card { CardID = 1, Status = "Active", Fines = 0.0m };
                    await context.Cards.AddAsync(card);
                    await context.SaveChangesAsync();

                    var repository = new CardRepository(context);

                    await repository.DeleteAsync(1);

                    var result = await context.Cards.FindAsync(1);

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

                    var repository = new CardRepository(context);

                    var exception = await Record.ExceptionAsync(() => repository.DeleteAsync(999));

                    Assert.Null(exception);
                }
            }
        }
    }
}
