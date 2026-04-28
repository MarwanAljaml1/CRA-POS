using Muslim.Domain.Encryption;

namespace Muslim.Domain.Users;

public class User : Entity
{
    #region properties
    public string BusinessUserId { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string DeviceId { get; set; }
    public string Name { get; set; }
    public ApprovalStatus Status { get; set; }
    public UserType UserType { get; set; }

    #endregion

    #region configuration
    [Context("SqliteDbContext")]
    internal class Configuration : ConfigureTable<User>
    {
        protected override void ConfigureCustomizations()
        {

            #region table name
            Builder.ToTable("Users");
            #endregion

            #region encryption
            Builder.Property(e => e.Email)
                .UseEncryptionAesSiv();
            Builder.Property(e => e.Password).UseSha256Hash();
            Builder.Property(e => e.DeviceId).UseEncryptionAesSiv();
            Builder.Property(e => e.Name).UseEncryptionAesSiv();
            Builder.Property(e => e.BusinessUserId).UseEncryptionAesSiv();

            #endregion

            #region constraints
            Builder.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");
            #endregion
        }
    }

    #endregion
}
