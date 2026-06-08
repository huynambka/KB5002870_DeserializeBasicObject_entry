using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;

internal class OfficeGraphItem
{
	[JsonProperty("@odata.type")]
	public string ODataType { get; set; }

	[JsonProperty("@odata.id")]
	public string ODataId { get; set; }

	public OfficeGraphItem Resource { get; set; }

	public OfficeGraphItem[] Extensions { get; set; }
}
