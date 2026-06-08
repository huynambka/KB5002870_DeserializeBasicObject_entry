using System.Collections.Generic;
using Microsoft.Owin;

namespace System.Web.Http.Owin;

internal static class OwinResponseExtensions
{
	private const string DisableResponseBufferingKey = "server.DisableResponseBuffering";

	public static void DisableBuffering(this IOwinResponse response)
	{
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		IDictionary<string, object> environment = response.Environment;
		if (environment != null && environment.TryGetValue<Action>("server.DisableResponseBuffering", out var value))
		{
			value();
		}
	}
}
