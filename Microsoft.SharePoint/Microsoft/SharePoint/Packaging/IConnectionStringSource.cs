using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D77 RID: 7543
	internal interface IConnectionStringSource
	{
		// Token: 0x06012A50 RID: 76368
		void GetConnectionStringParts(out string sssTargetAppId, out string databaseName, out Guid serverReferenceId);
	}
}
