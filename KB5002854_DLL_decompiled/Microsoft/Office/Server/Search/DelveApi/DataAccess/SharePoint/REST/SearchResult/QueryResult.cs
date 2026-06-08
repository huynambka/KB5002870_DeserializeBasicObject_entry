using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class QueryResult
{
	[DataMember(Name = "RelevantResults")]
	private JsonRelevantResults relevantResults;

	public JsonRelevantResults RelevantResults => relevantResults;
}
