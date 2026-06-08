using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal class CustomResult
{
	[DataMember]
	public string TableType { get; set; }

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

	[DataMember(Name = "Table")]
	public SimpleDataTable Table { get; set; }
}
