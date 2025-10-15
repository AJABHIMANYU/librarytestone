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
    /// Tests for the EmployeeRepository class, ensuring correct CRUD operations.
    /// </summary>
    public class EmployeeRepositoryTests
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

                var branch = new Branch { Name = "Main Branch", Address = "123 Library St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                var employee = new Employee
                {
                    EmployeeID = 1,
                    Name = "John Doe",
                    EmployeeAddress = "456 Elm St",
                    Phone = 9876543210,
                    Password = "password",
                    UserName = "johndoe",
                    Paycheck = 50000,
                    BranchName = branch.Name,
                    CardNumber = 1234
                };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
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
                var repository = new EmployeeRepository(context);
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

                var branch = new Branch { Name = "Main Branch", Address = "123 Library St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                var employees = new List<Employee>
                {
                    new Employee
                    {
                        EmployeeID = 1,
                        Name = "John Doe",
                        EmployeeAddress = "456 Elm St",
                        Phone = 9876543210,
                        Password = "password",
                        UserName = "johndoe",
                        Paycheck = 50000,
                        BranchName = branch.Name,
                        CardNumber = 1234
                    },
                    new Employee
                    {
                        EmployeeID = 2,
                        Name = "Jane Smith",
                        EmployeeAddress = "789 Maple Ave",
                        Phone = 1231231234,
                        Password = "password123",
                        UserName = "janesmith",
                        Paycheck = 55000,
                        BranchName = branch.Name,
                        CardNumber = 5678
                    }
                };
                await context.Employees.AddRangeAsync(employees);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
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
                var repository = new EmployeeRepository(context);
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

                var branch = new Branch { Name = "Main Branch", Address = "123 Library St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                var employee = new Employee
                {
                    EmployeeID = 1,
                    Name = "John Doe",
                    EmployeeAddress = "456 Elm St",
                    Phone = 9876543210,
                    Password = "password",
                    UserName = "johndoe",
                    Paycheck = 50000,
                    BranchName = branch.Name,
                    CardNumber = 1234
                };

                var repository = new EmployeeRepository(context);
                await repository.AddAsync(employee);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
                var result = await repository.GetByIdAsync(1);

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

                var branch = new Branch { Name = "Main Branch", Address = "123 Library St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                var employee = new Employee
                {
                    EmployeeID = 1,
                    Name = "John Doe",
                    EmployeeAddress = "456 Elm St",
                    Phone = 9876543210,
                    Password = "password",
                    UserName = "johndoe",
                    Paycheck = 50000,
                    BranchName = branch.Name,
                    CardNumber = 1234
                };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
                var employee = await repository.GetByIdAsync(1);
                employee.Name = "John Updated";
                await repository.UpdateAsync(employee);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.NotNull(result);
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

                var branch = new Branch { Name = "Main Branch", Address = "123 Library St", Phone = 1234567890 };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                var employee = new Employee
                {
                    EmployeeID = 1,
                    Name = "John Doe",
                    EmployeeAddress = "456 Elm St",
                    Phone = 9876543210,
                    Password = "password",
                    UserName = "johndoe",
                    Paycheck = 50000,
                    BranchName = branch.Name,
                    CardNumber = 1234
                };
                await context.Employees.AddAsync(employee);
                await context.SaveChangesAsync();
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
                await repository.DeleteAsync(1);
            }

            using (var context = new ApplicationDbContext(options))
            {
                var repository = new EmployeeRepository(context);
                var result = await repository.GetByIdAsync(1);

                Assert.Null(result);
            }
        }
    }
}
