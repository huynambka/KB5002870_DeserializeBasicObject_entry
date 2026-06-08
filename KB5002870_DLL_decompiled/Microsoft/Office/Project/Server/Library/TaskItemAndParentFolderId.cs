using System;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
internal class TaskItemAndParentFolderId
{
	public SyncDirection SyncDirection { get; set; }

	public string TaskItemId { get; set; }

	public string OldTaskItemId { get; set; }

	public string FolderId { get; set; }

	public string OldFolderId { get; set; }

	public ItemUpdate ItemUpdate { get; set; }

	public string SubscriptionId { get; set; }

	public string Watermark { get; set; }

	public Guid AssnUid { get; set; }

	public TaskItemAndParentFolderId()
	{
		SubscriptionId = string.Empty;
	}
}
