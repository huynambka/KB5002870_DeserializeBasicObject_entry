using System;

namespace Microsoft.SharePoint;

internal class IngestionTaskQueryFilter
{
	internal string TaskId { get; set; }

	internal string JobId { get; set; }

	internal DateTime? MinCreatedTime { get; set; }

	internal DateTime? MaxCreatedTime { get; set; }

	internal DateTime? MinLastModifiedTime { get; set; }

	internal DateTime? MaxLastModifiedTime { get; set; }

	internal int? Priority { get; set; }

	internal string TargetId { get; set; }

	internal string BlobName { get; set; }

	internal string BlobUri { get; set; }

	internal int? SkippedItemCount { get; set; }

	internal string WorkloadJobId { get; set; }

	internal IngestionTaskStatus[] Status { get; set; }

	internal IngestionTaskErrorCode? ErrorCode { get; set; }

	internal DateTime? MinScheduledTime { get; set; }
}
