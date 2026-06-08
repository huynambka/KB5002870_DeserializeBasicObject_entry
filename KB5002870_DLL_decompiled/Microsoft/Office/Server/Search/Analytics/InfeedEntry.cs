using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class InfeedEntry
{
	public long Id;

	public string TenantId;

	public string Actor;

	public DateTime Timestamp;

	public ushort PartitionBucket;

	public byte[] Data;
}
