using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharePointForm : HtmlForm
{
	private static readonly Guid SupportPoundPercentKillSwitchId = new Guid("B233E711-735F-459C-B3FE-83124AE8C93F");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (new SPMonitoredScope("SharePointForm Control Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (("POST" == Page.Request.HttpMethod && string.IsNullOrEmpty(base.Action) && "1" == SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "__MINIMALDOWNLOAD", SPRequestParameterSource.Form)) || ("GET" == Page.Request.HttpMethod && string.IsNullOrEmpty(base.Action) && SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "AjaxDelta", "1", StringComparison.OrdinalIgnoreCase)))
			{
				if (HttpContext.Current.PreviousHandler == null)
				{
					base.Action = HttpContext.Current.Request.RawUrl;
				}
				else
				{
					SPWeb web = SPContext.Current.Web;
					if (web == null)
					{
						base.Action = HttpContext.Current.Request.RawUrl;
					}
					else
					{
						StringBuilder stringBuilder = new StringBuilder(HttpContext.Current.Request.CurrentExecutionFilePath);
						int num = HttpContext.Current.Request.RawUrl.IndexOf('?');
						if (num != -1)
						{
							stringBuilder.Append(HttpContext.Current.Request.RawUrl.Substring(num));
						}
						if (stringBuilder.ToString().StartsWith("/" + SPUtility.ContextLayoutsFolder, StringComparison.OrdinalIgnoreCase))
						{
							base.Action = SPUrlUtility.CombineUrl(web.Url, stringBuilder.ToString());
						}
					}
				}
			}
			else if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercentKillSwitchId, "2/06/2017", "Support PoundPercent for ASP.net action", SPResourcePathFlight.FlightId.SupportPoundHash2) && string.IsNullOrEmpty(base.Action))
			{
				string text = HttpContext.Current.Request.RawUrl;
				int num2 = text.IndexOf('?');
				string text2 = string.Empty;
				if (num2 > 0)
				{
					text2 = text.Substring(num2);
					text = text.Substring(0, num2);
				}
				if (text.IndexOf('%') > 0 || text.IndexOf('#') > 0)
				{
					text = text.Replace("%", "%25");
					text = text.Replace("#", "%23");
					base.Action = text + text2;
				}
			}
			base.Render(output);
		}
	}
}
