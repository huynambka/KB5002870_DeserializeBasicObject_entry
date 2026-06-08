using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Microsoft.Vroom.Helpers;

public static class ResponseMessageExtensions
{
	public static string GetHeaderValue(this HttpResponseMessage response, string header)
	{
		HttpResponseHeaders headers = response.Headers;
		if (headers.TryGetValues(header, out var values))
		{
			return values.FirstOrDefault();
		}
		return null;
	}
}
