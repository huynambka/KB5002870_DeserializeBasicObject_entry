using System;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class AppServerHostEnvironmentInitAdapter : IEnvironmentInitAdapter
{
	public void Init()
	{
	}

	public void CheckTimeBomb()
	{
	}

	public Uri GetCurrentBrowserPageUri(HttpContext currentHttpContext)
	{
		return currentHttpContext.Request.Url;
	}
}
