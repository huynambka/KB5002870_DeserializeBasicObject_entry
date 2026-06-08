using System;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public sealed class WacOfficeOnlineProxy : IHttpAsyncHandler, IHttpHandler
{
	public bool IsReusable => false;

	public void ProcessRequest(HttpContext context)
	{
		throw new InvalidOperationException();
	}

	public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
	{
		MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
		WacQueryOfficeOnline wacQueryOfficeOnline = new WacQueryOfficeOnline(cb, context, extraData, OfficeOnlineConfig.Current);
		wacQueryOfficeOnline.Query();
		return wacQueryOfficeOnline;
	}

	public void EndProcessRequest(IAsyncResult result)
	{
	}
}
