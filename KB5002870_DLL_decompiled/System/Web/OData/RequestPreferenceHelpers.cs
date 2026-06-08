using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace System.Web.OData;

internal static class RequestPreferenceHelpers
{
	public const string PreferHeaderName = "Prefer";

	public const string ReturnContentHeaderValue = "return=representation";

	public const string ReturnNoContentHeaderValue = "return=minimal";

	internal static bool RequestPrefersReturnContent(HttpRequestMessage request)
	{
		IEnumerable<string> values = null;
		if (request.Headers.TryGetValues("Prefer", out values))
		{
			return values.Contains("return=representation");
		}
		return false;
	}

	internal static bool RequestPrefersReturnNoContent(HttpRequestMessage request)
	{
		IEnumerable<string> values = null;
		if (request.Headers.TryGetValues("Prefer", out values))
		{
			return values.Contains("return=minimal");
		}
		return false;
	}

	internal static string GetRequestPreferHeader(HttpRequestMessage request)
	{
		if (request.Headers.TryGetValues("Prefer", out var values))
		{
			return values.FirstOrDefault();
		}
		return null;
	}
}
