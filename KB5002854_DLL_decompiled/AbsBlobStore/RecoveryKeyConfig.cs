using System;
using System.Linq;

namespace AbsBlobStore;

public class RecoveryKeyConfig : IEquatable<RecoveryKeyConfig>
{
	private object _logObject;

	public string KeyId { get; private set; }

	public byte[] RecoveryKey { get; private set; }

	public object LogObject => _logObject ?? (_logObject = new
	{
		KeyId = KeyId,
		RecoveryKey = Convert.ToBase64String(RecoveryKey)
	});

	public RecoveryKeyConfig(string keyId, byte[] recoveryKey)
	{
		KeyId = keyId;
		RecoveryKey = recoveryKey;
	}

	public bool Equals(RecoveryKeyConfig other)
	{
		if (other != null && other.KeyId == KeyId)
		{
			return other.RecoveryKey.SequenceEqual(RecoveryKey);
		}
		return false;
	}
}
