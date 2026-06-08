using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal class RefinerEntry
{
	[DataMember]
	public string RefinementName { get; set; }

	[DataMember]
	public string RefinementValue { get; set; }

	[DataMember]
	public string RefinementToken { get; set; }

	[DataMember]
	public long RefinementCount { get; set; }
}
