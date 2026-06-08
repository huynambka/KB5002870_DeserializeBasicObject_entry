using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public interface ICache
{
	object Get(string key);

	object Get(string key, out int hitcount);

	object GetWaitPending(string key);

	void Set(string key, object obj, TimeSpan life);

	void Set(string key, object obj, DateTime expiration);

	void SetPending(string key);

	void KillPending(string key);

	void Remove(string key);

	string CreateCacheKey(ServerCacheObjectType objectType, string objectName, string objectVersion, string userName, string dataTimeStamp, string customKey);

	string CreateCacheKey(ServerCacheObjectType objectType, RepositoryLocation objectLoc, ElementVersion objectVersion, string userName, string dataTimeStamp, string customKey);
}
