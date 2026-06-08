using System.Collections.Generic;
using Microsoft.Owin;
using Microsoft.Owin.Host.SystemWeb;

namespace System.Web;

public static class HttpContextBaseExtensions
{
	private static IDictionary<string, object> GetOwinEnvironment(this HttpContextBase context)
	{
		return (IDictionary<string, object>)context.Items[HttpContextItemKeys.OwinEnvironmentKey];
	}

	public static IOwinContext GetOwinContext(this HttpContextBase context)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		IDictionary<string, object> owinEnvironment = context.GetOwinEnvironment();
		if (owinEnvironment == null)
		{
			throw new InvalidOperationException(Microsoft.Owin.Host.SystemWeb.Resources.HttpContext_OwinEnvironmentNotFound);
		}
		return (IOwinContext)new OwinContext(owinEnvironment);
	}

	public static IOwinContext GetOwinContext(this HttpRequestBase request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		return request.RequestContext.HttpContext.GetOwinContext();
	}
}
