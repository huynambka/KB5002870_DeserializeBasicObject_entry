using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsEvent : WebControl
{
	public string QueryStringValueName { get; set; }

	public string EventUrlTemplate { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		HttpContext current = HttpContext.Current;
		if (!string.IsNullOrEmpty(QueryStringValueName) && current != null)
		{
			SPWeb sPWeb = SPControl.TryGetContextWeb(current);
			string value = SPRequestParameterUtility.GetValue<string>(current.Request, QueryStringValueName);
			string text = SPUrlUtility.CombineUrl(sPWeb.Url, string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString(EventUrlTemplate, "core", sPWeb.Language), new object[1] { SPHttpUtility.UrlKeyValueEncode(value) }));
			try
			{
				SPAnalyticsUsageEntry.LogAnalyticsEvent(1, text, sPWeb.Site);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2209752u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AnalyticsEvent failed to log visit to: {0}. Exception: {1}", text, ex);
			}
		}
		base.Render(output);
	}
}
