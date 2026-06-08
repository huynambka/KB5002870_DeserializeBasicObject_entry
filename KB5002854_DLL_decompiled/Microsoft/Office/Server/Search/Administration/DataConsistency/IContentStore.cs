namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public interface IContentStore
{
	string Name { get; }

	long StartId { get; }

	long[] GetDocIds(long fromDocId);

	long[] GetDocIds(long fromDocId, long toDocId);
}
