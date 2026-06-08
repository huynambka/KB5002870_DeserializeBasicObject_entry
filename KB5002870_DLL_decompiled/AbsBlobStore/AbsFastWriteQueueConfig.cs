using System;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore;

public class AbsFastWriteQueueConfig : IEquatable<AbsFastWriteQueueConfig>
{
	public int MaxQueueSize { get; set; }

	public TimeSpan QueueQueryInterval { get; set; }

	public List<AbsFastWriteSasQueueCredentialPair> FastWritePutQueueMessageCredentialsPairs { get; set; }

	public List<AbsFastWriteSasQueueCredentialPair> FastWriteGetQueueMessageCredentialsPairs { get; set; }

	public AbsFastWriteQueueConfig(int maxQueueSize, TimeSpan queueQueryInterval, List<AbsFastWriteSasQueueCredentialPair> fastWritePutQueueMessageCredentials, List<AbsFastWriteSasQueueCredentialPair> fastWriteGetQueueMessageCredentials)
	{
		MaxQueueSize = maxQueueSize;
		QueueQueryInterval = queueQueryInterval;
		FastWritePutQueueMessageCredentialsPairs = fastWritePutQueueMessageCredentials;
		FastWriteGetQueueMessageCredentialsPairs = fastWriteGetQueueMessageCredentials;
	}

	public bool Equals(AbsFastWriteQueueConfig other)
	{
		if (FastWritePutQueueMessageCredentialsPairs != null || other != null)
		{
			if (other.MaxQueueSize == MaxQueueSize && other.QueueQueryInterval == QueueQueryInterval)
			{
				if (FastWritePutQueueMessageCredentialsPairs != null || other.FastWritePutQueueMessageCredentialsPairs != null)
				{
					return FastWritePutQueueMessageCredentialsPairs.SequenceEqual(other.FastWritePutQueueMessageCredentialsPairs);
				}
				return true;
			}
			return false;
		}
		return true;
	}
}
