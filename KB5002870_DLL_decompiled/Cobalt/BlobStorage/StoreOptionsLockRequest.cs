using System;
using Cobalt.Base;

namespace Cobalt.BlobStorage;

public class StoreOptionsLockRequest
{
	public LockId LockId { get; private set; }

	public LockType Type { get; private set; }

	public TimeSpan? Timeout { get; private set; }

	public StoreOptionsLockRequest(LockId lockId, LockType type, TimeSpan? timeout = null)
	{
		LockId = lockId;
		Type = type;
		Timeout = timeout;
	}
}
