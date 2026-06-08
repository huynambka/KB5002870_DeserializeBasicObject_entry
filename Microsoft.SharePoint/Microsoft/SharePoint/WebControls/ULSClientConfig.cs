using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002249 RID: 8777
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ULSClientConfig : SPControl
	{
		// Token: 0x06015821 RID: 88097 RVA: 0x00842F50 File Offset: 0x00841150
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ULSClientConfig Control Render"))
			{
				if (ULSClientConfig.ReportingEnabled)
				{
					output.Write("<script type=\"text/javascript\">");
					output.Write(ULSClientConfig.GetULSScriptObject());
					output.Write("</script>");
				}
			}
		}

		// Token: 0x06015822 RID: 88098 RVA: 0x00842FAC File Offset: 0x008411AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs eventArgs)
		{
			this.Page.Items["ULSClientConfig"] = true;
			base.OnInit(eventArgs);
		}

		// Token: 0x06015823 RID: 88099 RVA: 0x00842FD0 File Offset: 0x008411D0
		internal static string GetULSScriptObject()
		{
			return string.Format(CultureInfo.InvariantCulture, "var ULS;if (!ULS) ULS=new Object();ULS.enable=true;ULS.Correlation=\"{0}\";", new object[] { ULS.CorrelationGetVisibleID() });
		}

		// Token: 0x17006629 RID: 26153
		// (get) Token: 0x06015824 RID: 88100 RVA: 0x00843004 File Offset: 0x00841204
		internal static bool ReportingEnabled
		{
			get
			{
				SPDiagnosticsService local = SPDiagnosticsService.Local;
				return local.ScriptErrorReportingEnabled && local.ErrorReportingEnabled && (!local.ScriptErrorReportingRequireAuth || SPUtilityInternal.IsUserAuthenticated);
			}
		}
	}
}
