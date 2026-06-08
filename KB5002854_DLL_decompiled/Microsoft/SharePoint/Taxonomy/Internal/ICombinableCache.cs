namespace Microsoft.SharePoint.Taxonomy.Internal;

internal interface ICombinableCache
{
	int CombinableCacheSize { get; }

	CountableEntry[] RemoveIfAlone(int sizeToRemove, double countSizeReductionAmount, ref int entryCount);
}
