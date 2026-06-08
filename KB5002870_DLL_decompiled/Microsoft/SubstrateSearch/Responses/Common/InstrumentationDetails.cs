using System.ComponentModel;

namespace Microsoft.SubstrateSearch.Responses.Common;

public class InstrumentationDetails
{
	public string TraceId { get; set; }

	[DefaultValue("")]
	public string InstUrlBase { get; set; }
}
