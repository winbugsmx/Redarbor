using Dapper;
using Inventory.Domain.Categories;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Write
{
    public class CategoryWriteRepository : ICategoryWriteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public CategoryWriteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<Guid> CreateAsync(Category category, CancellationToken cancellationToken = default)
        {
            const string sql = @"INSERT INTO Categories (Id, Name, Description, IsActive, CreatedAtUtc, UpdatedAtUtc) 
                                VALUES (@Id, @Name, @Description, @IsActive, @CreatedAtUtc, @UpdatedAtUtc)";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                category.Id,
                category.Name,
                category.Description,
                category.IsActive,
                category.CreatedAtUtc,
                category.UpdatedAtUtc
            });
            return category.Id;
        }
        public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
        {
            const string sql = @"UPDATE Categories 
                                SET Name = @Name, Description = @Description, IsActive = @IsActive, UpdatedAtUtc = @UpdatedAtUtc 
                                WHERE Id = @Id";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                category.Id,
                category.Name,
                category.Description,
                category.IsActive,
                category.UpdatedAtUtc
            });
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            const string sql = "DELETE FROM Categories WHERE Id = @Id";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}





