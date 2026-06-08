namespace Microsoft.SharePoint.Administration;

internal class AppStateSyncSuccessState
{
	private bool atLeastOneAppStateQueryFailed;

	private bool atLeastOneDatabaseReadWriteFailed;

	public bool AtLeastOneAppStateQueryFailed
	{
		get
		{
			return atLeastOneAppStateQueryFailed;
		}
		set
		{
			atLeastOneAppStateQueryFailed = value;
		}
	}

	public bool AtLeastOneDatabaseReadWriteFailed
	{
		get
		{
			return atLeastOneDatabaseReadWriteFailed;
		}
		set
		{
			atLeastOneDatabaseReadWriteFailed = value;
		}
	}

	public AppStateSyncSuccessState()
	{
		atLeastOneAppStateQueryFailed = false;
		atLeastOneDatabaseReadWriteFailed = false;
	}
}
