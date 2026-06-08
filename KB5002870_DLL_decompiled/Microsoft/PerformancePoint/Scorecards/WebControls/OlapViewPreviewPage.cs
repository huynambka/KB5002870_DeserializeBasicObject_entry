using System;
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

public class OlapViewPreviewPage : LayoutsPageBase
{
	protected override void CreateChildControls()
	{
		ServerUtils.SetThreadCultures();
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		if (((Page)this).IsPostBack)
		{
			return;
		}
		Control control = ((Control)(object)this).FindControl("mainBody");
		if (control == null)
		{
			return;
		}
		string text = ((Page)this).Request.QueryString["fcoLoc"];
		RepositoryLocation val = RepositoryLocation.CreateFromUriString(text);
		string text2 = ((Page)this).Request.QueryString["viewType"];
		string text3 = ((Page)this).Request.QueryString["width"];
		string text4 = ((Page)this).Request.QueryString["height"];
		string text5 = ((Page)this).Request.QueryString["nav"];
		string text6 = ((Page)this).Request.QueryString["isDesigner"];
		string text7 = ((Page)this).Request.QueryString["page"];
		if (!RepositoryLocation.IsNullOrEmpty(val))
		{
			try
			{
				string renderControlPreview = BIMonitoringServiceApplicationProxy.Default.GetRenderControlPreview(val, text2, text3, text4, text5, text6, text7);
				LiteralControl child = new LiteralControl(renderControlPreview);
				control.Controls.Add(child);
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

	private void Page_Load(object sender, EventArgs e)
	{
		ServerUtils.SetThreadCultures();
		if (((Page)this).Header != null)
		{
			string absoluteUri = SPAlternateUrl.ContextUri.AbsoluteUri;
			absoluteUri = absoluteUri.Substring(0, absoluteUri.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1);
			if (HttpContext.Current.Items[absoluteUri] == null)
			{
				HttpContext.Current.Items[absoluteUri] = absoluteUri;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var g_resFolder=\"" + absoluteUri + "\";");
				ScriptControl child = new ScriptControl(stringBuilder.ToString());
				((Page)this).Header.Controls.Add(child);
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)this).Load += Page_Load;
	}
}
