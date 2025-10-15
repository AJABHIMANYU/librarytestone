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
    /// Unit tests for the BookRepository class, ensuring correct behavior of CRUD operations.
    /// </summary>
    public class BookRepositoryTests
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

                var book = new Book
                {
                    BookID = "1",
                    ISBN = "1234567890",
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Library St"
                };

                await context.Books.AddAsync(book);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                var result = await repository.GetByIdAsync("1");

                Assert.NotNull(result);
                Assert.Equal("1", result.BookID);
                Assert.Equal("1234567890", result.ISBN);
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
                var repository = new BookRepository(context);
                var result = await repository.GetByIdAsync("999");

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

                var books = new List<Book>
                {
                    new Book { BookID = "1", ISBN = "1234567890", State = "New", Avalability = "Available", DebyCost = 10.0m, LostCost = 50.0m, Address = "123 Library St" },
                    new Book { BookID = "2", ISBN = "0987654321", State = "Used", Avalability = "Checked Out", DebyCost = 5.0m, LostCost = 25.0m, Address = "456 Library Ave" }
                };

                await context.Books.AddRangeAsync(books);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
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
                var repository = new BookRepository(context);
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

                var book = new Book
                {
                    BookID = "1",
                    ISBN = "1234567890",
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Library St"
                };

                var repository = new BookRepository(context);
                await repository.AddAsync(book);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                var result = await repository.GetByIdAsync("1");

                Assert.NotNull(result);
                Assert.Equal("1", result.BookID);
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

                var book = new Book
                {
                    BookID = "1",
                    ISBN = "1234567890",
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Library St"
                };

                await context.Books.AddAsync(book);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                var bookToUpdate = await repository.GetByIdAsync("1");
                bookToUpdate.State = "Used";

                await repository.UpdateAsync(bookToUpdate);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                var result = await repository.GetByIdAsync("1");

                Assert.NotNull(result);
                Assert.Equal("Used", result.State);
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

                var book = new Book
                {
                    BookID = "1",
                    ISBN = "1234567890",
                    State = "New",
                    Avalability = "Available",
                    DebyCost = 10.0m,
                    LostCost = 50.0m,
                    Address = "123 Library St"
                };

                await context.Books.AddAsync(book);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                await repository.DeleteAsync("1");
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BookRepository(context);
                var result = await repository.GetByIdAsync("1");

                Assert.Null(result);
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
                var repository = new BookRepository(context);
                await repository.DeleteAsync("999");

                // No exception should be thrown, and the test should pass
            }
        }
    }
}
