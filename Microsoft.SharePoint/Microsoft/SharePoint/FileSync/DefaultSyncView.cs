using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003493 RID: 13459
	internal class DefaultSyncView : SyncViewBase
	{
		// Token: 0x0601F664 RID: 128612 RVA: 0x00ACAB08 File Offset: 0x00AC8D08
		protected DefaultSyncView()
			: base("Default", new ViewFieldInfo[]
			{
				ViewFieldInfo.ItemType,
				ViewFieldInfo.ID,
				ViewFieldInfo.ResourceID,
				ViewFieldInfo.ParentResourceID,
				ViewFieldInfo.RelationshipName,
				ViewFieldInfo.ETag,
				ViewFieldInfo.DateCreated,
				ViewFieldInfo.DateCreatedOnClient,
				ViewFieldInfo.DateModified,
				ViewFieldInfo.DateModifiedOnClient,
				ViewFieldInfo.ModifierIdentity,
				ViewFieldInfo.ProgId,
				ViewFieldInfo.CobaltInfo,
				ViewFieldInfo.DocumentStream,
				ViewFieldInfo.LastBITSCommit,
				ViewFieldInfo.Path,
				ViewFieldInfo.TotalSize,
				ViewFieldInfo.Hash,
				ViewFieldInfo.VersionToken,
				ViewFieldInfo.Permissions,
				ViewFieldInfo.CheckedOutFileInfo,
				ViewFieldInfo.WriteValidationToken,
				ViewFieldInfo.IrmState,
				ViewFieldInfo.VirusStatus,
				ViewFieldInfo.SharingLevel,
				ViewFieldInfo.SpecialFolderType
			})
		{
		}

		// Token: 0x1700A1ED RID: 41453
		// (get) Token: 0x0601F665 RID: 128613 RVA: 0x00ACAC0A File Offset: 0x00AC8E0A
		public override ISyncView SummaryView
		{
			get
			{
				return MinimalSyncView.Instance;
			}
		}

		// Token: 0x04019CAF RID: 105647
		public static ISyncView Instance = new DefaultSyncView();
	}
}
