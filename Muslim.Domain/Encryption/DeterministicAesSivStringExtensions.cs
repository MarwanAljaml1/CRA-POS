using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Miscreant; // dotnet add package Miscreant
using System.Text;

namespace Muslim.Domain.Encryption;

public static class DeterministicAesSivStringExtensions
{

    private static readonly byte[] _sivKey = Convert.FromBase64String(
    "9L3DhM4BSoQ1U4b9SfRUNoozIcEyL+/qZi006ijUqKDIJY9V80edg4xGG0eGdg9h22p6j1jrfGFm1zsGXWpViw==");


    public static PropertyBuilder<string?> UseEncryptionAesSiv(this PropertyBuilder<string?> property)
    {
        var entityName = property.Metadata.DeclaringEntityType?.Name ?? "UnknownEntity";
        var propertyName = property.Metadata.Name ?? "UnknownProperty";
        var aadEntity = Encoding.UTF8.GetBytes(entityName);
        var aadProperty = Encoding.UTF8.GetBytes(propertyName);

        var converter = new ValueConverter<string?, string?>(
            v => v == null ? null : EncryptDeterministic(v, aadEntity, aadProperty),
            v => v == null ? null : DecryptDeterministic(v, aadEntity, aadProperty));

        var comparer = new ValueComparer<string?>(
            (l, r) => string.Equals(l, r, StringComparison.Ordinal),
            v => v == null ? 0 : StringComparer.Ordinal.GetHashCode(v),
            v => v);

        property.HasConversion(converter);
        property.Metadata.SetValueConverter(converter);
        property.Metadata.SetValueComparer(comparer);
        return property;
    }

    private static string EncryptDeterministic(string plaintext, params byte[][] aad)
    {
        var pt = Encoding.UTF8.GetBytes(plaintext);
        using var aead = AesSiv.CreateAesCmacSiv(_sivKey);
        var ct = aead.Seal(pt, aad);
        Array.Clear(pt, 0, pt.Length);
        return Convert.ToBase64String(ct);
    }

    private static string DecryptDeterministic(string base64, params byte[][] aad)
    {
        var ct = Convert.FromBase64String(base64);
        using var aead = AesSiv.CreateAesCmacSiv(_sivKey);
        var pt = aead.Open(ct, aad);
        var s = Encoding.UTF8.GetString(pt);
        Array.Clear(pt, 0, pt.Length);
        Array.Clear(ct, 0, ct.Length);
        return s;
    }
}
