using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class ProcessRequestPageBase : Page
{
	protected string[] SupportedHttpMethods = new string[2] { "GET", "HEAD" };

	protected internal ProcessRequestPageBase()
	{
	}

	public override void ProcessRequest(HttpContext context)
	{
		if (context == null || context.Response == null || context.Request == null || context.Request.QueryString == null || context.Items == null)
		{
			ULS.SendTraceTag(1831875431u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Invalid HttpContext object passed into page ProcessRequest");
			return;
		}
		if (!ValidateHttpMethod(context))
		{
			ULS.SendTraceTag(1831875432u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Unsupported HttpMethod sent to {0}", context.Request.Url);
			return;
		}
		try
		{
			FormServer.InitializeStaticObjects(initalizeUls: true);
			ProcessRequestInternal(context);
		}
		finally
		{
			GlobalStorage.RemoveAll(GlobalStorage.GlobalStorageItemType.PageGlobal);
		}
	}

	protected internal abstract void ProcessRequestInternal(HttpContext context);

	private bool ValidateHttpMethod(HttpContext context)
	{
		bool flag = false;
		string httpMethod = context.Request.HttpMethod;
		string[] supportedHttpMethods = SupportedHttpMethods;
		foreach (string value in supportedHttpMethods)
		{
			if (httpMethod.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			HttpResponse response = context.Response;
			response.Clear();
			response.StatusCode = 405;
			response.AppendHeader(HttpWorkerRequest.GetKnownResponseHeaderName(10), string.Join(", ", SupportedHttpMethods));
			response.Write("405");
			response.End();
			return false;
		}
		return true;
	}
}
