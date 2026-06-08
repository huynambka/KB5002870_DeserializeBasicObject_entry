using System.Net.Http;

namespace System.Web.Http;

internal static class HttpMethodHelper
{
	internal static HttpMethod GetHttpMethod(string method)
	{
		if (string.IsNullOrEmpty(method))
		{
			return null;
		}
		if (string.Equals("GET", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Get;
		}
		if (string.Equals("POST", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Post;
		}
		if (string.Equals("PUT", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Put;
		}
		if (string.Equals("DELETE", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Delete;
		}
		if (string.Equals("HEAD", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Head;
		}
		if (string.Equals("OPTIONS", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Options;
		}
		if (string.Equals("TRACE", method, StringComparison.OrdinalIgnoreCase))
		{
			return HttpMethod.Trace;
		}
		return new HttpMethod(method);
	}
}
