using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract(Namespace = "http://schemas.microsoft.com/ado/2007/08/dataservices")]
internal sealed class RelevantResults
{
	[DataMember]
	public int RowCount { get; set; }

	[DataMember]
	public int TotalRows { get; set; }

	[DataMember]
	public int TotalRowsIncludingDuplicates { get; set; }

	[DataMember]
	public IEnumerable<KeyValue> Properties { get; set; }

	[DataMember]
	public string ResultTitle { get; set; }

	[DataMember]
	public string ResultTitleUrl { get; set; }

	[DataMember]
	public string GroupTemplateId { get; set; }

	[DataMember]
	public string ItemTemplateId { get; set; }

	[DataMember]
	public SimpleDataTable Table { get; set; }
}
