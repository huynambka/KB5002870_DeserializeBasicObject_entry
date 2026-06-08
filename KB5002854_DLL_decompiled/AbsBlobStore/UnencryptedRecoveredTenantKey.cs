using System;
using System.IO;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class UnencryptedRecoveredTenantKey : RecoveredTenantKeyInfo, IEquatable<UnencryptedRecoveredTenantKey>
{
	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(UnencryptedRecoveredTenantKeyDataElement),
			1
		},
		{
			typeof(SiteKeyDataElement),
			2
		}
	};

	internal TenantKeyData Key { get; private set; }

	internal override Guid RecoveredTenantKeyId => Key.KeyId;

	internal UnencryptedRecoveredTenantKey(string recoveryKeyId, TenantKeyData recoveredTenantKey)
		: base(recoveryKeyId)
	{
		if (recoveredTenantKey == null)
		{
			throw new ArgumentNullException("recoveredTenantKey");
		}
		Key = recoveredTenantKey;
	}

	internal EncryptedRecoveredTenantKey CreateEncryptRecoveredTenantKey(string fundamentalSiteId, Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, Guid requestId)
	{
		TenantKeyData key = Key;
		if (key == null)
		{
			throw new InvalidOperationException("Can not encrypt without RecoveredTenantKey");
		}
		Tuple<TenantKeyData, TenantKeyData> result = TenantKeyOperations.GetEncryptedTenantKeyAsync(requestId, fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, key).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		TenantKeyInfo encryptedRecoveredTenantKeyInfo = new TenantKeyInfo(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, result.Item1, result.Item2, null, null);
		return new EncryptedRecoveredTenantKey(base.RecoveryKeyId, encryptedRecoveredTenantKeyInfo);
	}

	public bool Equals(UnencryptedRecoveredTenantKey other)
	{
		if (other != null && other.RecoveryKeyId == base.RecoveryKeyId)
		{
			return other.Key.Equals(Key);
		}
		return false;
	}

	public string SerializeForRecovery()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			SiteKeyConfig.SerializeUnencryptedRecoveredTenantKeyData(serializationWriter, this);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	internal static UnencryptedRecoveredTenantKey Deserialize(string serializedBase64RecoveredTenantKeyInfo)
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(serializedBase64RecoveredTenantKeyInfo));
		using (new PushIdNamespace(IdNamespace))
		{
			UnencryptedRecoveredTenantKeyDataElement unencryptedRecoveredTenantKeyDataElement = Serialization.ReadElement<UnencryptedRecoveredTenantKeyDataElement>(stream, 0uL);
			return SiteKeyConfig.DeserializeUnencryptedRecoveredTenantKeyData(unencryptedRecoveredTenantKeyDataElement);
		}
	}
}
