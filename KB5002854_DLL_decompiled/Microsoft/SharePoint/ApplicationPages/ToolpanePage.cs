using System;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ToolpanePage : WebPartPage
{
	protected override void OnInit(EventArgs e)
	{
		try
		{
			SPUtility.EnsureAuthentication();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(503399173u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "ToolpanePage: Authentication failed", new object[0]);
			throw;
		}
		((WebPartPage)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SecurityException();
		}
		((Control)this).OnLoad(e);
	}
}
