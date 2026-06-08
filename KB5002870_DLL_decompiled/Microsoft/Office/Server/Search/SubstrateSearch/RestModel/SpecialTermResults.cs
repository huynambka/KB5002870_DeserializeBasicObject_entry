using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal class SpecialTermResults
{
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
	public IEnumerable<SpecialTermResult> Results { get; set; }
}
