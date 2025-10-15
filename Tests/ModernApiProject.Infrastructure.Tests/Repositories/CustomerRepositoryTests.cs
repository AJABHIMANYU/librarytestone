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
    /// Unit tests for the CustomerRepository class, ensuring correct behavior of CRUD operations.
    /// </summary>
    public class CustomerRepositoryTests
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

                var customer = new Customer
                {
                    CustomerID = 1,
                    Name = "John Doe",
                    CustomerAddress = "123 Main St",
                    Phone = 1234567890,
                    Password = "password",
                    UserName = "johndoe",
                    DateSignUp = DateTime.UtcNow,
                    CardNumber = 1
                };

                await context.Customers.AddAsync(customer);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new CustomerRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
                Assert.Equal("John Doe", result.Name);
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
                var repository = new CustomerRepository(context);
                var result = await repository.GetByIdAsync(999);

                Assert.Null(result);
            }
        }

        [Fact]
        public async Task GetAllAsync_MultipleEntities_ReturnsAllEntities()
        {
            using var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                await context.Database.EnsureCreatedAsync();

                var customers = new List<Customer>
                {
                    new Customer { CustomerID = 1, Name = "John Doe", CustomerAddress = "123 Main St", Phone = 1234567890, Password = "password", UserName = "johndoe", DateSignUp = DateTime.UtcNow, CardNumber = 1 },
                    new Customer { CustomerID = 2, Name = "Jane Smith", CustomerAddress = "456 Elm St", Phone = 9876543210, Password = "password123", UserName = "janesmith", DateSignUp = DateTime.UtcNow, CardNumber = 2 }
                };

                await context.Customers.AddRangeAsync(customers);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new CustomerRepository(context);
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
                var repository = new CustomerRepository(context);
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
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new CustomerRepository(context);

                var customer = new Customer
                {
                    CustomerID = 1,
                    Name = "John Doe",
                    CustomerAddress = "123 Main St",
                    Phone = 1234567890,
                    Password = "password",
                    UserName = "johndoe",
                    DateSignUp = DateTime.UtcNow,
                    CardNumber = 1
                };

                await repository.AddAsync(customer);

                var result = await context.Customers.FindAsync(1);
                Assert.NotNull(result);
                Assert.Equal("John Doe", result.Name);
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

                var customer = new Customer
                {
                    CustomerID = 1,
                    Name = "John Doe",
                    CustomerAddress = "123 Main St",
                    Phone = 1234567890,
                    Password = "password",
                    UserName = "johndoe",
                    DateSignUp = DateTime.UtcNow,
                    CardNumber = 1
                };

                await context.Customers.AddAsync(customer);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new CustomerRepository(context);

                var customer = await repository.GetByIdAsync(1);
                customer.Name = "John Updated";

                await repository.UpdateAsync(customer);

                var result = await context.Customers.FindAsync(1);
                Assert.Equal("John Updated", result.Name);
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

                var customer = new Customer
                {
                    CustomerID = 1,
                    Name = "John Doe",
                    CustomerAddress = "123 Main St",
                    Phone = 1234567890,
                    Password = "password",
                    UserName = "johndoe",
                    DateSignUp = DateTime.UtcNow,
                    CardNumber = 1
                };

                await context.Customers.AddAsync(customer);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new CustomerRepository(context);

                await repository.DeleteAsync(1);

                var result = await context.Customers.FindAsync(1);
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
                var repository = new CustomerRepository(context);

                var exception = await Record.ExceptionAsync(() => repository.DeleteAsync(999));

                Assert.Null(exception);
            }
        }
    }
}
