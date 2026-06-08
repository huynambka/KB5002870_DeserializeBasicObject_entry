namespace Microsoft.SharePoint.FileSync;

internal class SyncChangeBatch : SyncRecordCollection
{
	public SyncView View { get; set; }

	public SyncChangeBatch(string syncToken)
		: this(syncToken, SyncView.NotSet)
	{
	}

	public SyncChangeBatch(string syncToken, SyncView view)
	{
		base.SyncToken = SyncToken.Parse(syncToken);
		View = view;
	}
}
