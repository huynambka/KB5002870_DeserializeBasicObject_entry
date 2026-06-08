using System.Net;

namespace Microsoft.Vroom.Providers.Substrate;

internal class SubstrateApiResponse
{
	public string Result { get; set; }

	public WebHeaderCollection ResponseHeaders { get; set; }
}
