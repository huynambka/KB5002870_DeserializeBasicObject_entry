using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help.WebControls;

public class SearchResultsControl : TableOfContentsControl
{
	private string m_searchQuery;

	private List<string> m_results;

	private int m_currPageNum = 1;

	private int numOfResultAtPageTop = 1;

	private int m_searchResultsCount;

	private int m_maxResultsPerPage = 25;

	private string m_sPagingUrlBase;

	private List<string> m_helpItemBreadCrumbs;

	private string m_helpContextKey;

	public string SearchQuery
	{
		get
		{
			return m_searchQuery;
		}
		set
		{
			m_searchQuery = value;
		}
	}

	public int ResultsPageNumber
	{
		get
		{
			return m_currPageNum;
		}
		set
		{
			m_currPageNum = value;
		}
	}

	public int TotalNumOfItems
	{
		get
		{
			return m_searchResultsCount;
		}
		set
		{
			if (0 > value)
			{
				m_searchResultsCount = 0;
			}
			else
			{
				m_searchResultsCount = value;
			}
		}
	}

	public string HelpContextKey
	{
		get
		{
			return m_helpContextKey;
		}
		set
		{
			m_helpContextKey = value;
		}
	}

	protected override void OnPreRender(EventArgs evargs)
	{
		try
		{
			base.OnPreRender(evargs);
		}
		catch (ArgumentException)
		{
			m_preRenderErrorGeneral = SPResource.GetVersionedString15("HelpSearchUnavailableWarningTitle", new object[0]);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				m_preRenderErrorSpecific = SPResource.GetString("HelpSearchUnavailableWarningBody", new object[0]);
			}
		}
	}

	protected override void Render(HtmlTextWriter htwOutput)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (!string.IsNullOrEmpty(m_preRenderErrorGeneral))
		{
			HelpControlBase.RenderErrorAndLogIt(stringBuilder, m_preRenderErrorGeneral, m_preRenderErrorSpecific);
		}
		else if (m_results.Count > 0)
		{
			RenderResults(stringBuilder, m_results.ToArray(), m_helpItemBreadCrumbs.ToArray());
		}
		else
		{
			RenderNoResultsSuggestions(stringBuilder);
		}
		htwOutput.Write(stringBuilder.ToString());
	}

	private void RenderResults(StringBuilder sbHtml, string[] helpItemTitles, string[] helpItemBreadcrumbs)
	{
		bool flag = false;
		if (helpItemTitles == null)
		{
			return;
		}
		if (helpItemBreadcrumbs != null)
		{
			flag = true;
		}
		int num = helpItemTitles.Length;
		sbHtml.Append("<div id=\"help_searchResults\" class=\"");
		sbHtml.Append("ms-HPcdclvSection");
		sbHtml.Append("\">");
		RenderSearchResultsTitle(sbHtml);
		RenderPagingBar(sbHtml);
		bool flag2 = false;
		for (int i = 0; i < num; i++)
		{
			if (flag)
			{
				AssistRenderTopicsInCategoryRow(sbHtml, helpItemTitles[i], helpItemBreadcrumbs[i], flag2);
			}
			else
			{
				AssistRenderTopicsInCategoryRow(sbHtml, helpItemTitles[i], null, flag2);
			}
			flag2 = !flag2;
		}
		RenderPagingBar(sbHtml);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
	}

	private void RenderSearchResultsTitle(StringBuilder sbHtml)
	{
		sbHtml.Append("<div id=\"help_topicTitle\" class=\"");
		sbHtml.Append("ms-HPcdclvAssistTitleCont");
		sbHtml.Append("\">");
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdclvTitle");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("HelpSearchResultsPageTitle", new object[1] { SearchQuery })));
		sbHtml.Append("</div>");
		sbHtml.Append("</div>");
	}

	private void RenderNoResultsSuggestions(StringBuilder sbHtml)
	{
		RenderSearchResultsTitle(sbHtml);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div id=\"help_searchNoResults\" class=\"");
		sbHtml.Append("ms-HPcdclvSection");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<h2 class=\"");
		sbHtml.Append("ms-HPnoResultsHeading");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("HelpNoSearchResultsFound", new object[1] { m_searchQuery })));
		sbHtml.Append("</h2>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPmoreLinksHeader");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("HelpNoSearchResultsSuggestions", new object[0])));
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<ul class=\"");
		sbHtml.Append("ms-HPcdMoreLinks");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<li>");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("HelpTryADifferentPhrase", new object[0])));
		sbHtml.Append("</li>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<li>");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetString("HelpCheckYourSpelling", new object[0])));
		sbHtml.Append("</li>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</ul>");
		sbHtml.Append(Environment.NewLine);
	}

	private void RenderPagingBar(StringBuilder sbHtml)
	{
		string value;
		string value2;
		string value3;
		string value4;
		if (m_isRTL)
		{
			value = "ms-HPcdPLArrowActive";
			value2 = "ms-HPcdPLArrowInactive";
			value3 = "ms-HPcdPRArrowActive";
			value4 = "ms-HPcdPRArrowInactive";
		}
		else
		{
			value3 = "ms-HPcdPLArrowActive";
			value4 = "ms-HPcdPLArrowInactive";
			value = "ms-HPcdPRArrowActive";
			value2 = "ms-HPcdPRArrowInactive";
		}
		if (m_currPageNum > 1)
		{
			numOfResultAtPageTop = (m_currPageNum - 1) * m_maxResultsPerPage + 1;
		}
		else
		{
			numOfResultAtPageTop = 1;
		}
		bool flag;
		int num;
		if (numOfResultAtPageTop + m_maxResultsPerPage - 1 < m_searchResultsCount)
		{
			flag = true;
			num = numOfResultAtPageTop + m_maxResultsPerPage - 1;
		}
		else
		{
			flag = false;
			num = m_searchResultsCount;
		}
		bool flag2 = numOfResultAtPageTop > 1;
		double num2 = Math.Ceiling((double)m_searchResultsCount / (double)m_maxResultsPerPage);
		int num3 = (int)num2;
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<!-- PagingBar, start. -->");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<table class=\"");
		sbHtml.Append("ms-HPOTblPaging");
		sbHtml.Append("\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" border=\"0\"> <tbody><tr><td>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdClientToolbar");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<table class=\"");
		sbHtml.Append("ms-HPOTblPaging");
		sbHtml.Append("\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\" border=\"0\"> <tbody>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<tr>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td style=\"white-space: nowrap\"> <span class=\"");
		sbHtml.Append("ms-HPcdclvBoldPagingText");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingCountLabel", new object[0])));
		sbHtml.Append("&#160;");
		if (m_searchResultsCount <= 0)
		{
			return;
		}
		sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingCount", new object[3]
		{
			numOfResultAtPageTop.ToString(CultureInfo.InvariantCulture),
			num.ToString(CultureInfo.InvariantCulture),
			m_searchResultsCount.ToString(CultureInfo.InvariantCulture)
		})));
		sbHtml.Append("</span></td>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td width=\"100%\"> <span class=\"");
		sbHtml.Append("ms-HPcdOWSInl");
		sbHtml.Append("\" style=\" margin-left:16px\">&#160;</span></td>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td style=\"white-space: nowrap\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<table class=\"");
		sbHtml.Append("ms-HPOTblPaging");
		sbHtml.Append("\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"> <tbody>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<tr>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td style=\"white-space: nowrap\">");
		sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingPageLabel", new object[0])));
		sbHtml.Append("&#160;&#160;</td>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td style=\"white-space: nowrap\">");
		sbHtml.Append(Environment.NewLine);
		if (num3 >= 1)
		{
			for (int i = 1; i <= num3; i++)
			{
				sbHtml.Append("&#160;&#160;");
				if (i == m_currPageNum)
				{
					sbHtml.Append("<b>[");
					sbHtml.Append(i.ToString(CultureInfo.InvariantCulture));
					sbHtml.Append("]</b>");
				}
				else
				{
					string value5 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(GetPagingUrl(i.ToString(CultureInfo.InvariantCulture)), true));
					sbHtml.Append("<a href=\"");
					sbHtml.Append(value5);
					sbHtml.Append("\">");
					sbHtml.Append(i.ToString(CultureInfo.InvariantCulture));
					sbHtml.Append("</a> ");
				}
				sbHtml.Append(Environment.NewLine);
			}
		}
		sbHtml.Append("&#160;&#160;</td>");
		if (num3 > 1)
		{
			string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
			sbHtml.Append(Environment.NewLine);
			if (flag2)
			{
				string value5 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(GetPagingUrl((m_currPageNum - 1).ToString(CultureInfo.InvariantCulture)), true));
				sbHtml.Append("<td class=\"");
				sbHtml.Append(value3);
				sbHtml.Append("\"> <a accesskey=\",\" href=\"");
				sbHtml.Append(value5);
				sbHtml.AppendFormat(m_currCultureInfo, "\" title=\"{0}\"> <img height=\"11\" width=\"11\" border=\"0\" src=\"/" + contextLayoutsFolder + "/images/h1ptrans.gif\" /> </a> </td>", new object[1] { SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingPrevTitle", new object[0])) });
			}
			else
			{
				sbHtml.Append("<td class=\"");
				sbHtml.Append(value4);
				sbHtml.Append("\"> <img height=\"11\" width=\"11\" border=\"0\" src=\"/" + contextLayoutsFolder + "/images/h1ptrans.gif\" alt=\"");
				sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingPrevAltDisabled", new object[0])));
				sbHtml.Append("\"/> </td>");
			}
			sbHtml.Append(Environment.NewLine);
			if (flag)
			{
				string value5 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(GetPagingUrl((m_currPageNum + 1).ToString(CultureInfo.InvariantCulture)), true));
				sbHtml.Append("<td style=\"white-space: nowrap\">&#160;&#160;&#160;&#160;<a accesskey=\".\" class=\"");
				sbHtml.Append("ms-HPPgNextLink");
				sbHtml.Append("\" href=\"");
				sbHtml.Append(value5);
				sbHtml.Append("\">");
				sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingNextLink", new object[0])));
				sbHtml.Append("</a>&#160;&#160;&#160;</td>");
			}
			else
			{
				sbHtml.Append("<td style=\"white-space: nowrap\">&#160;&#160;&#160;&#160;<span class=\"");
				sbHtml.Append("ms-HPcdToolbarDe");
				sbHtml.Append("\">");
				sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingNextLink", new object[0])));
				sbHtml.Append("</span>&#160;&#160;&#160;</td>");
			}
			sbHtml.Append(Environment.NewLine);
			if (flag)
			{
				string value5 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(GetPagingUrl((m_currPageNum + 1).ToString(CultureInfo.InvariantCulture)), true));
				sbHtml.Append("<td class=\"");
				sbHtml.Append(value);
				sbHtml.Append("\"> <a accesskey=\".\" href=\"");
				sbHtml.Append(value5);
				sbHtml.AppendFormat(m_currCultureInfo, "\" title=\"{0}\" > <img height=\"11\" width=\"11\" border=\"0\" src=\"/" + contextLayoutsFolder + "/images/h1ptrans.gif\" /> </a> </td>", new object[1] { SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingNextTitle", new object[0])) });
			}
			else
			{
				sbHtml.Append("<td class=\"");
				sbHtml.Append(value2);
				sbHtml.Append("\"> <img height=\"11\" width=\"11\" border=\"0\" src=\"/" + contextLayoutsFolder + "/images/h1ptrans.gif\" alt=\"");
				sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("HelpUIPagingNextAltDisabled", new object[0])));
				sbHtml.Append("\"/> </td>");
			}
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</tr> </tbody> </table>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</td> </tr> </tbody> </table>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</td> </tr> </tbody> </table>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<!-- PagingBar, end. -->");
		sbHtml.Append(Environment.NewLine);
	}

	private string GetPagingUrl(string itemStart)
	{
		string text = "pg=";
		StringBuilder stringBuilder = new StringBuilder(m_sPagingUrlBase.Length + 2);
		if (0 < m_sPagingUrlBase.IndexOf("?", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append(m_sPagingUrlBase + "&" + text + itemStart);
		}
		else
		{
			stringBuilder.Append(m_sPagingUrlBase + "?" + text + itemStart);
		}
		return stringBuilder.ToString();
	}

	protected override void GetHelpItemData()
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		string[] array = null;
		string[] array2 = null;
		SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
		try
		{
			if (helpSessionSite != null)
			{
				array2 = HelpContextManager.GetSiteDisabledHelpCollections(helpSessionSite);
				array = HelpContextManager.GetSiteEnabledHelpCollections(helpSessionSite);
			}
		}
		finally
		{
			((IDisposable)helpSessionSite)?.Dispose();
		}
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(m_helpContextKey))
		{
			m_helpContextKey = m_helpContextKey.Trim();
			if (string.Compare(m_helpContextKey, "HelpHome", StringComparison.OrdinalIgnoreCase) != 0)
			{
				string[] array3 = m_helpContextKey.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				string[] array4 = array3;
				foreach (string text in array4)
				{
					int num = text.LastIndexOf('_');
					if (num > 0 && num < text.Length)
					{
						list.Add(text.Substring(0, num));
					}
					else
					{
						list.Add(text);
					}
				}
			}
		}
		m_results = new List<string>();
		m_helpItemBreadCrumbs = new List<string>();
		SPQueryProvider val = CreateSPQueryProvider();
		try
		{
			int num2 = m_maxResultsPerPage;
			int num3 = (ResultsPageNumber - 1) * m_maxResultsPerPage;
			if (TotalNumOfItems > 0 && num3 + m_maxResultsPerPage - 1 > TotalNumOfItems)
			{
				num2 = TotalNumOfItems - num3 + 1;
			}
			int searchResultsCount = default(int);
			DataTable dataTable = ((list.Count <= 0) ? val.Search(m_searchQuery, num3, num2, ref searchResultsCount, array, array2, (SearchScope)1) : val.Search(m_searchQuery, num3, num2, ref searchResultsCount, list.ToArray(), array2, (SearchScope)0));
			foreach (DataRow row in dataTable.Rows)
			{
				string text2 = row["HelpAssetKey"].ToString();
				m_results.Add(string.Format(m_currCultureInfo, "<a href=\"help.aspx?AssetKey={0}\">{1}</a>", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(text2),
					SPHttpUtility.HtmlEncode(row["Title"].ToString())
				}));
				m_helpItemBreadCrumbs.Add(GetNodeBreadcrumbs(new SPAssetKey(text2), val, showCurrentItem: false));
			}
			if (TotalNumOfItems < 1)
			{
				m_searchResultsCount = searchResultsCount;
			}
			if (TotalNumOfItems > 100)
			{
				TotalNumOfItems = 100;
			}
			m_sPagingUrlBase = "help.aspx?AssetKey=" + SPHttpUtility.UrlKeyValueEncode(base.HelpItemKey) + "&Search=" + SPHttpUtility.UrlKeyValueEncode(SearchQuery) + "&lcid=" + base.Locale + "&numResults=" + TotalNumOfItems + "&Key=" + SPHttpUtility.UrlKeyValueEncode(HelpContextKey);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
