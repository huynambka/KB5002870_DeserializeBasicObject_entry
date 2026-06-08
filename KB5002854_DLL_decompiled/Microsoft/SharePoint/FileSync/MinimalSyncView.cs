namespace Microsoft.SharePoint.FileSync;

internal class MinimalSyncView : SyncViewBase
{
	public static ISyncView Instance = new MinimalSyncView();

	protected MinimalSyncView()
		: base("Minimal", ViewFieldInfo.ItemType, ViewFieldInfo.ID, ViewFieldInfo.ResourceID, ViewFieldInfo.ParentResourceID, ViewFieldInfo.RelationshipName, ViewFieldInfo.TotalSize, ViewFieldInfo.Permissions)
	{
	}
}
