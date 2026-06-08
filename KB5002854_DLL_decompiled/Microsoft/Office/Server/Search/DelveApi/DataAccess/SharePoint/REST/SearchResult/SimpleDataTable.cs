using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class SimpleDataTable
{
	[DataMember(Name = "Rows")]
	private JsonArrayWrapper<SimpleDataRow> RowsWrapper { get; set; }

	public SimpleDataRow[] Rows
	{
		get
		{
			if (RowsWrapper == null)
			{
				return null;
			}
			return RowsWrapper.Array;
		}
	}
}
