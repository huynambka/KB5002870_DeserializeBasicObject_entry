using System;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public class Onenote : IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Onenote Handler");
		try
		{
			if (context.Request.HttpMethod.Equals("HEAD", StringComparison.OrdinalIgnoreCase) && SPWOPIHost.IsWOPIEnabled(string.Empty, "Onenote.Notebook", (SPWOPIAction)0, false))
			{
				context.Response.StatusCode = 200;
			}
			else
			{
				context.Response.StatusCode = 404;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
