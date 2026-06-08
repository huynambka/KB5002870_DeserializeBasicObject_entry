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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002207 RID: 8711
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AnalyticsEvent : WebControl
	{
		// Token: 0x06015653 RID: 87635 RVA: 0x0083AD9F File Offset: 0x00838F9F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x170065BA RID: 26042
		// (get) Token: 0x06015654 RID: 87636 RVA: 0x0083ADA8 File Offset: 0x00838FA8
		// (set) Token: 0x06015655 RID: 87637 RVA: 0x0083ADB0 File Offset: 0x00838FB0
		public string QueryStringValueName { get; set; }

		// Token: 0x170065BB RID: 26043
		// (get) Token: 0x06015656 RID: 87638 RVA: 0x0083ADB9 File Offset: 0x00838FB9
		// (set) Token: 0x06015657 RID: 87639 RVA: 0x0083ADC1 File Offset: 0x00838FC1
		public string EventUrlTemplate { get; set; }

		// Token: 0x06015658 RID: 87640 RVA: 0x0083ADCC File Offset: 0x00838FCC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			HttpContext httpContext = HttpContext.Current;
			if (!string.IsNullOrEmpty(this.QueryStringValueName) && httpContext != null)
			{
				SPWeb spweb = SPControl.TryGetContextWeb(httpContext);
				string value = SPRequestParameterUtility.GetValue<string>(httpContext.Request, this.QueryStringValueName);
				string text = SPUrlUtility.CombineUrl(spweb.Url, string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString(this.EventUrlTemplate, "core", spweb.Language), new object[] { SPHttpUtility.UrlKeyValueEncode(value) }));
				try
				{
					SPAnalyticsUsageEntry.LogAnalyticsEvent(1, text, spweb.Site);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(2209752U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AnalyticsEvent failed to log visit to: {0}. Exception: {1}", new object[] { text, ex });
				}
			}
			base.Render(output);
		}
	}
}
