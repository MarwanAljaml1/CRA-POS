using Muslim.ConfigureTable;

namespace Muslim.Data.EFCore.Sqlite;

public class SqliteDbContext(DbContextOptions<SqliteDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        try
        {
            DatabaseInitializer.CreateMigration(modelBuilder);
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            throw;
        }

    }
}
