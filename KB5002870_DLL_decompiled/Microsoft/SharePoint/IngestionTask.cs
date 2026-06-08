using System;
using Microsoft.Azure.CosmosDB.Table;

namespace Microsoft.SharePoint;

public class IngestionTask : TableEntity
{
	public class IngestionTaskSchema
	{
		public static readonly string TaskId = "RowKey";

		public static readonly string JobId = "PartitionKey";

		public static readonly string Status = "Status";

		public static readonly string StatusInternal = "StatusInternal";

		public static readonly string ErrorCode = "ErrorCode";

		public static readonly string ErrorCodeInternal = "ErrorCodeInternal";

		public static readonly string Priority = "Priority";

		public static readonly string StatusDetail = "StatusDetail";

		public static readonly string TotalItemCount = "TotalItemCount";

		public static readonly string IngestedItemCount = "IngestedItemCount";

		public static readonly string TotalItemSize = "TotalItemSize";

		public static readonly string IngestedItemSize = "IngestedItemSize";

		public static readonly string CreatedTime = "CreatedTime";

		public static readonly string LastModifiedTime = "LastModifiedTime";

		public static readonly string Filename = "Filename";

		public static readonly string BlobName = "BlobName";

		public static readonly string BlobUri = "BlobUri";

		public static readonly string TargetId = "TargetId";

		public static readonly string WorkloadJobId = "WorkloadJobId";

		public static readonly string PercentageComplete = "PercentageComplete";

		public static readonly string SkippedItemCount = "SkippedItemCount";

		public static readonly string ErrorDetailsBlobUri = "ErrorDetailsBlobUri";

		public static readonly string TransientErrorCount = "TransientErrorCount";

		public static readonly string MinScheduledTime = "MinScheduledTime";

		public static readonly string LastStatusChange = "LastStatusChange";
	}

	private IngestionTaskStatus status;

	public string JobId
	{
		get
		{
			return ((TableEntity)this).PartitionKey;
		}
		set
		{
			((TableEntity)this).PartitionKey = value;
		}
	}

	public string TaskId
	{
		get
		{
			return ((TableEntity)this).RowKey;
		}
		set
		{
			((TableEntity)this).RowKey = value;
		}
	}

	public IngestionTaskStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
			LastStatusChange = DateTime.UtcNow;
		}
	}

	public int StatusInternal
	{
		get
		{
			return (int)Status;
		}
		set
		{
			Status = (IngestionTaskStatus)value;
		}
	}

	public IngestionTaskErrorCode ErrorCode { get; set; }

	public int ErrorCodeInternal
	{
		get
		{
			return (int)ErrorCode;
		}
		set
		{
			ErrorCode = (IngestionTaskErrorCode)value;
		}
	}

	public string LastFailure { get; set; }

	public IngestionWorkload Workload { get; set; }

	public int WorkloadInternal
	{
		get
		{
			return (int)Workload;
		}
		set
		{
			Workload = (IngestionWorkload)value;
		}
	}

	public bool IngestToArchive { get; set; }

	public string TargetFolder { get; set; }

	public int MisattributionThreshold { get; set; }

	public int Priority { get; set; }

	public int MismatchedRecipientCount { get; set; }

	public int MatchedRecipientCount { get; set; }

	public string StatusDetail { get; set; }

	public long TotalItemCount { get; set; }

	public long IngestedItemCount { get; set; }

	public long TotalItemSize { get; set; }

	public long IngestedItemSize { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime LastModifiedTime { get; set; }

	public DateTime QueuedTime { get; set; }

	public DateTime CompletedTime { get; set; }

	public string Filename { get; set; }

	public string BlobName { get; set; }

	public string BlobUri { get; set; }

	public string TargetId { get; set; }

	public string WorkloadJobId { get; set; }

	public double PercentageComplete { get; set; }

	public long SkippedItemCount { get; set; }

	public string ErrorDetailsBlobUri { get; set; }

	public string WorkloadLastErrorDetail { get; set; }

	public string WorkloadLastError { get; set; }

	public int TransientErrorCount { get; set; }

	public DateTime MinScheduledTime { get; set; }

	public DateTime LastStatusChange { get; set; }

	public string WorkloadCommand { get; set; }

	public string SPFileContainer { get; set; }

	public string SPManifestContainer { get; set; }

	public string SPSiteUrl { get; set; }
}
