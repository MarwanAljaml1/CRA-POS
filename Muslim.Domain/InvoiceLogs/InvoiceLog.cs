using Muslim.Domain.Encryption;
using Muslim.Domain.Invoices;

namespace Muslim.Domain.InvoiceLogs;


public class InvoiceLog : Entity
{
    #region properties
    public bool IsSuccess { get; set; }
    public string Message { get; set; }

    public int InvoiceId { get; set; }

    public Invoice Invoice { get; set; }

    #endregion


    #region configuration
    internal class Configuration : ConfigureTable<InvoiceLog>
    {
        protected override void ConfigureCustomizations()
        {
            #region table name
            Builder.ToTable("InvoiceLogs");
            #endregion

            #region encryption
            Builder.Property(e => e.Message).UseEncryptionAesSiv();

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

