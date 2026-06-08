using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class BuzzCountItem
{
	public long Id;

	public string Url;

	public string TenantId;

	public long Views;

	public long Likes;

	public long Comments;

	public DateTime Timestamp;

	public string Tags;

	public int PartialUpdateHash;

	public ushort PartitionBucket;
}
