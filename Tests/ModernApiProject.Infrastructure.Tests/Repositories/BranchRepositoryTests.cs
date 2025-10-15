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
    /// Unit tests for the BranchRepository class, ensuring correct CRUD operations using an in-memory SQLite database.
    /// </summary>
    public class BranchRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsBranch()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var branch = new Branch { Name = "Central", Address = "123 Main St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BranchRepository(context);
                var result = await repository.GetByIdAsync("Central");

                Assert.NotNull(result);
                Assert.Equal("Central", result.Name);
                Assert.Equal("123 Main St", result.Address);
                Assert.Equal(1234567890, result.Phone);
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
                var repository = new BranchRepository(context);
                var result = await repository.GetByIdAsync("NonExistent");

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllBranches()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var branches = new List<Branch>
                {
                    new Branch { Name = "Central", Address = "123 Main St", Phone = 1234567890 },
                    new Branch { Name = "East", Address = "456 East St", Phone = 9876543210 }
                };

                await context.Branches.AddRangeAsync(branches);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BranchRepository(context);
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
                var repository = new BranchRepository(context);
                var result = await repository.GetAllAsync();

                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task AddAsync_ValidBranch_PersistsSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var repository = new BranchRepository(context);
                var branch = new Branch { Name = "West", Address = "789 West St", Phone = 1122334455 };

                await repository.AddAsync(branch);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var branch = await context.Branches.FindAsync("West");

                Assert.NotNull(branch);
                Assert.Equal("West", branch.Name);
                Assert.Equal("789 West St", branch.Address);
                Assert.Equal(1122334455, branch.Phone);
            }
        }

        [Fact]
        public async Task UpdateAsync_ExistingBranch_UpdatesSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var branch = new Branch { Name = "North", Address = "101 North St", Phone = 5566778899 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BranchRepository(context);
                var branch = await repository.GetByIdAsync("North");

                branch.Address = "202 North St";
                branch.Phone = 9988776655;

                await repository.UpdateAsync(branch);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var branch = await context.Branches.FindAsync("North");

                Assert.NotNull(branch);
                Assert.Equal("202 North St", branch.Address);
                Assert.Equal(9988776655, branch.Phone);
            }
        }

        [Fact]
        public async Task UpdateAsync_NonExistentBranch_NoChangesMade()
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
                var repository = new BranchRepository(context);
                var branch = new Branch { Name = "NonExistent", Address = "404 Not Found", Phone = 0 };

                await repository.UpdateAsync(branch);

                var result = await context.Branches.FindAsync("NonExistent");
                Assert.Null(result);
            }
        }

        [Fact]
        public async Task DeleteAsync_ExistingBranch_RemovesSuccessfully()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var branch = new Branch { Name = "South", Address = "303 South St", Phone = 1231231234 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new BranchRepository(context);
                await repository.DeleteAsync("South");
            }

            using (var context = new ApplicationDbContext(options))
            {
                var branch = await context.Branches.FindAsync("South");
                Assert.Null(branch);
            }
        }

        [Fact]
        public async Task DeleteAsync_NonExistentBranch_NoChangesMade()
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
                var repository = new BranchRepository(context);
                await repository.DeleteAsync("NonExistent");

                var branches = await context.Branches.ToListAsync();
                Assert.Empty(branches);
            }
        }
    }
}
