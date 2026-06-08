namespace Cobalt;

public static class FileLockUtils
{
	public enum LockUpdateType : uint
	{
		None = 0u,
		TakeSchemaLock = 1u,
		TakeExclusiveLock = 2u,
		ReleaseLock = 3u,
		ConvertSchemaLockToExclusiveLock = 4u,
		ConvertExclusiveLockToSchemaLock = 5u,
		RefreshSchemaLock = 6u,
		RefreshExclusiveLock = 7u,
		Unknown = 99u
	}

	public static LockUpdateType GetLockUpdateType(FileLock currentLock, FileLock updateLock)
	{
		if (currentLock == null && updateLock == null)
		{
			return LockUpdateType.None;
		}
		if (currentLock != null && updateLock == null)
		{
			return LockUpdateType.ReleaseLock;
		}
		if (currentLock == null && updateLock.Type == LockType.ExclusiveLock)
		{
			return LockUpdateType.TakeExclusiveLock;
		}
		if (currentLock == null && updateLock.Type == LockType.SchemaLock)
		{
			return LockUpdateType.TakeSchemaLock;
		}
		if (currentLock.Type == LockType.ExclusiveLock && updateLock.Type == LockType.SchemaLock)
		{
			return LockUpdateType.ConvertExclusiveLockToSchemaLock;
		}
		if (currentLock.Type == LockType.SchemaLock && updateLock.Type == LockType.ExclusiveLock)
		{
			return LockUpdateType.ConvertSchemaLockToExclusiveLock;
		}
		if (currentLock.Type == updateLock.Type && currentLock.LockId == updateLock.LockId)
		{
			if (currentLock.Timeout < updateLock.Timeout)
			{
				if (currentLock.Type == LockType.ExclusiveLock)
				{
					return LockUpdateType.RefreshExclusiveLock;
				}
				if (currentLock.Type == LockType.SchemaLock)
				{
					return LockUpdateType.RefreshSchemaLock;
				}
				return LockUpdateType.Unknown;
			}
			return LockUpdateType.None;
		}
		return LockUpdateType.Unknown;
	}
}
