using System;
using System.Globalization;

namespace AbsBlobStore;

public abstract class RecoveredTenantKeyInfo
{
	internal string RecoveryKeyId { get; private set; }

	internal abstract Guid RecoveredTenantKeyId { get; }

	protected RecoveredTenantKeyInfo(string recoveryKeyId)
	{
		if (string.IsNullOrWhiteSpace(recoveryKeyId))
		{
			throw new ArgumentNullException("recoveryKeyId");
		}
		RecoveryKeyId = recoveryKeyId;
	}

	public virtual string ForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "[RecoveryKeyId={0}] [RecoveredTenantKeyId={1}]", new object[2] { RecoveryKeyId, RecoveredTenantKeyId });
	}
}
