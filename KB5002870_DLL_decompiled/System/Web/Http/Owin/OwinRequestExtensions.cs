using System.Collections.Generic;
using Microsoft.Owin;

namespace System.Web.Http.Owin;

internal static class OwinRequestExtensions
{
	private const string ContentLengthHeaderName = "Content-Length";

	private const string DisableRequestBufferingKey = "server.DisableRequestBuffering";

	public static void DisableBuffering(this IOwinRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		IDictionary<string, object> environment = request.Environment;
		if (environment != null && environment.TryGetValue<Action>("server.DisableRequestBuffering", out var value))
		{
			value();
		}
	}

	public static int? GetContentLength(this IOwinRequest request)
	{
		IHeaderDictionary headers = request.Headers;
		if (headers == null)
		{
			return null;
		}
		if (!((IDictionary<string, string[]>)headers).TryGetValue("Content-Length", out string[] value))
		{
			return null;
		}
		if (value == null || value.Length != 1)
		{
			return null;
		}
		string text = value[0];
		if (text == null)
		{
			return null;
		}
		if (!int.TryParse(text, out var result))
		{
			return null;
		}
		if (result < 0)
		{
			return null;
		}
		return result;
	}
}
