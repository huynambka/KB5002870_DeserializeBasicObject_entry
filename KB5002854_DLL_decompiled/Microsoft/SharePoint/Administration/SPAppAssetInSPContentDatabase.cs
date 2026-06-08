namespace Microsoft.SharePoint.Administration;

internal abstract class SPAppAssetInSPContentDatabase
{
	protected SPContentDatabase ContentDatabase { get; set; }

	protected bool IsFetchComplete { get; set; }

	protected internal bool IsErrorObserved { get; set; }

	protected int RowLimit { get; set; }

	protected abstract int BufferedItemCount { get; }

	protected abstract IAppAsset First { get; }

	public SPAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
	{
		ContentDatabase = database;
		RowLimit = rowLimit;
		IsFetchComplete = false;
		IsErrorObserved = false;
	}

	public IAppAsset GetMinAsset()
	{
		if (IsErrorObserved || IsFetchComplete)
		{
			return null;
		}
		if (BufferedItemCount == 0)
		{
			FetchMoreItemsFromDatabase();
		}
		if (BufferedItemCount == 0)
		{
			IsFetchComplete = true;
			return null;
		}
		return First;
	}

	public abstract void DeleteMinAssetIdValue(IAppAsset value);

	protected abstract void FetchMoreItemsFromDatabase();
}
