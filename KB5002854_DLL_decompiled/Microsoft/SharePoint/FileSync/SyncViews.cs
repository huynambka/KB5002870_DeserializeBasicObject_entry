namespace Microsoft.SharePoint.FileSync;

internal class SyncViews
{
	private class SkyDriveSyncView : SyncViewBase
	{
		public static ISyncView Instance = new SkyDriveSyncView();

		public override ISyncView SummaryView => SkyDriveMinimalSyncView.Instance;

		protected SkyDriveSyncView()
			: base("SkyDriveSync", ViewFieldInfo.ItemType, ViewFieldInfo.ID, ViewFieldInfo.ResourceID, ViewFieldInfo.ParentResourceID, ViewFieldInfo.RelationshipName, ViewFieldInfo.ETag, ViewFieldInfo.DateCreated, ViewFieldInfo.DateCreatedOnClient, ViewFieldInfo.DateModified, ViewFieldInfo.DateModifiedOnClient, ViewFieldInfo.ModifierIdentity, ViewFieldInfo.ProgId, ViewFieldInfo.CobaltInfo, ViewFieldInfo.DocumentStream, ViewFieldInfo.Path, ViewFieldInfo.TotalSize, ViewFieldInfo.Hash, ViewFieldInfo.VersionToken, ViewFieldInfo.LastBITSCommit, ViewFieldInfo.Permissions, ViewFieldInfo.CheckedOutFileInfo, ViewFieldInfo.WriteValidationToken, ViewFieldInfo.DirtyState, ViewFieldInfo.IrmState, ViewFieldInfo.VirusStatus, ViewFieldInfo.SharingLevel, ViewFieldInfo.SpecialFolderType)
		{
		}
	}

	private class SkyDriveSyncQR5View : SyncViewBase
	{
		public static ISyncView Instance = new SkyDriveSyncQR5View();

		public override ISyncView SummaryView => SkyDriveMinimalSyncView.Instance;

		protected SkyDriveSyncQR5View()
			: base("SkyDriveSyncQR5", ViewFieldInfo.ItemType, ViewFieldInfo.ID, ViewFieldInfo.ResourceID, ViewFieldInfo.ParentResourceID, ViewFieldInfo.RelationshipName, ViewFieldInfo.ETag, ViewFieldInfo.DateCreated, ViewFieldInfo.DateCreatedOnClient, ViewFieldInfo.DateModified, ViewFieldInfo.DateModifiedOnClient, ViewFieldInfo.ModifierIdentity, ViewFieldInfo.ProgId, ViewFieldInfo.CobaltInfo, ViewFieldInfo.DocumentStream, ViewFieldInfo.LastBITSCommit, ViewFieldInfo.Path, ViewFieldInfo.TotalSize, ViewFieldInfo.Hash, ViewFieldInfo.VersionToken, ViewFieldInfo.Permissions, ViewFieldInfo.CheckedOutFileInfo, ViewFieldInfo.WriteValidationToken, ViewFieldInfo.DirtyState, ViewFieldInfo.IrmState, ViewFieldInfo.VirusStatus, ViewFieldInfo.SharingLevel, ViewFieldInfo.SpecialFolderType)
		{
		}
	}

	private class SkyDriveMinimalSyncView : SyncViewBase
	{
		public static ISyncView Instance = new SkyDriveMinimalSyncView();

		protected SkyDriveMinimalSyncView()
			: base("SkyDriveSummary", ViewFieldInfo.ItemType, ViewFieldInfo.ID, ViewFieldInfo.ResourceID, ViewFieldInfo.RelationshipName, ViewFieldInfo.ParentResourceID, ViewFieldInfo.TotalSize, ViewFieldInfo.Permissions, ViewFieldInfo.ProgId)
		{
		}
	}

	public class SkyDriveCrudView : SyncViewBase
	{
		public static ISyncView Instance = new SkyDriveCrudView();

		protected SkyDriveCrudView()
			: base("SkyDriveCrudSummary", ViewFieldInfo.ID, ViewFieldInfo.ETag, ViewFieldInfo.ItemType, ViewFieldInfo.ResourceID, ViewFieldInfo.DateModified, ViewFieldInfo.RelationshipName, ViewFieldInfo.ParentResourceID, ViewFieldInfo.ItemChildCount, ViewFieldInfo.DocumentStream, ViewFieldInfo.FolderChildCount, ViewFieldInfo.TotalSize, ViewFieldInfo.Hash, ViewFieldInfo.VersionToken, ViewFieldInfo.Permissions, ViewFieldInfo.CheckedOutFileInfo, ViewFieldInfo.DirtyState, ViewFieldInfo.IrmState, ViewFieldInfo.SharingLevel, ViewFieldInfo.SpecialFolderType)
		{
		}
	}

	public static ISyncView GetSyncView(SyncView view)
	{
		return view switch
		{
			SyncView.SkyDriveSync => SkyDriveSyncView.Instance, 
			SyncView.SkyDriveSyncQR5 => SkyDriveSyncQR5View.Instance, 
			SyncView.Minimal => SkyDriveMinimalSyncView.Instance, 
			SyncView.NotSet => SyncQueryBase.DefaultView, 
			_ => throw new SyncServerException("View not found"), 
		};
	}
}
