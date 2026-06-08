using System;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerFileLockerHost
{
	void Lock(string fileLocation, string lockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo);

	void Unlock(string fileLocation, string lockId, IIdentity identity);

	void RefreshLock(string fileLocation, string lockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo);

	void CompareExchangeLock(string fileLocation, string lockId, string newLockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo);
}
