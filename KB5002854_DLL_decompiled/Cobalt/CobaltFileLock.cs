using System;
using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt;

public class CobaltFileLock
{
	public readonly Dictionary<ArrayGuid, DateTime> Clients = new Dictionary<ArrayGuid, DateTime>();

	public LockId LockId { get; private set; }

	public LockType Type { get; private set; }

	public DateTime Timeout { get; set; }

	public string UserName { get; set; }

	public int Refcount
	{
		get
		{
			if (Expired)
			{
				return 0;
			}
			if (Type == LockType.ExclusiveLock)
			{
				return 1;
			}
			int num = 0;
			foreach (DateTime value in Clients.Values)
			{
				if (DateTime.UtcNow < value)
				{
					num = checked(num + 1);
				}
			}
			return num;
		}
	}

	public bool Expired => DateTime.UtcNow > Timeout;

	public CobaltFileLock(LockId lockId, LockType lockType, string userName, DateTime timeout)
	{
		LockId = lockId;
		Type = lockType;
		Timeout = timeout;
		UserName = userName;
	}

	public bool HasClient(ArrayGuid clientId)
	{
		return Clients.ContainsKey(clientId);
	}
}
