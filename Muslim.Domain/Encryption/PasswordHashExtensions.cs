
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Muslim.Domain.Encryption;

public static class EfSha256Extensions
{
    public static PropertyBuilder<string> UseSha256Hash(this PropertyBuilder<string> property)
    {
        var converter = new ValueConverter<string, string>(
            toProvider => string.IsNullOrWhiteSpace(toProvider) ? string.Empty : toProvider.Sha256Hash(),
            fromProvider => fromProvider // بدون فك
        );
        return property.HasConversion(converter).HasMaxLength(64); // 32 bytes = 64 hex chars
    }
}
