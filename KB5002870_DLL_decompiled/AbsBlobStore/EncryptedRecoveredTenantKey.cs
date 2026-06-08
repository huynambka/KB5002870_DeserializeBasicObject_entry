using System;
using System.Globalization;

namespace AbsBlobStore;

public class EncryptedRecoveredTenantKey : RecoveredTenantKeyInfo, IEquatable<EncryptedRecoveredTenantKey>
{
	internal TenantKeyInfo Info { get; private set; }

	internal override Guid RecoveredTenantKeyId => Info.KeyId;

	internal EncryptedRecoveredTenantKey(string recoveryKeyId, TenantKeyInfo encryptedRecoveredTenantKeyInfo)
		: base(recoveryKeyId)
	{
		if (encryptedRecoveredTenantKeyInfo == null)
		{
			throw new ArgumentNullException("encryptedRecoveredTenantKeyInfo");
		}
		Info = encryptedRecoveredTenantKeyInfo;
	}

	public bool Equals(EncryptedRecoveredTenantKey other)
	{
		if (other != null && other.RecoveryKeyId == base.RecoveryKeyId)
		{
			return other.Info.Equals(Info);
		}
		return false;
	}

	public override string ForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} [EncryptedRecoveredTenantKeyInfo={1}]", new object[2]
		{
			base.ForLog(),
			Info.ForLog()
		});
	}
}
