using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ListBloomFilterPropertyNames
{
	public const string BloomFilterSize = "BloomFilterSize";

	public const string FalsePositiveRate = "FalsePositiveRate";

	public const string HashedValueSet = "HashedValueSet";

	public const string IndexMap = "IndexMap";

	public const string ItemProcessedCount = "ItemProcessedCount";

	public const string K = "K";

	public const string LastListItemIdProcessed = "LastListItemIdProcessed";

	public const string MaxItemCount = "MaxItemCount";
}
