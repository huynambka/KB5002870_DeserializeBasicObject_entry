using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338D RID: 13197
	internal class SyncViews
	{
		// Token: 0x0601EEC0 RID: 126656 RVA: 0x00AA90EC File Offset: 0x00AA72EC
		public static ISyncView GetSyncView(SyncView view)
		{
			switch (view)
			{
			case SyncView.NotSet:
				return SyncQueryBase.DefaultView;
			case SyncView.SkyDriveSync:
				return SyncViews.SkyDriveSyncView.Instance;
			case SyncView.SkyDriveSyncQR5:
				return SyncViews.SkyDriveSyncQR5View.Instance;
			case SyncView.Minimal:
				return SyncViews.SkyDriveMinimalSyncView.Instance;
			default:
				throw new SyncServerException("View not found");
			}
		}

		// Token: 0x02003390 RID: 13200
		private class SkyDriveSyncView : SyncViewBase
		{
			// Token: 0x0601EED2 RID: 126674 RVA: 0x00AA92B8 File Offset: 0x00AA74B8
			protected SkyDriveSyncView()
				: base("SkyDriveSync", new ViewFieldInfo[]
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
					ViewFieldInfo.Path,
					ViewFieldInfo.TotalSize,
					ViewFieldInfo.Hash,
					ViewFieldInfo.VersionToken,
					ViewFieldInfo.LastBITSCommit,
					ViewFieldInfo.Permissions,
					ViewFieldInfo.CheckedOutFileInfo,
					ViewFieldInfo.WriteValidationToken,
					ViewFieldInfo.DirtyState,
					ViewFieldInfo.IrmState,
					ViewFieldInfo.VirusStatus,
					ViewFieldInfo.SharingLevel,
					ViewFieldInfo.SpecialFolderType
				})
			{
			}

			// Token: 0x17009FE2 RID: 40930
			// (get) Token: 0x0601EED3 RID: 126675 RVA: 0x00AA93C3 File Offset: 0x00AA75C3
			public override ISyncView SummaryView
			{
				get
				{
					return SyncViews.SkyDriveMinimalSyncView.Instance;
				}
			}

			// Token: 0x04019702 RID: 104194
			public static ISyncView Instance = new SyncViews.SkyDriveSyncView();
		}

		// Token: 0x02003391 RID: 13201
		private class SkyDriveSyncQR5View : SyncViewBase
		{
			// Token: 0x0601EED5 RID: 126677 RVA: 0x00AA93D8 File Offset: 0x00AA75D8
			protected SkyDriveSyncQR5View()
				: base("SkyDriveSyncQR5", new ViewFieldInfo[]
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
					ViewFieldInfo.DirtyState,
					ViewFieldInfo.IrmState,
					ViewFieldInfo.VirusStatus,
					ViewFieldInfo.SharingLevel,
					ViewFieldInfo.SpecialFolderType
				})
			{
			}

			// Token: 0x17009FE3 RID: 40931
			// (get) Token: 0x0601EED6 RID: 126678 RVA: 0x00AA94E3 File Offset: 0x00AA76E3
			public override ISyncView SummaryView
			{
				get
				{
					return SyncViews.SkyDriveMinimalSyncView.Instance;
				}
			}

			// Token: 0x04019703 RID: 104195
			public static ISyncView Instance = new SyncViews.SkyDriveSyncQR5View();
		}

		// Token: 0x02003392 RID: 13202
		private class SkyDriveMinimalSyncView : SyncViewBase
		{
			// Token: 0x0601EED8 RID: 126680 RVA: 0x00AA94F8 File Offset: 0x00AA76F8
			protected SkyDriveMinimalSyncView()
				: base("SkyDriveSummary", new ViewFieldInfo[]
				{
					ViewFieldInfo.ItemType,
					ViewFieldInfo.ID,
					ViewFieldInfo.ResourceID,
					ViewFieldInfo.RelationshipName,
					ViewFieldInfo.ParentResourceID,
					ViewFieldInfo.TotalSize,
					ViewFieldInfo.Permissions,
					ViewFieldInfo.ProgId
				})
			{
			}

			// Token: 0x04019704 RID: 104196
			public static ISyncView Instance = new SyncViews.SkyDriveMinimalSyncView();
		}

		// Token: 0x02003393 RID: 13203
		public class SkyDriveCrudView : SyncViewBase
		{
			// Token: 0x0601EEDA RID: 126682 RVA: 0x00AA9564 File Offset: 0x00AA7764
			protected SkyDriveCrudView()
				: base("SkyDriveCrudSummary", new ViewFieldInfo[]
				{
					ViewFieldInfo.ID,
					ViewFieldInfo.ETag,
					ViewFieldInfo.ItemType,
					ViewFieldInfo.ResourceID,
					ViewFieldInfo.DateModified,
					ViewFieldInfo.RelationshipName,
					ViewFieldInfo.ParentResourceID,
					ViewFieldInfo.ItemChildCount,
					ViewFieldInfo.DocumentStream,
					ViewFieldInfo.FolderChildCount,
					ViewFieldInfo.TotalSize,
					ViewFieldInfo.Hash,
					ViewFieldInfo.VersionToken,
					ViewFieldInfo.Permissions,
					ViewFieldInfo.CheckedOutFileInfo,
					ViewFieldInfo.DirtyState,
					ViewFieldInfo.IrmState,
					ViewFieldInfo.SharingLevel,
					ViewFieldInfo.SpecialFolderType
				})
			{
			}

			// Token: 0x04019705 RID: 104197
			public static ISyncView Instance = new SyncViews.SkyDriveCrudView();
		}
	}
}
