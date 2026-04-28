using Muslim.Domain.Encryption;

namespace Muslim.Domain.D365;

public class D365Info : Entity
{

    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string TenantId { get; set; }
    public string ResourceUrl { get; set; }
    public string AuthorityUrl { get; set; }
    public string GrantType { get; set; }
    internal class Configuration : ConfigureTable<D365Info>
    {
        protected override void ConfigureCustomizations()
        {
            Builder.Property(e => e.ClientId).UseEncryptionAesSiv();
            Builder.Property(e => e.ClientSecret).UseEncryptionAesSiv();
            Builder.Property(e => e.TenantId).UseEncryptionAesSiv();
            Builder.Property(e => e.ResourceUrl).UseEncryptionAesSiv();
            Builder.Property(e => e.AuthorityUrl).UseEncryptionAesSiv();
            Builder.Property(e => e.GrantType).UseEncryptionAesSiv();


            #region ignore

            Builder.Ignore(e => e.IsDeleted);
            Builder.Ignore(e => e.DeletedBy);
            Builder.Ignore(e => e.DeletedDate);

            Builder.Ignore(e => e.UpdateBy);
            Builder.Ignore(e => e.UpdateDate);

            Builder.Ignore(e => e.CreatedBy);

            #endregion

            #region query filter

            Builder.HasQueryFilter(null);
            #endregion


        }
    }
}

