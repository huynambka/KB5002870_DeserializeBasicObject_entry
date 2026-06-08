using System;

namespace Microsoft.Office.Server.ActivityFeed;

internal interface IActivityItem
{
	DateTime CreationTime { get; set; }

	DateTime LastUpdateTime { get; set; }

	Guid PartitionId { get; set; }

	void Initialize(ActivityManager objManager, Microsoft.Office.Server.ActivityFeed.IActivityItem parent, bool isNew);

	void Remove();

	void Commit();

	void Refresh(bool discardChanges);
}
