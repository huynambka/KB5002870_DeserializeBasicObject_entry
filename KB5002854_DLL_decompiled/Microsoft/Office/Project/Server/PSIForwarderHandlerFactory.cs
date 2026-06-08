using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PSIForwarderHandlerFactory : IHttpHandlerFactory
{
	private static HashSet<string> _ignorePages = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "/pwa.asmx", "/view.asmx", "/winproj.asmx", "rules.asmx", "/exchangesync.asmx" };

	public virtual IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated)
	{
		IHttpHandler httpHandler = null;
		try
		{
			string empty = string.Empty;
			string text = HttpUtility.UrlDecode(url);
			if (context != null && context.Request != null && text.StartsWith(context.Request.ApplicationPath))
			{
				empty = text.Substring(text.LastIndexOf("/"));
				if (File.Exists(pathTranslated) || (_ignorePages.Contains(empty) && requestType.Equals("GET", StringComparison.OrdinalIgnoreCase)))
				{
					WebServiceHandlerFactory webServiceHandlerFactory = new WebServiceHandlerFactory();
					return webServiceHandlerFactory.GetHandler(context, context.Request.RequestType, url, pathTranslated);
				}
				return new PSIForwarderHandler();
			}
			throw new ArgumentException("url");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1635088238u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex);
			throw new HttpException("PSIForwarderHandlerFactory", ex);
		}
	}

	public virtual void ReleaseHandler(IHttpHandler handler)
	{
	}
}
