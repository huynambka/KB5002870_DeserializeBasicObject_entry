using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal class SpecialTermResult
{
	[DataMember]
	public string Title { get; set; }

	[DataMember]
	public string Url { get; set; }

	[DataMember]
	public string Description { get; set; }

	[DataMember]
	public bool IsVisualBestBet { get; set; }

	[DataMember]
	public string RenderTemplateId { get; set; }

	[DataMember]
	public string PiSearchResultId { get; set; }
}
