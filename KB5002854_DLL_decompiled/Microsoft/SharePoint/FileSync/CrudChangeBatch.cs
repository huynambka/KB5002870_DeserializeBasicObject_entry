namespace Microsoft.SharePoint.FileSync;

internal class CrudChangeBatch : SyncRecordCollection
{
	public CrudChangeBatch(string syncToken)
	{
		base.SyncToken = SyncToken.Parse(syncToken);
	}
}
