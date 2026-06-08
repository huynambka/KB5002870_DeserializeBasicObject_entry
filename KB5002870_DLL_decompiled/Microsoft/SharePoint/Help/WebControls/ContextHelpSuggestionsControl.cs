using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help.WebControls;

public class ContextHelpSuggestionsControl : TableOfContentsControl
{
	private List<string> m_helpItemBreadCrumbs;

	private string m_helpContextKeyword;

	private string m_activeHelpCollections;

	private string m_pageTitle;

	private bool m_showHelpCollectionsList;

	private List<string> m_siteHelpCollections;

	private List<string> m_productHelpCollections;

	private List<string> m_onlineHelpCollections;

	private static char[] unencodedChars = new char[12]
	{
		',', ' ', '\\', ';', '#', ':', '^', '.', '*', '@',
		'-', '/'
	};

	public string HelpContextKey
	{
		get
		{
			return m_helpContextKeyword;
		}
		set
		{
			m_helpContextKeyword = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (m_showHelpCollectionsList)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				RenderHeader(stringBuilder, m_pageTitle, bWantConstantSubheader: false, bWantBackgroundImage: true, bWantUnderborder: true);
			}
			if (m_onlineHelpCollections != null && m_onlineHelpCollections.Count > 0)
			{
				RenderCategories(m_onlineHelpCollections.ToArray(), stringBuilder, string.Format(m_currCultureInfo, SPResource.GetVersionedString15("HelpUIHomepageTitleOfficeOnlineCollections", new object[0])));
			}
			if (m_siteHelpCollections != null && m_siteHelpCollections.Count > 0)
			{
				RenderCategories(m_siteHelpCollections.ToArray(), stringBuilder, string.Format(m_currCultureInfo, SPResource.GetVersionedString15("HelpUIHomepageTitleSiteCollections", new object[0])));
			}
			if (m_productHelpCollections != null && m_productHelpCollections.Count > 0)
			{
				string versionedString = SPResource.GetVersionedString15("HelpUIHomepageTitleLocalProductCollections", new object[0]);
				if ((m_onlineHelpCollections == null || m_onlineHelpCollections.Count == 0) && (m_siteHelpCollections == null || m_siteHelpCollections.Count == 0))
				{
					versionedString = SPResource.GetVersionedString15("HelpUIHomepageTitleDefault", new object[0]);
				}
				RenderCategories(m_productHelpCollections.ToArray(), stringBuilder, versionedString);
			}
		}
		if (m_helptopics.Count > 0)
		{
			if (m_subcategories.Count > 0)
			{
				RenderTopicsInCategory(m_helptopics.ToArray(), m_helpItemBreadCrumbs.ToArray(), stringBuilder, string.Format(m_currCultureInfo, SPResource.GetVersionedString15("HelpUITopicTocHeaderShort", new object[0]), new object[1] { m_tableHeader }));
			}
			else
			{
				RenderTopicsInCategory(m_helptopics.ToArray(), m_helpItemBreadCrumbs.ToArray(), stringBuilder, SPResource.GetString("HelpUISuggestionsTitle", new object[0]));
			}
		}
		writer.Write(stringBuilder.ToString());
	}

	protected override void GetHelpItemData()
	{
		m_subcategories = new List<string>();
		m_helptopics = new List<string>();
		m_helpItemBreadCrumbs = new List<string>();
		string[] array = null;
		string[] disabledHelpCollections = null;
		SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
		try
		{
			if (helpSessionSite != null)
			{
				disabledHelpCollections = HelpContextManager.GetSiteDisabledHelpCollections(helpSessionSite);
				array = HelpContextManager.GetSiteEnabledHelpCollections(helpSessionSite);
				SPWeb helpSessionWeb = HelpContextManager.GetHelpSessionWeb(helpSessionSite);
				try
				{
					if (helpSessionWeb != null)
					{
						m_pageTitle = SPHttpUtility.NoEncode(SPResource.GetString("HelpSiteBasedPageTitle", new object[1] { helpSessionWeb.Title }));
					}
				}
				finally
				{
					((IDisposable)helpSessionWeb)?.Dispose();
				}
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
		if (!string.IsNullOrEmpty(HelpContextKey))
		{
			LoadHelpTopicsMatchingContextKey();
			return;
		}
		m_showHelpCollectionsList = true;
		Dictionary<string, string> siteHelpCollections = null;
		if (string.Compare(HelpContextManager.ContextWebHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			GetSiteHelpCollections(array, disabledHelpCollections, out siteHelpCollections);
			m_siteHelpCollections = new List<string>();
			foreach (KeyValuePair<string, string> item in siteHelpCollections)
			{
				m_siteHelpCollections.Add(item.Value);
			}
		}
		Dictionary<string, string> onlineProductHelpCollections = null;
		Dictionary<string, string> localProductHelpCollections = null;
		if (string.IsNullOrEmpty(HelpContextManager.ProductHelpLibraryUrl))
		{
			return;
		}
		GetProductHelpCollections(array, disabledHelpCollections, siteHelpCollections, out onlineProductHelpCollections, out localProductHelpCollections);
		m_onlineHelpCollections = new List<string>();
		foreach (KeyValuePair<string, string> item2 in onlineProductHelpCollections)
		{
			m_onlineHelpCollections.Add(item2.Value);
		}
		m_productHelpCollections = new List<string>();
		foreach (KeyValuePair<string, string> item3 in localProductHelpCollections)
		{
			m_productHelpCollections.Add(item3.Value);
		}
	}

	private void LoadHelpTopicsMatchingContextKey()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		SPAssetKey val = new SPAssetKey(base.HelpItemKey);
		SPQueryProvider val2 = CreateSPQueryProvider();
		try
		{
			string[] array = new string[1] { "Title" };
			DataTable assetsByKeyword = val2.GetAssetsByKeyword(val, HelpContextKey, array);
			if (assetsByKeyword.Rows.Count <= 1)
			{
				return;
			}
			foreach (DataRow row in assetsByKeyword.Rows)
			{
				if (HelpControlBase.IsValidDataRow(row, array))
				{
					string text = row["Title"].ToString();
					string text2 = row["HelpAssetKey"].ToString();
					m_helptopics.Add(string.Format(m_currCultureInfo, "<a href=\"help.aspx?AssetKey={0}\">{1}</a>", new object[2]
					{
						SPHttpUtility.UrlKeyValueEncode(text2),
						SPHttpUtility.HtmlEncode(text)
					}));
					m_helpItemBreadCrumbs.Add(GetNodeBreadcrumbs(new SPAssetKey(text2), val2, showCurrentItem: false));
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private string CreateHelpCollectionLink(string title, string keyword, string browseUrl)
	{
		string text = SPHttpUtility.UrlPathEncode(HelpContextManager.ReplaceTokensInOnlineUrl(browseUrl, m_lcid.ToString(CultureInfo.InvariantCulture), keyword, keyword, (string)null, "19"), false);
		string text2 = keyword;
		if (text2.EndsWith(",", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.TrimEnd(',');
		}
		text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
		char[] array = unencodedChars;
		foreach (char oldChar in array)
		{
			text2 = text2.Replace(oldChar, '_');
		}
		return string.Format(m_currCultureInfo, "<a href=\"javascript:SelectHelpCollectionByKeyword('{0}','{1}');\">{2}</a>", new object[3]
		{
			text2,
			SPHttpUtility.EcmaScriptStringLiteralEncode(text),
			SPHttpUtility.HtmlEncode(title)
		});
	}

	private void GetSiteHelpCollections(string[] enabledHelpCollections, string[] disabledHelpCollections, out Dictionary<string, string> siteHelpCollections)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		siteHelpCollections = new Dictionary<string, string>();
		Uri uri = new Uri(HelpContextManager.ContextWebHelpUrl);
		if (!HelpContextManager.IsValidHelpLibraryUrl(uri))
		{
			return;
		}
		SPQueryProvider val = new SPQueryProvider(uri, m_lcid);
		try
		{
			string[] array = new string[3] { "HelpCollectionProduct", "Title", "HelpCollectionOnlineBrowseUrl" };
			try
			{
				DataTable enabledHelpCollections2 = val.GetEnabledHelpCollections(array, enabledHelpCollections, disabledHelpCollections);
				foreach (DataRow row in enabledHelpCollections2.Rows)
				{
					if (!HelpControlBase.IsValidDataRow(row, array))
					{
						continue;
					}
					string title = row["Title"].ToString();
					string text = row["HelpCollectionProduct"].ToString();
					string text2 = row["HelpAssetKey"].ToString();
					string text3 = row["HelpCollectionOnlineBrowseUrl"].ToString();
					if (!siteHelpCollections.ContainsKey(text))
					{
						string browseUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(text2) });
						if (HelpContextManager.OnlineHelpIsDefault && !string.IsNullOrEmpty(text3))
						{
							SPFieldUrlValue val2 = new SPFieldUrlValue(text3);
							browseUrl = val2.Url;
						}
						siteHelpCollections.Add(text, CreateHelpCollectionLink(title, text, browseUrl));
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
	}

	private void GetProductHelpCollections(string[] enabledHelpCollections, string[] disabledHelpCollections, Dictionary<string, string> siteHelpCollections, out Dictionary<string, string> onlineProductHelpCollections, out Dictionary<string, string> localProductHelpCollections)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		onlineProductHelpCollections = new Dictionary<string, string>();
		localProductHelpCollections = new Dictionary<string, string>();
		Uri uri = new Uri(HelpContextManager.ProductHelpLibraryUrl);
		if (!HelpContextManager.IsValidHelpLibraryUrl(uri))
		{
			return;
		}
		SPQueryProvider val = new SPQueryProvider(uri, m_lcid);
		try
		{
			string[] array = new string[4] { "HelpCollectionProduct", "Title", "HelpCollectionIsOfficeOnlineHelp", "HelpCollectionOnlineBrowseUrl" };
			DataTable enabledHelpCollections2;
			try
			{
				enabledHelpCollections2 = val.GetEnabledHelpCollections(array, enabledHelpCollections, disabledHelpCollections);
			}
			catch (ArgumentException)
			{
				return;
			}
			foreach (DataRow row in enabledHelpCollections2.Rows)
			{
				if (!HelpControlBase.IsValidDataRow(row, array))
				{
					continue;
				}
				string text = row["HelpCollectionProduct"].ToString();
				if (siteHelpCollections != null && siteHelpCollections.ContainsKey(text))
				{
					continue;
				}
				string title = row["Title"].ToString();
				string text2 = row["HelpCollectionOnlineBrowseUrl"].ToString();
				string value = row["HelpCollectionIsOfficeOnlineHelp"].ToString();
				string text3 = row["HelpAssetKey"].ToString();
				bool result = false;
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
				string browseUrl = string.Format(m_currCultureInfo, "help.aspx?AssetKey={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(text3) });
				bool flag = false;
				if (HelpContextManager.OnlineHelpIsDefault)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						SPFieldUrlValue val2 = new SPFieldUrlValue(text2);
						browseUrl = val2.Url;
						flag = true;
					}
					if (result && flag)
					{
						if (!onlineProductHelpCollections.ContainsKey(text))
						{
							onlineProductHelpCollections.Add(text, CreateHelpCollectionLink(title, text, browseUrl));
						}
					}
					else if (!localProductHelpCollections.ContainsKey(text))
					{
						localProductHelpCollections.Add(text, CreateHelpCollectionLink(title, text, browseUrl));
					}
				}
				else if (!localProductHelpCollections.ContainsKey(text))
				{
					localProductHelpCollections.Add(text, CreateHelpCollectionLink(title, text, browseUrl));
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
