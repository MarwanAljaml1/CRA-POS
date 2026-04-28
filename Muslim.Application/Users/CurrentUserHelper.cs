using D365Apis.Invoices;
using Muslim.Application.HelperServices;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;
using Muslim.Helpers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Muslim.Application.Users;

public class CurrentUserHelper : IAutoInjection, ICustomCurrentUser
{
    private static readonly object _sync = new();
    private static User? _currentUser;
    private static IEnumerable<string> _permissions = Array.Empty<string>();

    private static readonly string _sharedUserContextFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "CRA-POS", "shared-user-context.enc");

    private static readonly IReadOnlyList<byte[]> _encryptionKeys = GetEncryptionKeys();
    private static byte[] PrimaryEncryptionKey => _encryptionKeys[0];

    public static void SetCurrentUser(User? user, IEnumerable<string>? permissions = null)
    {
        lock (_sync)
        {
            _currentUser = user;
            _permissions = permissions ?? Array.Empty<string>();

            SaveSharedUserContext();
        }
    }

    public static void Clear()
    {
        lock (_sync)
        {
            _currentUser = null;
            _permissions = Array.Empty<string>();
            SaveSharedUserContext();
        }
    }

    public string DeviceId
    {
        get
        {
            return WindowsDeviceIdService.GetDeviceId();
        }
    }
    public int UserId
    {
        get
        {
            return _currentUser?.Id ?? 0;
        }
    }


    public string BusinessUserId
    {
        get
        {
            return _currentUser?.BusinessUserId ?? "";
        }
    }
    public string UserType
    {
        get
        {
            return _currentUser?.UserType.ToString() ?? "-1";
        }
    }
    public IEnumerable<string> Permissions
    {
        get
        {
            return _permissions;
        }
    }

    public string UserName
    {
        get
        {
            return _currentUser?.Name ?? string.Empty;
        }
    }

    public string Email
    {
        get
        {
            return _currentUser?.Email ?? string.Empty;
        }
    }
    public string Phone
    {
        get
        {
            return string.Empty;
        }
    }

    public string DeviceToken
    {
        get
        {
            return string.Empty;
        }
    }

    public string RemoteIpAddress => string.Empty;

    public bool IsApproved
    {
        get
        {
            IUsersApiService d365Api = null!;
            d365Api = d365Api.Inject()!;

            var isVerified = d365Api.CheckApproval(new D365CheckApproval
            {
                Email = Email,
                DeviceId = DeviceId
            }).Result;

            return isVerified;
        }
    }

    public bool IsUserHasPermission(string permission)
    {
        return Permissions.Contains(permission);
    }

    /// <summary>
    /// Refreshes the current user context from the shared file.
    /// This is useful for background services that need to sync with the desktop app's user context.
    /// </summary>

    public static void RefreshFromSharedContext()
    {
        lock (_sync)
        {
            LoadSharedUserContext();
        }
    }

    /// <summary>
    /// Gets the current user context information for debugging
    /// </summary>
    public static string GetCurrentUserInfo()
    {
        lock (_sync)
        {
            return $"User: {_currentUser?.Name} (ID: {_currentUser?.Id}), Email: {_currentUser?.Email}, Permissions: {string.Join(", ", _permissions)}";
        }
    }

    // Static constructor to load shared user context on startup
    static CurrentUserHelper()
    {
        LoadSharedUserContext();
    }

    private static void SaveSharedUserContext()
    {
        try
        {
            var directory = Path.GetDirectoryName(_sharedUserContextFile);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var userContext = new SharedUserContext
            {
                User = _currentUser,
                Permissions = _permissions?.ToList() ?? new List<string>(),
                LastUpdated = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(userContext, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            // Encrypt the JSON data before saving
            var encryptedData = EncryptString(json);
            if (encryptedData.Length == 0)
            {
                ELog.Log("Skipped saving shared user context because encryption output was empty.");
                return;
            }

            var tempFile = _sharedUserContextFile + ".tmp";
            try
            {
                File.WriteAllBytes(tempFile, encryptedData);
                File.Move(tempFile, _sharedUserContextFile, true);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }

            ELog.Log($"Saved shared user context to: {_sharedUserContextFile} ");
        }
        catch (Exception ex)
        {
            ELog.Log($"Error saving shared user context: {ex.Message}");
        }
    }

    private static void LoadSharedUserContext()
    {
        try
        {
            if (!File.Exists(_sharedUserContextFile))
            {
                ELog.Log($"Shared user context file not found: {_sharedUserContextFile}");
                return;
            }

            var encryptedData = File.ReadAllBytes(_sharedUserContextFile);
            if (encryptedData.Length <= 16)
            {
                ELog.Log("Shared user context file is too small to contain encrypted data. Deleting the corrupted file.");
                try
                {
                    File.Delete(_sharedUserContextFile);
                }
                catch (Exception cleanupEx)
                {
                    ELog.Log($"Failed to delete corrupted shared user context file: {cleanupEx.Message}");
                }
                return;
            }

            if (!TryDecryptString(encryptedData, out var json, out var usedLegacyKey))
            {
                ELog.Log("Failed to decrypt shared user context");
                return;
            }


            var userContext = JsonSerializer.Deserialize<SharedUserContext>(json);

            if (userContext != null && userContext.User != null)
            {
                // Only load if the context is recent (within 24 hours)
                if (userContext.LastUpdated > DateTime.UtcNow.AddHours(-24))
                {
                    _currentUser = userContext.User;
                    _permissions = userContext.Permissions ?? new List<string>();
                    if (usedLegacyKey)
                    {
                        ELog.Log("Re-encrypted shared user context with current key.");
                        SaveSharedUserContext();
                    }
                    ELog.Log($"Loaded shared user context for user: {userContext.User.Name} (ID: {userContext.User.Id})");
                }
                else
                {
                    ELog.Log($"Shared user context expired. Last updated: {userContext.LastUpdated}");
                }
            }
            else
            {
                ELog.Log("Shared user context is null or user is null");
            }
        }
        catch (Exception ex)
        {
            ELog.Log($"Error loading shared user context: {ex.Message}");
        }
    }

    // Helper class for serialization
    private class SharedUserContext
    {
        public User? User { get; set; }
        public List<string>? Permissions { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Builds ordered list of encryption keys to support current and legacy formats.
    /// </summary>
    private static IReadOnlyList<byte[]> GetEncryptionKeys()
    {
        var keys = new List<byte[]>();

        void AddKey(byte[] key)
        {
            if (key.Length < 16)
            {
                return;
            }

            foreach (var existing in keys)
            {
                if (existing.AsSpan().SequenceEqual(key))
                {
                    return;
                }
            }

            keys.Add(key);
        }

        try
        {
            var deviceId = WindowsDeviceIdService.GetDeviceId();
            if (!string.IsNullOrWhiteSpace(deviceId))
            {
                var currentKey = SHA256.HashData(Encoding.UTF8.GetBytes(deviceId + "CRA-POS-Key"));
                AddKey(currentKey.Take(32).ToArray());
            }
        }
        catch (Exception ex)
        {
            ELog.Log($"Failed to derive encryption key from device id: {ex.Message}");
        }

        try
        {
            var legacySeed = Environment.MachineName + Environment.OSVersion + "CRA-POS-Key";
            var legacyKey = SHA256.HashData(Encoding.UTF8.GetBytes(legacySeed));
            AddKey(legacyKey.Take(32).ToArray());
        }
        catch (Exception ex)
        {
            ELog.Log($"Failed to derive legacy encryption key: {ex.Message}");
        }

        var fallbackKey = SHA256.HashData(Encoding.UTF8.GetBytes("CRA-POS-DefaultKey")).Take(32).ToArray();
        AddKey(fallbackKey);

        if (keys.Count == 0)
        {
            keys.Add(fallbackKey);
        }

        return keys;
    }

    /// <summary>
    /// Encrypts a string using AES encryption
    /// </summary>
    private static byte[] EncryptString(string plainText)
    {
        try
        {
            if (PrimaryEncryptionKey.Length < 16)
            {
                return Array.Empty<byte>();
            }

            using var aes = Aes.Create();
            aes.Key = PrimaryEncryptionKey;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            using var msEncrypt = new MemoryStream();
            msEncrypt.Write(aes.IV, 0, aes.IV.Length);

            using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
            using (var swEncrypt = new StreamWriter(csEncrypt))
            {
                swEncrypt.Write(plainText);
            }

            return msEncrypt.ToArray();
        }
        catch
        {
            // Return empty array if encryption fails
            return Array.Empty<byte>();
        }
    }

    private static bool TryDecryptString(byte[] cipherText, out string plainText, out bool usedLegacyKey)
    {
        plainText = string.Empty;
        usedLegacyKey = false;

        if (cipherText.Length <= 16)
        {
            return false;
        }

        for (var index = 0; index < _encryptionKeys.Count; index++)
        {
            if (TryDecryptWithKey(cipherText, _encryptionKeys[index], out plainText))
            {
                usedLegacyKey = index > 0;
                return true;
            }
        }

        plainText = string.Empty;

        return false;
    }

    private static bool TryDecryptWithKey(byte[] cipherText, byte[] key, out string plainText)
    {
        plainText = string.Empty;
        if (cipherText.Length <= 16 || key.Length < 16)
        {
            return false;
        }


        try
        {
            using var aes = Aes.Create();
            aes.Key = key;

            var iv = new byte[16];
            Array.Copy(cipherText, 0, iv, 0, 16);
            aes.IV = iv;

            var encryptedData = new byte[cipherText.Length - 16];
            Array.Copy(cipherText, 16, encryptedData, 0, encryptedData.Length);

            using var decryptor = aes.CreateDecryptor();
            using var msDecrypt = new MemoryStream(encryptedData);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);

            plainText = srDecrypt.ReadToEnd();
            return !string.IsNullOrEmpty(plainText);
        }
        catch
        {
            return false;
        }
    }
}

public interface ICustomCurrentUser : ICurrentUser
{
    public string DeviceId { get; }
    public string BusinessUserId { get; }
    public bool IsApproved { get; }
}

