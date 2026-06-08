using System;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public sealed class AppsForOfficeProxy : IHttpAsyncHandler, IHttpHandler
{
	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		throw new InvalidOperationException();
	}

	public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
	{
		MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
		string text = Config.GetClusterSpecificValueWithFallback<string>("OmexBaseUrl", null);
		if (text != null)
		{
			text += "/appinstall/preinstalled";
		}
		QueryOmex queryOmex = new QueryOmex(cb, context, extraData, text);
		queryOmex.Query();
		return queryOmex;
	}

	public void EndProcessRequest(IAsyncResult result)
	{
	}
}
