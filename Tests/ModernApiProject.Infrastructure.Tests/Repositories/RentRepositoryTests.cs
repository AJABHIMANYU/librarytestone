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
    /// Unit tests for the RentRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class RentRepositoryTests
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

                var card = new Card { CardID = 1, Status = "Active", Fines = 0 };
                await context.Cards.AddAsync(card);
                await context.SaveChangesAsync();

                var rent = new Rent { RentID = 1, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) };
                await context.Rents.AddAsync(rent);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new RentRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal(1, result.RentID);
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
                var repository = new RentRepository(context);
                var result = await repository.GetByIdAsync(999);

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

                var card = new Card { CardID = 1, Status = "Active", Fines = 0 };
                await context.Cards.AddAsync(card);
                await context.SaveChangesAsync();

                var rents = new List<Rent>
                {
                    new Rent { RentID = 1, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) },
                    new Rent { RentID = 2, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) }
                };
                await context.Rents.AddRangeAsync(rents);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new RentRepository(context);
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
                var repository = new RentRepository(context);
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

                var card = new Card { CardID = 1, Status = "Active", Fines = 0 };
                await context.Cards.AddAsync(card);
                await context.SaveChangesAsync();

                var rent = new Rent { RentID = 1, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) };
                var repository = new RentRepository(context);
                await repository.AddAsync(rent);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var rent = await context.Rents.FindAsync(1);
                Assert.NotNull(rent);
                Assert.Equal(1, rent.RentID);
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

                var card = new Card { CardID = 1, Status = "Active", Fines = 0 };
                await context.Cards.AddAsync(card);
                await context.SaveChangesAsync();

                var rent = new Rent { RentID = 1, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) };
                await context.Rents.AddAsync(rent);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new RentRepository(context);
                var rent = await repository.GetByIdAsync(1);
                rent.ReturnDate = DateTime.Now.AddDays(10);
                await repository.UpdateAsync(rent);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var rent = await context.Rents.FindAsync(1);
                Assert.NotNull(rent);
                Assert.Equal(DateTime.Now.AddDays(10).Date, rent.ReturnDate.Date);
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

                var card = new Card { CardID = 1, Status = "Active", Fines = 0 };
                await context.Cards.AddAsync(card);
                await context.SaveChangesAsync();

                var rent = new Rent { RentID = 1, CardID = 1, AppropriationDate = DateTime.Now, ReturnDate = DateTime.Now.AddDays(7) };
                await context.Rents.AddAsync(rent);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new RentRepository(context);
                await repository.DeleteAsync(1);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var rent = await context.Rents.FindAsync(1);
                Assert.Null(rent);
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
                var repository = new RentRepository(context);
                await repository.DeleteAsync(999);
            }

            // No exception should be thrown, and the test should pass.
        }
    }
}
