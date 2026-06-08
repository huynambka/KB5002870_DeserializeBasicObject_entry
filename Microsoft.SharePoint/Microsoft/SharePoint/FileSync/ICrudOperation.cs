using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003440 RID: 13376
	internal interface ICrudOperation
	{
		// Token: 0x1700A0C5 RID: 41157
		// (get) Token: 0x0601F30B RID: 127755
		// (set) Token: 0x0601F30C RID: 127756
		WriteMode WriteMode { get; set; }

		// Token: 0x0601F30D RID: 127757
		SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientSyncChange, SyncRequestContext requestContext);
	}
}
