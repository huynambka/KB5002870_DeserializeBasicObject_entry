using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003494 RID: 13460
	internal class MinimalSyncView : SyncViewBase
	{
		// Token: 0x0601F667 RID: 128615 RVA: 0x00ACAC20 File Offset: 0x00AC8E20
		protected MinimalSyncView()
			: base("Minimal", new ViewFieldInfo[]
			{
				ViewFieldInfo.ItemType,
				ViewFieldInfo.ID,
				ViewFieldInfo.ResourceID,
				ViewFieldInfo.ParentResourceID,
				ViewFieldInfo.RelationshipName,
				ViewFieldInfo.TotalSize,
				ViewFieldInfo.Permissions
			})
		{
		}

		// Token: 0x04019CB0 RID: 105648
		public static ISyncView Instance = new MinimalSyncView();
	}
}
