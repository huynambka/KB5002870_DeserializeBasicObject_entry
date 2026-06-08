using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class OlapViewPreviewPage15 : LayoutsPageBase
{
	public ClientWebPart clientWebPart;

	private static void InsertMessage(Control mainBody, string message, string loggerMessage)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div class=\"ed\"><div class=\"et\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(message));
		stringBuilder.Append("</div></div>");
		htmlGenericControl.InnerHtml = stringBuilder.ToString();
		mainBody.Controls.Add(htmlGenericControl);
		Logger.Warn((object)loggerMessage);
	}

	protected override void OnInit(EventArgs e)
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		string text = ((Page)this).Request.QueryString["fcoLoc"];
		RepositoryLocation val = RepositoryLocation.CreateFromUriString(text);
		string text2 = ((Page)this).Request.QueryString["viewType"];
		string text3 = ((Page)this).Request.QueryString["width"];
		string text4 = ((Page)this).Request.QueryString["height"];
		string text5 = ((Page)this).Request.QueryString["nav"];
		string text6 = ((Page)this).Request.QueryString["isDesigner"];
		string text7 = ((Page)this).Request.QueryString["page"];
		if (((Page)this).IsPostBack)
		{
			return;
		}
		clientWebPart.PercentageOfPageHeight = 100;
		clientWebPart.PercentageOfPageWidth = 100;
		clientWebPart.IsTitleLink = false;
		clientWebPart.IsOpenInNewWindow = true;
		clientWebPart.SkipUIVersionRenderCheck = true;
		if (((Page)this).Header != null)
		{
			string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
			absoluteUri = absoluteUri.Substring(0, absoluteUri.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1);
			if (HttpContext.Current.Items[absoluteUri] == null)
			{
				HttpContext.Current.Items[absoluteUri] = absoluteUri;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var g_resFolder=\"" + ServerUrl.Images + "\";");
				ScriptControl child = new ScriptControl(stringBuilder.ToString());
				((Page)this).Header.Controls.Add(child);
			}
		}
		Control control = ((Page)this).Master.FindControl("PlaceHolderMain");
		PlaceholderHider.HideSuperfluousPlaceholders(((Page)this).Master.Controls, new List<string> { "PlaceHolderAdditionalPageHead", "PlaceHolderMain" });
		if (control == null)
		{
			return;
		}
		if (!RepositoryLocation.IsNullOrEmpty(val))
		{
			try
			{
				string renderControlPreview = BIMonitoringServiceApplicationProxy.Default.GetRenderControlPreview(val, text2, text3, text4, text5, text6, text7);
				LiteralControl literalControl = new LiteralControl(renderControlPreview);
				LiteralControl child2 = new LiteralControl(ClientWebPart.GetProgressIndicatorForLiteralControlHidden(literalControl.ID, hidden: true));
				control.Controls.Add(literalControl);
				control.Controls.Add(child2);
				return;
			}
			catch (TimeoutException)
			{
				string text8 = InternalHelper.GetString("AnalyticPreview.QueryTimeout");
				string loggerMessage = string.Format(CultureInfo.CurrentCulture, InternalHelper.GetString("EventLog_Warn_QueryTimeout"), new object[2] { text8, val.ItemUrl });
				InsertMessage(control, text8, loggerMessage);
				return;
			}
		}
		string message = string.Format(CultureInfo.CurrentCulture, InternalHelper.GetString("AnalyticPreview.GeneralError"), new object[1] { InternalHelper.GetString("InvalidParameter") });
		string loggerMessage2 = string.Format(CultureInfo.CurrentCulture, InternalHelper.GetString("EventLog_Warn_InvalidParameter"), new object[2]
		{
			"OlapViewPreview.aspx",
			InternalHelper.GetString("InvalidFcoID")
		});
		InsertMessage(control, message, loggerMessage2);
	}
}
