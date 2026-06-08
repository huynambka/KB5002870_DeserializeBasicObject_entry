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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C1 RID: 8897
	public class HelpPanel : UserControl
	{
		// Token: 0x170067F2 RID: 26610
		// (get) Token: 0x06015D6F RID: 89455 RVA: 0x0085DCAC File Offset: 0x0085BEAC
		protected SPWeb Web
		{
			get
			{
				if (this.spWeb == null)
				{
					this.spWeb = SPContext.Current.Web;
				}
				return this.spWeb;
			}
		}

		// Token: 0x170067F3 RID: 26611
		// (get) Token: 0x06015D70 RID: 89456 RVA: 0x0085DCCC File Offset: 0x0085BECC
		protected SPUser User
		{
			get
			{
				if (this.spUser == null)
				{
					this.spUser = this.Web.CurrentUser;
				}
				return this.spUser;
			}
		}

		// Token: 0x170067F4 RID: 26612
		// (get) Token: 0x06015D71 RID: 89457 RVA: 0x0085DCF0 File Offset: 0x0085BEF0
		public string HelpPanelHiddenInputUsageContext
		{
			get
			{
				string text2;
				try
				{
					string text = this.BuildQueryContext();
					text2 = SPHttpUtility.HtmlEncode(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5572489U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.VerboseEx, "An error occured while querying context." + ex.Message);
					text2 = string.Empty;
				}
				return text2;
			}
		}

		// Token: 0x170067F5 RID: 26613
		// (get) Token: 0x06015D72 RID: 89458 RVA: 0x0085DD4C File Offset: 0x0085BF4C
		public string HelpPanelHiddenSearchEndpoint
		{
			get
			{
				return SPHttpUtility.HtmlEncode(SPFarm.Local.Services.GetValue<SPWebService>().CommunitySearchUrl);
			}
		}

		// Token: 0x06015D73 RID: 89459 RVA: 0x0085DD68 File Offset: 0x0085BF68
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			CssRegistration.Register(this, "helppanel.css", false, true);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelTopRecommendTitleId='{0}';", new object[] { this.TopRecommendTitle.ClientID });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchResultTitleId='{0}';", new object[] { this.SearchResultTitle.ClientID });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelTopRecommendPanelId='{0}';", new object[] { this.TopRecommendPanel.ClientID });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchResultPanelPanelId='{0}';", new object[] { this.SearchResultPanel.ClientID });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_HelpPanelSearchBoxId='{0}';", new object[] { this.HelpPanelSearchTextBox.ClientID });
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(HelpPanel), "clientIdsForHelpPanel", stringBuilder.ToString());
			ScriptLink.RegisterOnDemand(this.Page, "helppanel.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "SP.RequestExecutor.js", false);
			this.HelpPanelSearchTextBox.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'helpPanelSearchOnFocus', '{0}')", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.HelpPanelSearchTextBox.ClientID) }));
			this.HelpPanelSearchTextBox.Attributes.Add("onblur", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'helpPanelSearchOnBlur', '{0}')", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.HelpPanelSearchTextBox.ClientID) }));
			this.HelpPanelCloseButton.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "EnsureScriptParams('helppanel.js', 'closeHelpPanel', '{0}'); return false;", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.HelpPanelSearchTextBox.ClientID) }));
			this.CreateGoCommunitySection();
			this.ShowNewHelpNotification();
		}

		// Token: 0x06015D74 RID: 89460 RVA: 0x0085DF6C File Offset: 0x0085C16C
		private void ShowNewHelpNotification()
		{
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpPanel) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpNotification);
			if (flag)
			{
				if (SPUtility.IsRightToLeft(this.Web, (uint)CultureInfo.CurrentUICulture.LCID))
				{
					this.NotificationArrow.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/NotificationUpRight.png";
				}
				if (base.Request.Cookies["HelpNotification"] == null)
				{
					string text = "__ShowNewHelpNotification__";
					if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, text))
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("\r\nif (_spBodyOnLoadFunctionNames != null)\r\n{\r\n    _spBodyOnLoadFunctionNames.push('ShowNewHelpNotification');\r\n}\r\n\r\nfunction ShowNewHelpNotification()\r\n{\r\n    EnsureScriptParams('helppanel.js', 'helpPanelShowNotificationPanel');\r\n}");
						SPPageContentManager.RegisterClientScriptBlock(this, base.GetType(), text, stringBuilder.ToString());
					}
				}
			}
		}

		// Token: 0x06015D75 RID: 89461 RVA: 0x0085E028 File Offset: 0x0085C228
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOHelpPanel))
			{
				this.Visible = false;
			}
		}

		// Token: 0x06015D76 RID: 89462 RVA: 0x0085E054 File Offset: 0x0085C254
		private void CreateGoCommunitySection()
		{
			this.language = Thread.CurrentThread.CurrentUICulture.Name;
			string o365CommunityUrl = SPFarm.Local.Services.GetValue<SPWebService>().O365CommunityUrl;
			string officeSupportUrl = SPFarm.Local.Services.GetValue<SPWebService>().OfficeSupportUrl;
			string text = string.Format(CultureInfo.InvariantCulture, o365CommunityUrl, new object[] { this.language });
			string text2 = string.Format(CultureInfo.InvariantCulture, officeSupportUrl, new object[] { this.language });
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			string text3 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_ResultGoCommunityTitleText"));
			string text4 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_CommunityText"));
			string text5 = string.Concat(new string[]
			{
				"<a target=\"_blank\" onclick=\"javascript:helpPanelCommunityLinkClicked();\" href=\"",
				SPHttpUtility.HtmlUrlAttributeEncode(text),
				"\">",
				text4,
				"</a>"
			});
			string text6 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { text5 });
			htmlGenericControl.InnerHtml = text6;
			htmlGenericControl.Attributes.Add("ID", "SearchResultGoCommunitySection");
			htmlGenericControl.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			text3 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_NoResultGoCommunityTitleText"));
			text4 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_CommunityText"));
			text5 = string.Concat(new string[]
			{
				"<a target=\"_blank\" onclick=\"javascript:helpPanelCommunityLinkClicked();\" href=\"",
				SPHttpUtility.HtmlUrlAttributeEncode(text),
				"\">",
				text4,
				"</a>"
			});
			text6 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { text5 });
			htmlGenericControl2.InnerHtml = text6;
			htmlGenericControl2.Attributes.Add("ID", "HPNoResultSection");
			htmlGenericControl2.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
			text3 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_SearchFailTitleText"));
			text4 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "helpPanel_SearchFailText"));
			text5 = string.Concat(new string[]
			{
				"<a target=\"_blank\" href=\"",
				SPHttpUtility.HtmlUrlAttributeEncode(text2),
				"\">",
				text4,
				"</a>"
			});
			text6 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { text5 });
			htmlGenericControl3.InnerHtml = text6;
			htmlGenericControl3.Attributes.Add("ID", "HPSearchFailSection");
			htmlGenericControl3.Attributes.Add("class", "ms-HelpPanel-NoResultSection noindex");
			this.MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl);
			this.MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl2);
			this.MainPanel.ContentTemplateContainer.Controls.Add(htmlGenericControl3);
		}

		// Token: 0x06015D77 RID: 89463 RVA: 0x0085E398 File Offset: 0x0085C598
		private string BuildQueryContext()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (SPFarm.Local.BuildVersion != null)
			{
				string text = SPFarm.Local.BuildVersion.Major.ToString(CultureInfo.InvariantCulture);
				stringBuilder.Append(HelpPanel.BuildContextEntry("pv", text));
				stringBuilder.Append(" AND ");
			}
			if (this.Web != null)
			{
				string webTemplate = this.Web.WebTemplate;
				stringBuilder.Append(HelpPanel.BuildContextEntry("st", webTemplate));
				stringBuilder.Append(" AND ");
			}
			if (SPAlternateUrl.ContextUri != null)
			{
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				FileInfo fileInfo = new FileInfo(absolutePath);
				string name = fileInfo.Name;
				stringBuilder.Append(HelpPanel.BuildContextEntry("pn", name));
				stringBuilder.Append(" AND ");
			}
			this.language = Thread.CurrentThread.CurrentUICulture.Name;
			stringBuilder.Append(HelpPanel.BuildContextEntry("ln", this.language));
			stringBuilder.Append(" AND ");
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (this.Web != null && this.Web.WebPartManager != null)
			{
				WebPartZoneCollection zones = this.Web.WebPartManager.Zones;
				foreach (object obj in zones)
				{
					global::System.Web.UI.WebControls.WebParts.WebPartZone webPartZone = (global::System.Web.UI.WebControls.WebParts.WebPartZone)obj;
					WebPartCollection webParts = webPartZone.WebParts;
					foreach (object obj2 in webParts)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj2;
						if (!webPart.Hidden)
						{
							string name2 = webPart.GetType().Name;
							if (!list.Contains(name2))
							{
								list.Add(name2);
							}
							ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
							HashSet<string> hashSet = new HashSet<string>();
							if (listViewWebPart != null && listViewWebPart.List != null)
							{
								string text2 = listViewWebPart.List.BaseTemplate.ToString();
								if (!string.IsNullOrWhiteSpace(text2))
								{
									hashSet.Add(text2);
								}
							}
							BaseXsltDataWebPart baseXsltDataWebPart = webPart as BaseXsltDataWebPart;
							if (baseXsltDataWebPart != null && baseXsltDataWebPart.SPList != null)
							{
								string text3 = baseXsltDataWebPart.SPList.BaseTemplate.ToString();
								if (!string.IsNullOrWhiteSpace(text3))
								{
									hashSet.Add(text3);
								}
							}
							list2.AddRange(hashSet);
						}
					}
				}
				stringBuilder.Append(HelpPanel.BuildContextEntry("wp", list));
				stringBuilder.Append(" AND ");
				stringBuilder.Append(HelpPanel.BuildContextEntry("lt", list2));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06015D78 RID: 89464 RVA: 0x0085E69C File Offset: 0x0085C89C
		internal static string BuildContextEntry(string name, string value)
		{
			return HelpPanel.BuildContextEntry(name, new List<string> { value });
		}

		// Token: 0x06015D79 RID: 89465 RVA: 0x0085E6C0 File Offset: 0x0085C8C0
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
			foreach (string text in values)
			{
				stringBuilder.Append(name);
				stringBuilder.Append(":\"");
				stringBuilder.Append(text);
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

		// Token: 0x0400E089 RID: 57481
		private const string HelpNotificationCookie = "HelpNotification";

		// Token: 0x0400E08A RID: 57482
		private const string ProductVersion = "pv";

		// Token: 0x0400E08B RID: 57483
		private const string Language = "ln";

		// Token: 0x0400E08C RID: 57484
		private const string UserRole = "ur";

		// Token: 0x0400E08D RID: 57485
		private const string PageName = "pn";

		// Token: 0x0400E08E RID: 57486
		private const string WebpartName = "wp";

		// Token: 0x0400E08F RID: 57487
		private const string ListTemplateName = "lt";

		// Token: 0x0400E090 RID: 57488
		private const string SiteTemplateName = "st";

		// Token: 0x0400E091 RID: 57489
		private string language;

		// Token: 0x0400E092 RID: 57490
		private SPWeb spWeb;

		// Token: 0x0400E093 RID: 57491
		private SPUser spUser;

		// Token: 0x0400E094 RID: 57492
		protected HtmlTextArea HelpPanelSearchTextBox;

		// Token: 0x0400E095 RID: 57493
		protected Label TopRecommendTitle;

		// Token: 0x0400E096 RID: 57494
		protected Label SearchResultTitle;

		// Token: 0x0400E097 RID: 57495
		protected UpdatePanel MainPanel;

		// Token: 0x0400E098 RID: 57496
		protected UpdatePanel TopRecommendPanel;

		// Token: 0x0400E099 RID: 57497
		protected UpdatePanel SearchResultPanel;

		// Token: 0x0400E09A RID: 57498
		protected ImageButton HelpPanelCloseButton;

		// Token: 0x0400E09B RID: 57499
		protected ImageButton HoverCloseButton;

		// Token: 0x0400E09C RID: 57500
		protected ImageButton NotificationCloseButton;

		// Token: 0x0400E09D RID: 57501
		protected ImageButton NotificationArrow;
	}
}
