using Muslim.Domain.Encryption;
using Muslim.Domain.InvoiceLogs;

namespace Muslim.Domain.Invoices;


public class Invoice : Entity
{
    #region properties
    public string BusinessInvoiceId { get; set; }
    public string SalesId { get; set; }
    public string UserId { get; set; }
    public string Amount { get; set; }
    public bool Sync { get; set; }
    public Status Status { get; set; }
    public bool IsResendEnabled { get; set; }
    public ICollection<InvoiceLog> Log { get; set; }

    #endregion

    #region configuration
    internal class Configuration : ConfigureTable<Invoice>
    {
        protected override void ConfigureCustomizations()
        {

            #region table name and key
            Builder.ToTable("Invoices");
            #endregion


            #region relations
            Builder.HasMany(i => i.Log)
                   .WithOne(l => l.Invoice)
                   .HasForeignKey(l => l.InvoiceId)
                   .OnDelete(DeleteBehavior.Cascade);
            #endregion


            #region encryption
            Builder.Property(e => e.Amount).UseEncryptionAesSiv();
            Builder.Property(e => e.SalesId).UseEncryptionAesSiv();
            Builder.Property(e => e.UserId).UseEncryptionAesSiv();
            Builder.Property(e => e.BusinessInvoiceId).UseEncryptionAesSiv();

            #endregion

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
    #endregion
}

