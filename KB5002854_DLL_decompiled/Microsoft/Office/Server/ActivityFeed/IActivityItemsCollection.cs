namespace Microsoft.Office.Server.ActivityFeed;

internal interface IActivityItemsCollection
{
	void Initialize(ActivityManager objManager, Microsoft.Office.Server.ActivityFeed.IActivityItem parent);

	void Populate();

	void Clear();

	void Refresh();

	void Add(Microsoft.Office.Server.ActivityFeed.IActivityItem activityItem);

	void Remove(Microsoft.Office.Server.ActivityFeed.IActivityItem activityItem);

	void RemoveAt(int i);

	void Commit();
}
