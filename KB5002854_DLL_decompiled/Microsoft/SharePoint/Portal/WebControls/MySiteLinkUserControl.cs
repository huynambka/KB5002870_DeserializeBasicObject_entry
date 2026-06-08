using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MySiteLinkUserControl : UserControl, IDesignTimeHtmlProvider
{
	protected Literal hlMySiteSpacerPrefix;

	protected Literal hlMySiteSpacerSuffix;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SetControl();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
	}

	protected void SetControl()
	{
		if (Page.IsCallback)
		{
			return;
		}
		SPServiceContext current = SPServiceContext.Current;
		try
		{
			if (current == (SPServiceContext)null || !UserProfileApplicationProxy.IsAvailable(current))
			{
				Visible = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593954u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MySiteLinkUserControl: Error initializing data: {0}.", ex);
			Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		SetControl();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		Render(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}
}
