namespace Microsoft.SharePoint.FileSync;

internal sealed class SyncRecordQuery : SyncQueryBase
{
	public ISyncResourcePointer ResourcePointer { get; private set; }

	public int StartItemIndex { get; set; }

	public int Depth { get; set; }

	public override ResyncSupportFlags ResyncSupport => ResyncSupportFlags.None;

	public string ETagToMatch { get; set; }

	public bool ExcludeChildren { get; set; }

	public bool ForceRecalculateHash { get; set; }

	static SyncRecordQuery()
	{
		QueryExecutor.RegisterQueryExecutor(QueryType.RecordQuery, new SyncRecordQueryExecutor());
		QueryExecutor.RegisterQueryExecutor(QueryType.FoldersOnly, new SyncRecordQueryExecutor());
	}

	public SyncRecordQuery()
		: this(null, null, foldersOnly: false)
	{
	}

	public SyncRecordQuery(ISyncView view)
		: this(view, null, foldersOnly: false)
	{
	}

	public SyncRecordQuery(ISyncResourcePointer resourcePtr)
		: this(null, resourcePtr, foldersOnly: false)
	{
	}

	public SyncRecordQuery(ISyncView view, ISyncResourcePointer resourcePtr, bool foldersOnly)
		: base(QueryType.RecordQuery, foldersOnly)
	{
		View = view;
		ResourcePointer = resourcePtr;
		PageKnowledge = null;
		Depth = 0;
		if (View == null)
		{
			View = SyncQueryBase.DefaultView;
		}
	}
}
