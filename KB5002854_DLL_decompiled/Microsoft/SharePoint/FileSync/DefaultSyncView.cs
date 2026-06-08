namespace Microsoft.SharePoint.FileSync;

internal class DefaultSyncView : SyncViewBase
{
	public static ISyncView Instance = new DefaultSyncView();

	public override ISyncView SummaryView => MinimalSyncView.Instance;

	protected DefaultSyncView()
		: base("Default", ViewFieldInfo.ItemType, ViewFieldInfo.ID, ViewFieldInfo.ResourceID, ViewFieldInfo.ParentResourceID, ViewFieldInfo.RelationshipName, ViewFieldInfo.ETag, ViewFieldInfo.DateCreated, ViewFieldInfo.DateCreatedOnClient, ViewFieldInfo.DateModified, ViewFieldInfo.DateModifiedOnClient, ViewFieldInfo.ModifierIdentity, ViewFieldInfo.ProgId, ViewFieldInfo.CobaltInfo, ViewFieldInfo.DocumentStream, ViewFieldInfo.LastBITSCommit, ViewFieldInfo.Path, ViewFieldInfo.TotalSize, ViewFieldInfo.Hash, ViewFieldInfo.VersionToken, ViewFieldInfo.Permissions, ViewFieldInfo.CheckedOutFileInfo, ViewFieldInfo.WriteValidationToken, ViewFieldInfo.IrmState, ViewFieldInfo.VirusStatus, ViewFieldInfo.SharingLevel, ViewFieldInfo.SpecialFolderType)
	{
	}
}
