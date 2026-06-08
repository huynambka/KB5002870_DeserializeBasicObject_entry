using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ULSClientConfig : SPControl
{
	internal static bool ReportingEnabled
	{
		get
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (local.ScriptErrorReportingEnabled && local.ErrorReportingEnabled)
			{
				if (local.ScriptErrorReportingRequireAuth)
				{
					return SPUtilityInternal.IsUserAuthenticated;
				}
				return true;
			}
			return false;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ULSClientConfig Control Render"))
		{
			if (ReportingEnabled)
			{
				output.Write("<script type=\"text/javascript\">");
				output.Write(GetULSScriptObject());
				output.Write("</script>");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs eventArgs)
	{
		Page.Items["ULSClientConfig"] = true;
		base.OnInit(eventArgs);
	}

	internal static string GetULSScriptObject()
	{
		return string.Format(CultureInfo.InvariantCulture, "var ULS;if (!ULS) ULS=new Object();ULS.enable=true;ULS.Correlation=\"{0}\";", new object[1] { ULS.CorrelationGetVisibleID() });
	}
}
