using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346D RID: 13421
	internal class CrudChangeBatch : SyncRecordCollection
	{
		// Token: 0x0601F53A RID: 128314 RVA: 0x00AC3368 File Offset: 0x00AC1568
		public CrudChangeBatch(string syncToken)
		{
			base.SyncToken = SyncToken.Parse(syncToken);
		}
	}
}
