using System.Net;
using Microsoft.Vroom.Application.Logging;

namespace Microsoft.Vroom.Providers.Substrate;

internal interface ISubstrateProviderShim
{
	SubstrateApiResponse GetWebResponse(HttpWebRequest request, ITrace trace);
}
