using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract(Namespace = "http://schemas.microsoft.com/ado/2007/08/dataservices")]
internal sealed class JsonRelevantResults
{
	[DataMember(Name = "Table")]
	private SimpleDataTable table;

	[DataMember(Name = "TotalRows")]
	private int totalRows;

	public SimpleDataTable Table => table;

	public int TotalRows => totalRows;
}
