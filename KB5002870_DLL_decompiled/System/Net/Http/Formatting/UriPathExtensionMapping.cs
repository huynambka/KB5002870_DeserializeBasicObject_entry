using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Web.Http.Routing;

namespace System.Net.Http.Formatting;

public class UriPathExtensionMapping : MediaTypeMapping
{
	public static readonly string UriPathExtensionKey = "ext";

	public string UriPathExtension { get; private set; }

	public UriPathExtensionMapping(string uriPathExtension, string mediaType)
		: base(mediaType)
	{
		Initialize(uriPathExtension);
	}

	public UriPathExtensionMapping(string uriPathExtension, MediaTypeHeaderValue mediaType)
		: base(mediaType)
	{
		Initialize(uriPathExtension);
	}

	public override double TryMatchMediaType(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		string uriPathExtensionOrNull = GetUriPathExtensionOrNull(request);
		if (!string.Equals(uriPathExtensionOrNull, UriPathExtension, StringComparison.OrdinalIgnoreCase))
		{
			return 0.0;
		}
		return 1.0;
	}

	private static string GetUriPathExtensionOrNull(HttpRequestMessage request)
	{
		IHttpRouteData routeData = request.GetRouteData();
		if (routeData != null && routeData.Values.TryGetValue<string>(UriPathExtensionKey, out var value))
		{
			return value;
		}
		return null;
	}

	private void Initialize(string uriPathExtension)
	{
		if (string.IsNullOrWhiteSpace(uriPathExtension))
		{
			throw new ArgumentNullException("uriPathExtension");
		}
		UriPathExtension = uriPathExtension.Trim().TrimStart('.');
	}
}
