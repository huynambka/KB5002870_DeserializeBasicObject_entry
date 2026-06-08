namespace Microsoft.SharePoint.FileSync;

internal class CollabVectorClockResult : SyncQueryResults
{
	public string CollabVectorClock { get; set; }

	public CollabVectorClockResult(string collabVectorClock, SyncRecord syncRecord)
	{
		CollabVectorClock = collabVectorClock;
		base.RootRecord = syncRecord;
	}
}
