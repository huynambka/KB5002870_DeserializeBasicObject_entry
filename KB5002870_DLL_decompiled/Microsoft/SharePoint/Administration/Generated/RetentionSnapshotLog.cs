using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RetentionSnapshotLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime RetentionStartTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime RetentionEndTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DeleteItemCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TagDeleteItemCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ApplyTagItemCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ResetTagItemCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DelayedDeletionItemsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DaysBetweenLastRun { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int StartReviewItemCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CompleteReviewItemCount { get; private set; }

	public RetentionSnapshotLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("RetentionStartTime", out var value) && value is DateTime)
		{
			RetentionStartTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("RetentionEndTime", out value) && value is DateTime)
		{
			RetentionEndTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("DeleteItemCount", out value) && value is int)
		{
			DeleteItemCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TagDeleteItemCount", out value) && value is int)
		{
			TagDeleteItemCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ApplyTagItemCount", out value) && value is int)
		{
			ApplyTagItemCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ResetTagItemCount", out value) && value is int)
		{
			ResetTagItemCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DelayedDeletionItemsCount", out value) && value is int)
		{
			DelayedDeletionItemsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DaysBetweenLastRun", out value) && value is int)
		{
			DaysBetweenLastRun = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("StartReviewItemCount", out value) && value is int)
		{
			StartReviewItemCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CompleteReviewItemCount", out value) && value is int)
		{
			CompleteReviewItemCount = (int)value;
		}
	}
}
