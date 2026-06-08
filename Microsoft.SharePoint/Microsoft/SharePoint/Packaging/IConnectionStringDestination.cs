using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D76 RID: 7542
	internal interface IConnectionStringDestination
	{
		// Token: 0x06012A4F RID: 76367
		void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId);
	}
}
