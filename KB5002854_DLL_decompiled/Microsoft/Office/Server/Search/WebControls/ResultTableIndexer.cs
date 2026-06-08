namespace Microsoft.Office.Server.Search.WebControls;

internal class ResultTableIndexer
{
	internal string TableType;

	internal string QueryId;

	internal ResultTableIndexer(string type, string queryId)
	{
		TableType = type;
		QueryId = queryId;
	}
}
