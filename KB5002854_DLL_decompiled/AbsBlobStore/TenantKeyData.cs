using System;
using System.Globalization;

namespace AbsBlobStore;

public class TenantKeyData : IEquatable<TenantKeyData>
{
	public string KeyIdString => KeyId.ToString("D", CultureInfo.InvariantCulture);

	public Guid KeyId { get; private set; }

	public DecryptionInfo KeyValue { get; private set; }

	public TenantKeyData(Guid keyId, DecryptionInfo decryptionInfo)
	{
		if (keyId == Guid.Empty)
		{
			throw new ArgumentNullException("keyId");
		}
		if (decryptionInfo == null || decryptionInfo.KEY == null || decryptionInfo.IV == null)
		{
			throw new ArgumentNullException("decryptionInfo");
		}
		KeyId = keyId;
		KeyValue = decryptionInfo;
	}

	internal SiteKeyData Decrypt(SiteKeyData encryptedInput)
	{
		return new SiteKeyData(encryptedInput.KeyId, new DecryptionInfo(Utils.GetDecryptedKey(encryptedInput.KeyValue.KEY, KeyValue), encryptedInput.KeyValue.IV));
	}

	internal SiteKeyData Encrypt(SiteKeyData input)
	{
		return new SiteKeyData(input.KeyId, new DecryptionInfo(Utils.GetEncryptedKey(input.KeyValue.KEY, KeyValue), input.KeyValue.IV));
	}

	public bool Equals(TenantKeyData other)
	{
		if (other != null && KeyId == other.KeyId)
		{
			return KeyValue.Equals(other.KeyValue);
		}
		return false;
	}
}
