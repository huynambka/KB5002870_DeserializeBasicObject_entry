using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020009AF RID: 2479
	public interface IAbsCredentialObject
	{
		// Token: 0x0600665B RID: 26203
		void InitFromCacheForAbs(string name, Guid parentId, string cacheLocation);

		// Token: 0x0600665C RID: 26204
		bool IsFullyPopulated();
	}
}
