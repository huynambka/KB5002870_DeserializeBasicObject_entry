using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "StorageMetrics", ServerTypeId = "{33C58B88-4AF3-4EF1-A310-6BA3EF255058}")]
public class SPStorageMetrics
{
	[ClientCallableProperty(SetProperty = false)]
	public long TotalSize { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime LastModified { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public long TotalFileStreamSize { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public long TotalFileCount { get; internal set; }

	internal SPStorageMetrics()
		: this(0L, DateTime.MinValue, 0L, 0L)
	{
	}

	internal SPStorageMetrics(long totalSize, DateTime lastModified, long totalFileStreamSize, long totalFileCount)
	{
		TotalSize = totalSize;
		LastModified = lastModified;
		TotalFileStreamSize = totalFileStreamSize;
		TotalFileCount = totalFileCount;
	}
}
