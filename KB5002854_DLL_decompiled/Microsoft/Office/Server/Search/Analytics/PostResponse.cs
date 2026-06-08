using System.Net.Http;

namespace Microsoft.Office.Server.Search.Analytics;

internal class PostResponse
{
	internal bool OuterTokenSuccessfullyCreated { get; set; }

	internal double TaskSchedulingTime { get; set; }

	internal double PostToOlsTime { get; set; }

	internal HttpResponseMessage Message { get; set; }
}
