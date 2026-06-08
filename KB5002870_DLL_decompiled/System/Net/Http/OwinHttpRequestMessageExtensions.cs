using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Owin;
using Microsoft.Owin.Security;

namespace System.Net.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class OwinHttpRequestMessageExtensions
{
	private const string OwinEnvironmentKey = "MS_OwinEnvironment";

	private const string OwinContextKey = "MS_OwinContext";

	public static IOwinContext GetOwinContext(this HttpRequestMessage request)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (!request.Properties.TryGetValue<IOwinContext>("MS_OwinContext", out var value) && request.Properties.TryGetValue<IDictionary<string, object>>("MS_OwinEnvironment", out var value2))
		{
			value = (IOwinContext)new OwinContext(value2);
			request.SetOwinContext(value);
			request.Properties.Remove("MS_OwinEnvironment");
		}
		return value;
	}

	public static void SetOwinContext(this HttpRequestMessage request, IOwinContext context)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		request.Properties["MS_OwinContext"] = context;
		request.Properties.Remove("MS_OwinEnvironment");
	}

	public static IDictionary<string, object> GetOwinEnvironment(this HttpRequestMessage request)
	{
		IOwinContext owinContext = request.GetOwinContext();
		if (owinContext == null)
		{
			return null;
		}
		return owinContext.Environment;
	}

	public static void SetOwinEnvironment(this HttpRequestMessage request, IDictionary<string, object> environment)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		request.SetOwinContext((IOwinContext)new OwinContext(environment));
	}

	internal static IAuthenticationManager GetAuthenticationManager(this HttpRequestMessage request)
	{
		IOwinContext owinContext = request.GetOwinContext();
		if (owinContext == null)
		{
			return null;
		}
		return owinContext.Authentication;
	}
}
