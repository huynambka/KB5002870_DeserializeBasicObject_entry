using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PwaAuthenticationModule : IHttpModule
{
	public void Init(HttpApplication app)
	{
		Constants.InitConstants();
		app.PreRequestHandlerExecute += Application_PreRequestExecuteAppHandler;
		app.EndRequest += Application_EndRequestHandler;
	}

	public void Dispose()
	{
	}

	private void Application_PreRequestExecuteAppHandler(object oSender, EventArgs ea)
	{
	}

	private void Application_EndRequestHandler(object oSender, EventArgs ea)
	{
		PJContext.Reset();
	}
}
