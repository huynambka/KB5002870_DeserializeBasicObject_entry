using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Help.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HelpSources : ToolBarMenuButton
{
	private uint m_lcid;

	private CultureInfo m_currCultureInfo;

	private List<string> m_helpCollections;

	private string m_activeHelpCollections;

	private string m_productHelpSearchUrl;

	private string m_productHelpMenuTitle;

	private string m_siteHelpSearchUrl;

	private string m_siteHelpMenuTitle;

	private string m_onlineHelpSearchUrl;

	private string m_onlineHelpMenuTitle;

	private string m_onlineHelpBrowseUrl;

	private string m_defaultSearchUrl;

	private string m_contextProductKeyword;

	private string m_contextSearchUrl;

	private string m_contextMenuTitle;

	private string m_defaultMenuTitle;

	private Label m_titleLabel;

	private StringBuilder m_helpItemParameters;

	private int m_titleMaxLength = 25;

	private bool m_helpContentsKeySeen;

	private static char[] unencodedChars = new char[12]
	{
		',', ' ', '\\', ';', '#', ':', '^', '.', '*', '@',
		'-', '/'
	};

	private static string DefaultHelpCollectionKey
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return "WSSEndUser";
			}
			return "HelpHome";
		}
	}

	private static string HelpContentsKey
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return "HelpContents";
			}
			return "HelpHome";
		}
	}

	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("HelpUIMenuButtonTitle", new object[0]));

	public override SPList List => null;

	protected override void OnInit(EventArgs e)
	{
		((ToolBarMenuButton)this).OnInit(e);
		m_currCultureInfo = CultureInfo.CurrentUICulture;
		if (m_currCultureInfo == null)
		{
			m_currCultureInfo = SPGlobal.ServerCulture;
		}
		m_lcid = (uint)m_currCultureInfo.LCID;
		m_lcid = HelpContextManager.GetOverriddenHelpLocale(m_lcid);
		m_titleLabel = new Label();
		m_defaultMenuTitle = SPResource.GetString("HelpUIMenuButtonTitle", new object[0]);
		m_helpItemParameters = new StringBuilder();
		m_helpContentsKeySeen = false;
		ProcessQueryString();
	}

	private void ProcessQueryString()
	{
		string text = SPHttpUtility.UrlPathDecode(SPHttpUtility.HtmlDecode(HttpContext.Current.Request.RawUrl), true);
		m_contextProductKeyword = SPUtility.GetUrlKeyValue(text, "Key");
		if (string.IsNullOrEmpty(m_contextProductKeyword))
		{
			m_contextProductKeyword = DefaultHelpCollectionKey;
		}
		m_contextProductKeyword = m_contextProductKeyword.Trim();
		if (string.IsNullOrEmpty(m_contextProductKeyword) || m_contextProductKeyword.Equals("NavBarHelpHome", StringComparison.OrdinalIgnoreCase) || m_contextProductKeyword.Equals("wssMain", StringComparison.OrdinalIgnoreCase) || m_contextProductKeyword.Equals("HelpHome"))
		{
			m_contextProductKeyword = DefaultHelpCollectionKey;
		}
		int num = m_contextProductKeyword.LastIndexOf('_');
		if (num > 0 && num < m_contextProductKeyword.Length)
		{
			m_contextProductKeyword = m_contextProductKeyword.Substring(0, num);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		((ToolBarMenuButton)this).OnPreRender(e);
		HelpContextManager.SetHelpSessionWeb();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			GetHelpItemData();
		});
		if (string.IsNullOrEmpty(m_contextMenuTitle))
		{
			m_contextMenuTitle = m_defaultMenuTitle;
		}
		if (!SPUtility.IsCompatibilityLevel15Up && m_contextMenuTitle.Length > m_titleMaxLength)
		{
			m_contextMenuTitle = m_contextMenuTitle.Substring(0, m_titleMaxLength - 3) + "...";
		}
		m_titleLabel.Text = SPHttpUtility.HtmlEncode(m_contextMenuTitle);
		if (string.IsNullOrEmpty(m_contextSearchUrl))
		{
			m_contextSearchUrl = m_defaultSearchUrl;
		}
		if (!string.IsNullOrEmpty(m_contextSearchUrl))
		{
			if (!m_helpContentsKeySeen)
			{
				string browseUrl = string.Format(CultureInfo.InvariantCulture, "help.aspx?Key={0}&Lcid={1}", new object[2] { HelpContentsKey, m_lcid });
				SaveHelpCollectionForClientJs(m_defaultMenuTitle, HelpContentsKey, browseUrl, m_defaultSearchUrl);
			}
			string text = m_helpItemParameters.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			if (!string.IsNullOrEmpty(text) && text.EndsWith(",", StringComparison.OrdinalIgnoreCase))
			{
				text = text.TrimEnd(',');
			}
			string format = "\r\n    var defaultSearchUrl = \"{0}\";\r\n    if(typeof(currentSearchUrl) != 'undefined'){{\r\n        currentSearchUrl = defaultSearchUrl;\r\n    }}\r\n    var menuTitleId = \"{1}\";\r\n    var helpItems = {{\r\n        {2}\r\n    }};\r\n    var contextProductKeyword = \"{3}\";\r\n    var defaultSearchTextOffline = \"{4}\";\r\n    var defaultSearchTextOnline = \"{5}\";\r\n";
			string text2 = string.Format(m_currCultureInfo, format, m_contextSearchUrl, m_titleLabel.ClientID, text, SPHttpUtility.EcmaScriptStringLiteralEncode(m_contextProductKeyword), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("HelpUIOfflineSearchDisabledText", new object[0])), SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("HelpUIDefaultSearchText", new object[0])));
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "HelpSourcesMenu"))
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "HelpSourcesMenu", text2);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((ToolBarMenuButton)this).CreateChildControls();
		((ToolBarMenuButton)this).MenuTemplateControl.LargeIconMode = false;
		((ToolBarMenuButton)this).MenuControl.HoverCellActiveCssClass = "ms-HPtopNavMenuActiveHover";
		((ToolBarMenuButton)this).MenuControl.HoverCellInActiveCssClass = "ms-HPtopNavMenuInActiveHover";
		((ToolBarMenuButton)this).MenuControl.MenuFormat = (MenuFormat)2;
		((WebControl)(object)((ToolBarMenuButton)this).MenuControl).Width = new Unit(30);
		((Control)(object)((ToolBarMenuButton)this).MenuControl).ID = "HelpSourcesMenu";
		((ToolBarMenuButton)this).MenuControl.UseShortId = true;
		((ToolBarMenuButton)this).MenuControl.MenuAlignment = (MenuAlignment)1;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			((ToolBarMenuButton)this).MenuControl.ArrowImageUrl = SPUtility.GetImagesRoot(SPContext.Current.Site) + "saarrow.png";
			((ToolBarMenuButton)this).MenuControl.Text = "";
			m_titleLabel.CssClass = "ms-HPtopNavTitle";
			((Control)(object)this).Controls.AddAt(0, m_titleLabel);
		}
		else
		{
			((Control)(object)((ToolBarMenuButton)this).MenuControl).Controls.Add(m_titleLabel);
		}
	}

	private void GetHelpItemData()
	{
		string[] array = null;
		string[] disabledHelpCollections = null;
		SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
		try
		{
			if (helpSessionSite != null)
			{
				disabledHelpCollections = HelpContextManager.GetSiteDisabledHelpCollections(helpSessionSite);
				array = HelpContextManager.GetSiteEnabledHelpCollections(helpSessionSite);
			}
		}
		finally
		{
			((IDisposable)helpSessionSite)?.Dispose();
		}
		if (array != null)
		{
			m_activeHelpCollections = string.Join(",", array);
		}
		else
		{
			m_activeHelpCollections = string.Empty;
		}
		Dictionary<string, MenuItemTemplate> siteHelpCollections = null;
		string text = null;
		if (string.Compare(HelpContextManager.ContextWebHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			text = GetSiteHelpCollections(array, disabledHelpCollections, out siteHelpCollections);
		}
		Dictionary<string, MenuItemTemplate> onlineProductHelpCollections = null;
		Dictionary<string, MenuItemTemplate> localProductHelpCollections = null;
		string text2 = null;
		string text3 = null;
		if (!string.IsNullOrEmpty(HelpContextManager.ProductHelpLibraryUrl))
		{
			string[] productHelpCollections = GetProductHelpCollections(array, disabledHelpCollections, siteHelpCollections, out onlineProductHelpCollections, out localProductHelpCollections);
			if (productHelpCollections != null && productHelpCollections.Length == 2)
			{
				text3 = productHelpCollections[0];
				text2 = productHelpCollections[1];
			}
		}
		m_helpCollections = new List<string>();
		string sectionSearchUrl = null;
		string sectionBrowseUrl = null;
		bool showTocLink = true;
		string versionedString;
		if (onlineProductHelpCollections != null && onlineProductHelpCollections.Count > 0 && !string.IsNullOrEmpty(text3))
		{
			versionedString = SPResource.GetVersionedString15("HelpUIMenuSectionTitleOfficeOnlineCollections", new object[0]);
			if (onlineProductHelpCollections.Count > 1)
			{
				m_onlineHelpMenuTitle = versionedString;
			}
			AddHelpCollectionsMenuSection(versionedString, text3, m_onlineHelpBrowseUrl, m_onlineHelpSearchUrl, onlineProductHelpCollections, showTocLink);
			showTocLink = false;
			m_defaultSearchUrl = m_onlineHelpSearchUrl;
			m_defaultMenuTitle = m_onlineHelpMenuTitle;
		}
		if (siteHelpCollections != null && !string.IsNullOrEmpty(text))
		{
			if ((onlineProductHelpCollections == null || onlineProductHelpCollections.Count == 0) && (localProductHelpCollections == null || localProductHelpCollections.Count == 0))
			{
				versionedString = SPResource.GetString("HelpUIMenuAllSectionCollectionsLabel", new object[0]);
			}
			else
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					((ToolBarMenuButton)this).AddMenuItemSeparator();
				}
				versionedString = SPResource.GetVersionedString15("HelpUIMenuSectionTitleSiteCollections", new object[0]);
			}
			if (siteHelpCollections.Count > 1)
			{
				m_siteHelpMenuTitle = versionedString;
			}
			AddHelpCollectionsMenuSection(versionedString, text, sectionBrowseUrl, m_siteHelpSearchUrl, siteHelpCollections, showTocLink);
			showTocLink = false;
			if (string.IsNullOrEmpty(m_defaultSearchUrl))
			{
				m_defaultSearchUrl = m_siteHelpSearchUrl;
				m_defaultMenuTitle = m_siteHelpMenuTitle;
			}
		}
		if (localProductHelpCollections == null || string.IsNullOrEmpty(text2))
		{
			return;
		}
		if ((onlineProductHelpCollections == null || onlineProductHelpCollections.Count == 0) && (siteHelpCollections == null || siteHelpCollections.Count == 0))
		{
			versionedString = SPResource.GetString("HelpUIMenuAllSectionCollectionsLabel", new object[0]);
		}
		else
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				((ToolBarMenuButton)this).AddMenuItemSeparator();
			}
			versionedString = SPResource.GetVersionedString15("HelpUIMenuSectionTitleLocalProductCollections", new object[0]);
		}
		if (localProductHelpCollections.Count > 1)
		{
			m_productHelpMenuTitle = versionedString;
		}
		AddHelpCollectionsMenuSection(versionedString, text2, sectionBrowseUrl, sectionSearchUrl, localProductHelpCollections, showTocLink);
		if (string.IsNullOrEmpty(m_defaultSearchUrl))
		{
			m_defaultSearchUrl = m_productHelpSearchUrl;
			m_defaultMenuTitle = m_productHelpMenuTitle;
		}
	}

	private string GetSiteHelpCollections(string[] enabledHelpCollections, string[] disabledHelpCollections, out Dictionary<string, MenuItemTemplate> siteHelpCollections)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		siteHelpCollections = new Dictionary<string, MenuItemTemplate>();
		StringBuilder stringBuilder = new StringBuilder();
		Uri uri = new Uri(HelpContextManager.ContextWebHelpUrl);
		if (!HelpContextManager.IsValidHelpLibraryUrl(uri))
		{
			return null;
		}
		SPQueryProvider val = new SPQueryProvider(uri, m_lcid);
		try
		{
			string[] array = new string[4] { "HelpCollectionProduct", "Title", "HelpCollectionOnlineBrowseUrl", "HelpCollectionOnlineSearchUrl" };
			try
			{
				DataTable enabledHelpCollections2 = val.GetEnabledHelpCollections(array, enabledHelpCollections, disabledHelpCollections);
				foreach (DataRow row in enabledHelpCollections2.Rows)
				{
					string text = row["Title"].ToString();
					string text2 = row["HelpCollectionProduct"].ToString();
					string text3 = row["HelpAssetKey"].ToString();
					string text4 = row["HelpCollectionOnlineBrowseUrl"].ToString();
					string text5 = row["HelpCollectionOnlineSearchUrl"].ToString();
					if (siteHelpCollections.ContainsKey(text2))
					{
						continue;
					}
					string browseUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(text3) });
					string searchUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}&Key={1}&Search={2}", new object[3]
					{
						SPHttpUtility.UrlKeyValueEncode(text3),
						SPHttpUtility.UrlKeyValueEncode(text2),
						"{QUERYTEXT}"
					});
					if (HelpContextManager.OnlineHelpIsDefault)
					{
						if (!string.IsNullOrEmpty(text4))
						{
							SPFieldUrlValue val2 = new SPFieldUrlValue(text4);
							browseUrl = val2.Url;
						}
						if (!string.IsNullOrEmpty(text5))
						{
							SPFieldUrlValue val2 = new SPFieldUrlValue(text5);
							searchUrl = val2.Url;
						}
					}
					stringBuilder.Append(text2 + ",");
					siteHelpCollections.Add(text2, CreateHelpMenuItemEntry(text, text2, browseUrl, searchUrl));
					if (string.IsNullOrEmpty(m_siteHelpSearchUrl))
					{
						m_siteHelpSearchUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}&Key={1}&Search={2}", new object[3]
						{
							SPHttpUtility.UrlKeyValueEncode(text3),
							"{PRODUCTS}",
							"{QUERYTEXT}"
						});
					}
					if (string.IsNullOrEmpty(m_siteHelpMenuTitle))
					{
						m_siteHelpMenuTitle = text;
					}
				}
			}
			catch (ArgumentException)
			{
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!string.IsNullOrEmpty(m_siteHelpSearchUrl))
		{
			m_siteHelpSearchUrl = HelpContextManager.ReplaceTokensInOnlineUrl(m_siteHelpSearchUrl, m_lcid.ToString(CultureInfo.InvariantCulture), stringBuilder.ToString(), m_activeHelpCollections, (string)null, "19");
		}
		return stringBuilder.ToString();
	}

	private string[] GetProductHelpCollections(string[] enabledHelpCollections, string[] disabledHelpCollections, Dictionary<string, MenuItemTemplate> siteHelpCollections, out Dictionary<string, MenuItemTemplate> onlineProductHelpCollections, out Dictionary<string, MenuItemTemplate> localProductHelpCollections)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		onlineProductHelpCollections = new Dictionary<string, MenuItemTemplate>();
		localProductHelpCollections = new Dictionary<string, MenuItemTemplate>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		Uri uri = new Uri(HelpContextManager.ProductHelpLibraryUrl);
		if (!HelpContextManager.IsValidHelpLibraryUrl(uri))
		{
			return null;
		}
		SPQueryProvider val = new SPQueryProvider(uri, m_lcid);
		try
		{
			string[] array = new string[5] { "HelpCollectionProduct", "Title", "HelpCollectionIsOfficeOnlineHelp", "HelpCollectionOnlineBrowseUrl", "HelpCollectionOnlineSearchUrl" };
			DataTable enabledHelpCollections2;
			try
			{
				enabledHelpCollections2 = val.GetEnabledHelpCollections(array, enabledHelpCollections, disabledHelpCollections);
			}
			catch (ArgumentException)
			{
				return null;
			}
			foreach (DataRow row in enabledHelpCollections2.Rows)
			{
				if (!isValidDataRow(row, array))
				{
					continue;
				}
				string text = row["HelpCollectionProduct"].ToString();
				if (siteHelpCollections != null && siteHelpCollections.ContainsKey(text))
				{
					continue;
				}
				string text2 = row["Title"].ToString();
				string text3 = row["HelpCollectionOnlineBrowseUrl"].ToString();
				string text4 = row["HelpCollectionOnlineSearchUrl"].ToString();
				string value = row["HelpCollectionIsOfficeOnlineHelp"].ToString();
				string text5 = row["HelpAssetKey"].ToString();
				bool result = false;
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
				string browseUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(text5) });
				string text6 = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}&Key={1}&Search={2}", new object[3]
				{
					SPHttpUtility.UrlKeyValueEncode(text5),
					SPHttpUtility.UrlKeyValueEncode(text),
					"{QUERYTEXT}"
				});
				bool flag = false;
				if (HelpContextManager.OnlineHelpIsDefault)
				{
					if (!string.IsNullOrEmpty(text3))
					{
						SPFieldUrlValue val2 = new SPFieldUrlValue(text3);
						browseUrl = val2.Url;
						flag = true;
					}
					if (!string.IsNullOrEmpty(text4))
					{
						SPFieldUrlValue val2 = new SPFieldUrlValue(text4);
						if (!val2.Url.EndsWith("http://", StringComparison.OrdinalIgnoreCase))
						{
							text6 = val2.Url;
						}
					}
					if (result && flag)
					{
						if (!onlineProductHelpCollections.ContainsKey(text))
						{
							stringBuilder.Append(text + ",");
							stringBuilder2.Append(text + ",");
							onlineProductHelpCollections.Add(text, CreateHelpMenuItemEntry(text2, text, browseUrl, text6));
						}
						if (string.IsNullOrEmpty(m_onlineHelpBrowseUrl))
						{
							m_onlineHelpBrowseUrl = "help.aspx?Key=HelpContents&Products={PRODUCTS}&Lcid=" + m_lcid.ToString(CultureInfo.InvariantCulture);
						}
						if (string.IsNullOrEmpty(m_onlineHelpSearchUrl))
						{
							m_onlineHelpSearchUrl = text6;
						}
						if (string.IsNullOrEmpty(m_onlineHelpMenuTitle))
						{
							m_onlineHelpMenuTitle = text2;
						}
					}
					else if (!localProductHelpCollections.ContainsKey(text))
					{
						stringBuilder.Append(text + ",");
						localProductHelpCollections.Add(text, CreateHelpMenuItemEntry(text2, text, browseUrl, text6));
						if (string.IsNullOrEmpty(m_productHelpMenuTitle))
						{
							m_productHelpMenuTitle = text2;
						}
					}
				}
				else if (!localProductHelpCollections.ContainsKey(text))
				{
					stringBuilder.Append(text + ",");
					localProductHelpCollections.Add(text, CreateHelpMenuItemEntry(text2, text, browseUrl, text6));
					if (string.IsNullOrEmpty(m_productHelpMenuTitle))
					{
						m_productHelpMenuTitle = text2;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!string.IsNullOrEmpty(m_onlineHelpSearchUrl))
		{
			m_onlineHelpSearchUrl = HelpContextManager.ReplaceTokensInOnlineUrl(m_onlineHelpSearchUrl, m_lcid.ToString(CultureInfo.InvariantCulture), stringBuilder2.ToString(), stringBuilder2.ToString(), (string)null, "19");
		}
		if (!string.IsNullOrEmpty(m_onlineHelpBrowseUrl))
		{
			m_onlineHelpBrowseUrl = HelpContextManager.ReplaceTokensInOnlineUrl(m_onlineHelpBrowseUrl, m_lcid.ToString(CultureInfo.InvariantCulture), stringBuilder2.ToString(), stringBuilder2.ToString(), (string)null, "19");
		}
		if (string.IsNullOrEmpty(m_productHelpSearchUrl))
		{
			m_productHelpSearchUrl = "help.aspx?Key=HelpContents&Search={QUERYTEXT}";
		}
		return new string[2]
		{
			stringBuilder2.ToString(),
			stringBuilder.ToString()
		};
	}

	private MenuItemTemplate CreateHelpMenuItemEntry(string title, string keyword, string browseUrl, string searchUrl)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		string text = SaveHelpCollectionForClientJs(title, keyword, browseUrl, searchUrl);
		MenuItemTemplate val = new MenuItemTemplate();
		val.Text = title;
		val.ClientOnClickNavigateUrl = string.Format(m_currCultureInfo, "javascript:HelpSelectSourceByKeyword(\"{0}\");", new object[1] { text });
		((Control)(object)val).Visible = true;
		return val;
	}

	private string SaveHelpCollectionForClientJs(string title, string keyword, string browseUrl, string searchUrl)
	{
		string text = SPHttpUtility.UrlPathEncode(HelpContextManager.ReplaceTokensInOnlineUrl(browseUrl, m_lcid.ToString(CultureInfo.InvariantCulture), keyword, keyword, (string)null, "19"), true);
		string text2 = SPHttpUtility.UrlPathEncode(HelpContextManager.ReplaceTokensInOnlineUrl(searchUrl, m_lcid.ToString(CultureInfo.InvariantCulture), keyword, keyword, (string)null, "19"), true);
		if (SPAlternateUrl.ContextUri.Scheme == Uri.UriSchemeHttps)
		{
			text = HelpContextManager.EnsureHttpsUrl(text);
			text2 = HelpContextManager.EnsureHttpsUrl(text2);
		}
		text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
		text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
		if (!SPUtility.IsCompatibilityLevel15Up && title.Length > m_titleMaxLength)
		{
			title = title.Substring(0, m_titleMaxLength - 3) + "...";
		}
		string text3 = SPHttpUtility.HtmlEncode(title);
		string text4 = keyword;
		if (text4.EndsWith(",", StringComparison.OrdinalIgnoreCase))
		{
			text4 = text4.TrimEnd(',');
		}
		text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(text4);
		char[] array = unencodedChars;
		foreach (char oldChar in array)
		{
			text4 = text4.Replace(oldChar, '_');
		}
		if (string.Compare(text4, HelpContentsKey, StringComparison.OrdinalIgnoreCase) == 0)
		{
			m_helpContentsKeySeen = true;
		}
		if (string.Compare(text4, m_contextProductKeyword, StringComparison.OrdinalIgnoreCase) == 0)
		{
			m_contextMenuTitle = text3;
			m_contextSearchUrl = text2;
		}
		m_helpItemParameters.AppendLine(string.Format(m_currCultureInfo, "{0}:['{1}','{2}','{3}'],", text4, text, text2, text3));
		return text4;
	}

	private void AddHelpCollectionsMenuSection(string sectionTitle, string sectionKey, string sectionBrowseUrl, string sectionSearchUrl, Dictionary<string, MenuItemTemplate> collectionItems, bool showTocLink)
	{
		if (collectionItems.Count < 1)
		{
			return;
		}
		if (!SPUtility.IsCompatibilityLevel15Up || showTocLink)
		{
			if (!string.IsNullOrEmpty(sectionKey) && sectionKey.EndsWith(",", StringComparison.OrdinalIgnoreCase))
			{
				sectionKey = sectionKey.TrimEnd(',');
			}
			if (string.IsNullOrEmpty(sectionBrowseUrl))
			{
				sectionBrowseUrl = string.Format(m_currCultureInfo, "help.aspx?Key=HelpContents&Lcid={0}&Products={1}", new object[2]
				{
					m_lcid,
					SPHttpUtility.UrlKeyValueEncode(sectionKey)
				});
			}
			if (string.IsNullOrEmpty(sectionSearchUrl))
			{
				sectionSearchUrl = string.Format(m_currCultureInfo, "help.aspx?Key={0}&Search={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(sectionKey),
					"{QUERYTEXT}"
				});
			}
			if (collectionItems.Count > 1)
			{
				((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.Add((Control)(object)CreateHelpMenuItemEntry(sectionTitle, sectionKey, sectionBrowseUrl, sectionSearchUrl));
			}
		}
		foreach (KeyValuePair<string, MenuItemTemplate> collectionItem in collectionItems)
		{
			((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.Add((Control)(object)collectionItem.Value);
		}
	}

	internal static bool isValidDataRow(DataRow row, string[] columNames)
	{
		bool result = true;
		foreach (string columnName in columNames)
		{
			if (row[columnName] == null)
			{
				result = false;
				break;
			}
		}
		return result;
	}
}
