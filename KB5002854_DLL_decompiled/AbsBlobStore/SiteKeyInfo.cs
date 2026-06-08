using System;
using System.Globalization;

namespace AbsBlobStore;

public class SiteKeyInfo : IEquatable<SiteKeyInfo>
{
	internal TenantKeyInfo TenantKeyInfo { get; private set; }

	public Uri CustomerPrimaryKeyUri => TenantKeyInfo.CustomerPrimaryKeyUri;

	public Uri CustomerSecondaryKeyUri => TenantKeyInfo.CustomerSecondaryKeyUri;

	public TenantKeyData EncryptedTenantKeyPrimary => TenantKeyInfo.EncryptedTenantKeyPrimary;

	public TenantKeyData EncryptedTenantKeySecondary => TenantKeyInfo.EncryptedTenantKeySecondary;

	public Guid TenantKeyId => TenantKeyInfo.KeyId;

	public string SiteKeyId { get; private set; }

	public SiteKeyData EncryptedSiteKey { get; private set; }

	internal static SiteKeyInfo CreateSiteKeyInfo(Guid requestId, string siteId, TenantKeyInfo tenantKeyInfo, string siteKeyId)
	{
		TenantKeyOperationResult result = TenantKeyCache.GetDecryptedTenantKeyAsync(requestId, siteId, tenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		if (result.Output == null || !result.IsSuccess)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not decrypt current tenant key using TenantKeyInfo [TenantKeyId={0}]", new object[1] { tenantKeyInfo.KeyId }));
		}
		TenantKeyData output = result.Output;
		SiteKeyData input = new SiteKeyData(siteKeyId, new DecryptionInfo());
		SiteKeyData encryptedSiteKey = output.Encrypt(input);
		Uri customerPrimaryKeyUri = tenantKeyInfo.CustomerPrimaryKeyUri;
		Uri customerSecondaryKeyUri = tenantKeyInfo.CustomerSecondaryKeyUri;
		TenantKeyData encryptedTenantKeyPrimary = tenantKeyInfo.EncryptedTenantKeyPrimary;
		TenantKeyData encryptedTenantKeySecondary = tenantKeyInfo.EncryptedTenantKeySecondary;
		RecoveryKeyInfo recoveryKeyInfo = tenantKeyInfo.RecoveryKeyInfo;
		RecoveredTenantKeyInfo recoveredTenantKeyInfo = tenantKeyInfo.RecoveredTenantKeyInfo;
		return new SiteKeyInfo(customerPrimaryKeyUri, customerSecondaryKeyUri, encryptedTenantKeyPrimary, encryptedTenantKeySecondary, recoveryKeyInfo, encryptedSiteKey, recoveredTenantKeyInfo);
	}

	internal SiteKeyInfo(Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, TenantKeyData encryptedTenantKeyPrimary, TenantKeyData encryptedTenantKeySecondary, RecoveryKeyInfo recoveryKeyInfo, SiteKeyData encryptedSiteKey, RecoveredTenantKeyInfo recoveredOldTenantKeyInfo)
	{
		if (string.IsNullOrWhiteSpace(encryptedSiteKey.KeyId))
		{
			throw new ArgumentNullException("encryptedSiteKey.KeyId");
		}
		SiteKeyId = encryptedSiteKey.KeyId;
		if (encryptedSiteKey == null || string.IsNullOrWhiteSpace(encryptedSiteKey.KeyId) || encryptedSiteKey.KeyValue == null)
		{
			throw new ArgumentException("encryptedSiteKey");
		}
		TenantKeyInfo = new TenantKeyInfo(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, encryptedTenantKeyPrimary, encryptedTenantKeySecondary, recoveryKeyInfo, recoveredOldTenantKeyInfo);
		EncryptedSiteKey = encryptedSiteKey;
	}

	internal void UpdateTenantKey(TenantKeyData oldTenantKey, TenantKeyData newTenantKey, TenantKeyInfo newTenantKeyInfo)
	{
		SiteKeyData input = oldTenantKey.Decrypt(EncryptedSiteKey);
		SiteKeyData encryptedSiteKey = newTenantKey.Encrypt(input);
		TenantKeyInfo = newTenantKeyInfo;
		EncryptedSiteKey = encryptedSiteKey;
		Log.WriteTag(22614597u, Log.Tag.SiteKeyStore, Log.Level.Info, "Updated [SiteKeyId={0}] [OldTenantKeyId={1}] [NewTenantKeyId={2}]", SiteKeyId, oldTenantKey.KeyId, newTenantKey.KeyId);
	}

	public bool Equals(SiteKeyInfo other)
	{
		if (other != null && TenantKeyInfo.Equals(other.TenantKeyInfo) && SiteKeyId == other.SiteKeyId)
		{
			return EncryptedSiteKey.Equals(other.EncryptedSiteKey);
		}
		return false;
	}

	public string ForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} [EncryptedSiteKeyId={1}]", new object[2]
		{
			TenantKeyInfo.ForLog(),
			SiteKeyId
		});
	}
}
