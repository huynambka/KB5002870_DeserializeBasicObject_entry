using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

public class HelpPanel : UserControl
{
	private const string HelpNotificationCookie = "HelpNotification";

	private const string ProductVersion = "pv";

	private const string Language = "ln";

	private const string UserRole = "ur";

	private const string PageName = "pn";

	private const string WebpartName = "wp";

	private const string ListTemplateName = "lt";

	private const string SiteTemplateName = "st";

	private string language;

	private SPWeb spWeb;

	private SPUser spUser;

	protected HtmlTextArea HelpPanelSearchTextBox;

	protected Label TopRecommendTitle;

	protected Label SearchResultTitle;

	protected UpdatePanel MainPanel;

	protected UpdatePanel TopRecommendPanel;

	protected UpdatePanel SearchResultPanel;

	protected ImageButton HelpPanelCloseButton;

	protected ImageButton HoverCloseButton;

	protected ImageButton NotificationCloseButton;

	protected ImageButton NotificationArrow;

	protected SPWeb Web
	{
		get
		{
			if (spWeb == null)
			{
				spWeb = SPContext.Current.Web;
			}
			return spWeb;
		}
	}

	protected SPUser User
	{
		get
		{
			if (spUser == null)
			{
				spUser = Web.CurrentUser;
			}
			return spUser;
		}
	}

	public string HelpPanelHiddenInputUsageContext
	{
		get
		{
			try
			{
				string valueToEncode = BuildQueryContext();
				return SPHttpUtility.HtmlEncode(valueToEncode);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5572489u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "An error occured while querying context." + ex.Message);
				return string.Empty;
			}
		}
	}

	public string HelpPanelHiddenSearchEndpoint => SPHttpUtility.HtmlEncode(SPFarm.Local.Services.GetValue<SPWebService>().CommunitySearchUrl);

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register(this, "helppanel.css", enableTheming: false, bDelayLoad: true);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelTopRecommendTitleId='{0}';", new object[1] { TopRecommendTitle.ClientID });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchResultTitleId='{0}';", new object[1] { SearchResultTitle.ClientID });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelTopRecommendPanelId='{0}';", new object[1] { TopRecommendPanel.ClientID });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchResultPanelPanelId='{0}';", new object[1] { SearchResultPanel.ClientID });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchBoxId='{0}';", new object[1] { HelpPanelSearchTextBox.ClientID });
		SPPageContentManager.RegisterStartupScript(Page, typeof(HelpPanel), "clientIdsForHelpPanel", stringBuilder.ToString());
		ScriptLink.RegisterOnDemand(Page, "helppanel.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "SP.RequestExecutor.js", localizable: false);
		HelpPanelSearchTextBox.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'helpPanelSearchOnFocus', '{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(HelpPanelSearchTextBox.ClientID) }));
		HelpPanelSearchTextBox.Attributes.Add("onblur", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'helpPanelSearchOnBlur', '{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(HelpPanelSearchTextBox.ClientID) }));
		HelpPanelCloseButton.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'closeHelpPanel', '{0}'); return false;", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(HelpPanelSearchTextBox.ClientID) }));
		CreateGoCommunitySection();
		ShowNewHelpNotification();
	}

	private void ShowNewHelpNotification()
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpPanel) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpNotification))
		{
			return;
		}
		if (SPUtility.IsRightToLeft(Web, (uint)CultureInfo.CurrentUICulture.LCID))
		{
			NotificationArrow.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/NotificationUpRight.png";
		}
		HttpCookie httpCookie = base.Request.Cookies["HelpNotification"];
		if (httpCookie == null)
		{
			string key = "__ShowNewHelpNotification__";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, key))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\nif (_spBodyOnLoadFunctionNames != null)\r\n{\r\n    _spBodyOnLoadFunctionNames.push('ShowNewHelpNotification');\r\n}\r\n\r\nfunction ShowNewHelpNotification()\r\n{\r\n    EnsureScriptParams('helppanel.js', 'helpPanelShowNotificationPanel');\r\n}");
				SPPageContentManager.RegisterClientScriptBlock(this, GetType(), key, stringBuilder.ToString());
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpPanel))
		{
			Visible = false;
		}
	}

	private void CreateGoCommunitySection()
	{
		language = Thread.CurrentThread.CurrentUICulture.Name;
		string o365CommunityUrl = SPFarm.Local.Services.GetValue<SPWebService>().O365CommunityUrl;
		string officeSupportUrl = SPFarm.Local.Services.GetValue<SPWebService>().OfficeSupportUrl;
		string urlAttributeToEncode = string.Format(CultureInfo.InvariantCulture, o365CommunityUrl, new object[1] { language });
		string urlAttributeToEncode2 = string.Format(CultureInfo.InvariantCulture, officeSupportUrl, new object[1] { language });
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		string format = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_ResultGoCommunityTitleText"));
		string text = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_CommunityText"));
		string text2 = "<a target=\"_blank\" onclick=\"javascript:helpPanelCommunityLinkClicked();\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode) + "\">" + text + "</a>";
		string innerHtml = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 });
		htmlGenericControl.InnerHtml = innerHtml;
		htmlGenericControl.Attributes.Add("ID", "SearchResultGoCommunitySection");
		htmlGenericControl.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		format = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_NoResultGoCommunityTitleText"));
		text = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_CommunityText"));
		text2 = "<a target=\"_blank\" onclick=\"javascript:helpPanelCommunityLinkClicked();\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode) + "\">" + text + "</a>";
		innerHtml = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 });
		htmlGenericControl2.InnerHtml = innerHtml;
		htmlGenericControl2.Attributes.Add("ID", "HPNoResultSection");
		htmlGenericControl2.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
		format = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_SearchFailTitleText"));
		text = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_SearchFailText"));
		text2 = "<a target=\"_blank\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode2) + "\">" + text + "</a>";
		innerHtml = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 });
		htmlGenericControl3.InnerHtml = innerHtml;
		htmlGenericControl3.Attributes.Add("ID", "HPSearchFailSection");
		htmlGenericControl3.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
		MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl);
		MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl2);
		MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl3);
	}

	private string BuildQueryContext()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (SPFarm.Local.BuildVersion != null)
		{
			string value = SPFarm.Local.BuildVersion.Major.ToString(CultureInfo.InvariantCulture);
			stringBuilder.Append(BuildContextEntry("pv", value));
			stringBuilder.Append(" AND ");
		}
		if (Web != null)
		{
			string webTemplate = Web.WebTemplate;
			stringBuilder.Append(BuildContextEntry("st", webTemplate));
			stringBuilder.Append(" AND ");
		}
		if (SPAlternateUrl.ContextUri != null)
		{
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			FileInfo fileInfo = new FileInfo(absolutePath);
			string name = fileInfo.Name;
			stringBuilder.Append(BuildContextEntry("pn", name));
			stringBuilder.Append(" AND ");
		}
		language = Thread.CurrentThread.CurrentUICulture.Name;
		stringBuilder.Append(BuildContextEntry("ln", language));
		stringBuilder.Append(" AND ");
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (Web != null && Web.WebPartManager != null)
		{
			WebPartZoneCollection zones = Web.WebPartManager.Zones;
			foreach (System.Web.UI.WebControls.WebParts.WebPartZone item in zones)
			{
				WebPartCollection webParts = item.WebParts;
				foreach (System.Web.UI.WebControls.WebParts.WebPart item2 in webParts)
				{
					if (item2.Hidden)
					{
						continue;
					}
					string name2 = item2.GetType().Name;
					if (!list.Contains(name2))
					{
						list.Add(name2);
					}
					ListViewWebPart listViewWebPart = item2 as ListViewWebPart;
					HashSet<string> hashSet = new HashSet<string>();
					if (listViewWebPart != null && listViewWebPart.List != null)
					{
						string text = listViewWebPart.List.BaseTemplate.ToString();
						if (!string.IsNullOrWhiteSpace(text))
						{
							hashSet.Add(text);
						}
					}
					if (item2 is BaseXsltDataWebPart { SPList: not null } baseXsltDataWebPart)
					{
						string text2 = baseXsltDataWebPart.SPList.BaseTemplate.ToString();
						if (!string.IsNullOrWhiteSpace(text2))
						{
							hashSet.Add(text2);
						}
					}
					list2.AddRange(hashSet);
				}
			}
			stringBuilder.Append(BuildContextEntry("wp", list));
			stringBuilder.Append(" AND ");
			stringBuilder.Append(BuildContextEntry("lt", list2));
		}
		return stringBuilder.ToString();
	}

	internal static string BuildContextEntry(string name, string value)
	{
		List<string> list = new List<string>();
		list.Add(value);
		return BuildContextEntry(name, list);
	}

	internal static string BuildContextEntry(string name, List<string> values)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (values.Count > 0 && (name == "wp" || name == "lt"))
		{
			values.Add("Any");
		}
		else if (values.Count == 0)
		{
			values.Add("None");
		}
		values.Add("NA");
		int num = 0;
		int count = values.Count;
		stringBuilder.Append('(');
		foreach (string value in values)
		{
			stringBuilder.Append(name);
			stringBuilder.Append(":\"");
			stringBuilder.Append(value);
			if (num != count - 1)
			{
				stringBuilder.Append("\" OR ");
			}
			else
			{
				stringBuilder.Append("\")");
			}
			num++;
		}
		return stringBuilder.ToString();
	}
}
