using System;
using System.Globalization;
using System.Security.Cryptography;

namespace AbsBlobStore;

public class RecoveryKeyInfo : IEquatable<RecoveryKeyInfo>
{
	public string RecoveryKeyId { get; private set; }

	internal TenantKeyData EncryptedTenantKeyRecovery { get; private set; }

	internal RecoveryKeyInfo(string recoveryKeyId, TenantKeyData encryptedTenantKeyRecovery)
	{
		if (string.IsNullOrWhiteSpace(recoveryKeyId))
		{
			throw new ArgumentNullException("recoveryKeyId");
		}
		if (encryptedTenantKeyRecovery == null)
		{
			throw new ArgumentNullException("encryptedTenantKeyRecovery");
		}
		RecoveryKeyId = recoveryKeyId;
		EncryptedTenantKeyRecovery = encryptedTenantKeyRecovery;
	}

	public UnencryptedRecoveredTenantKey RecoverTenantKey(string recoveryKeyId, byte[] privateRecoveryKey)
	{
		if (recoveryKeyId != RecoveryKeyId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to recover Tenant Key using [InvalidRecoveryKeyId={0}], [ExpectedRecoveryKeyId={1}]", new object[2] { recoveryKeyId, RecoveryKeyId }));
		}
		using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.ImportCspBlob(privateRecoveryKey);
		byte[] key = rSACryptoServiceProvider.Decrypt(EncryptedTenantKeyRecovery.KeyValue.KEY, fOAEP: true);
		byte[] iv = rSACryptoServiceProvider.Decrypt(EncryptedTenantKeyRecovery.KeyValue.IV, fOAEP: true);
		TenantKeyData recoveredTenantKey = new TenantKeyData(EncryptedTenantKeyRecovery.KeyId, new DecryptionInfo(key, iv));
		return new UnencryptedRecoveredTenantKey(RecoveryKeyId, recoveredTenantKey);
	}

	public bool Equals(RecoveryKeyInfo other)
	{
		if (other != null && RecoveryKeyId == other.RecoveryKeyId)
		{
			return EncryptedTenantKeyRecovery.Equals(other.EncryptedTenantKeyRecovery);
		}
		return false;
	}

	public string ForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "[RecoveryKeyId={0}] [EncryptedTenantKeyRecovery={1}]", new object[2] { RecoveryKeyId, EncryptedTenantKeyRecovery.KeyId });
	}
}
