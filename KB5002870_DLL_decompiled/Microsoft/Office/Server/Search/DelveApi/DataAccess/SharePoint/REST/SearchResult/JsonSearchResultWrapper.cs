using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class JsonSearchResultWrapper
{
	[DataMember]
	public JsonSearchResult query { get; set; }

	[DataMember]
	public JsonSearchResult postquery { get; set; }
}
