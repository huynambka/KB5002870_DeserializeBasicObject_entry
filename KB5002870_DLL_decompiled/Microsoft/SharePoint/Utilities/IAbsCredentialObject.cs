using System;

namespace Microsoft.SharePoint.Utilities;

public interface IAbsCredentialObject
{
	void InitFromCacheForAbs(string name, Guid parentId, string cacheLocation);

	bool IsFullyPopulated();
}
