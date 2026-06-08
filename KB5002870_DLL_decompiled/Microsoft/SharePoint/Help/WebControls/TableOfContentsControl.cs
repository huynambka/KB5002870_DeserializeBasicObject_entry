using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help.WebControls;

public class TableOfContentsControl : HelpControlBase
{
	protected List<string> m_subcategories;

	protected List<string> m_helptopics;

	protected string m_tableHeader;

	protected bool m_isTocRoot;

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			base.OnPreRender(e);
		}
		catch (ArgumentException ex)
		{
			m_preRenderErrorGeneral = ex.Message;
			m_preRenderErrorSpecific = null;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (!string.IsNullOrEmpty(m_preRenderErrorGeneral))
		{
			HelpControlBase.RenderErrorAndLogIt(stringBuilder, m_preRenderErrorGeneral, m_preRenderErrorSpecific);
		}
		else
		{
			if (m_subcategories.Count > 0)
			{
				if (m_isTocRoot)
				{
					RenderCategories(m_subcategories.ToArray(), stringBuilder, SPResource.GetVersionedString15("HelpUIRootCategoryTocHeader", new object[0]));
				}
				else
				{
					RenderCategories(m_subcategories.ToArray(), stringBuilder, SPResource.GetVersionedString15("HelpUICategoryTocHeader", new object[1] { m_tableHeader }));
				}
			}
			if (m_helptopics.Count > 0)
			{
				if (m_subcategories.Count > 0)
				{
					RenderTopicsInCategory(m_helptopics.ToArray(), null, stringBuilder, SPResource.GetVersionedString15("HelpUITopicTocHeader", new object[1] { m_tableHeader }));
				}
				else
				{
					RenderTopicsInCategory(m_helptopics.ToArray(), null, stringBuilder, SPResource.GetVersionedString15("HelpUITopicTocHeaderShort", new object[0]));
				}
			}
		}
		writer.Write(stringBuilder.ToString());
	}

	protected void RenderCategories(string[] helpItemsToRender, StringBuilder sbHtml, string sSectionBarTitle)
	{
		List<string> list = new List<string>(4);
		int num = 0;
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			sbHtml.Append("<br/>");
		}
		sbHtml.Append("<div id=\"help_categoriesList\" class=\"");
		sbHtml.Append("ms-HPcdclvSection");
		sbHtml.Append("\">");
		RenderSectionTitle(sbHtml, sSectionBarTitle, null, "ms-HPcdclvCategoryTitle");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdclvCategoryCont");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<table cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"> <tbody>");
		sbHtml.Append(Environment.NewLine);
		int num2 = 0;
		for (int i = 0; i < helpItemsToRender.Length; i++)
		{
			list.Add(helpItemsToRender[i]);
			num2++;
			if (num2 < 2)
			{
				continue;
			}
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append(Environment.NewLine);
			if (num++ % 2 == 0)
			{
				sbHtml.Append("<tr class=\"");
				sbHtml.Append("ms-HPcdclvCategoryRow");
				sbHtml.Append("\">");
			}
			else
			{
				sbHtml.Append("<tr class=\"");
				sbHtml.Append("ms-HPcdclvCategoryRowAlt");
				sbHtml.Append("\">");
			}
			bool flag = false;
			for (int j = 0; j < 2; j++)
			{
				if (!flag && j > 0)
				{
					flag = true;
				}
				AssistRenderCategoriesTd(list[j], sbHtml, j);
			}
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("</tr>");
			num2 = 0;
			list.Clear();
		}
		if (num2 > 0)
		{
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append(Environment.NewLine);
			if (num++ % 2 == 0)
			{
				sbHtml.Append("<tr class=\"");
				sbHtml.Append("ms-HPcdclvCategoryRow");
				sbHtml.Append("\">");
			}
			else
			{
				sbHtml.Append("<tr class=\"");
				sbHtml.Append("ms-HPcdclvCategoryRowAlt");
				sbHtml.Append("\">");
			}
			bool flag = false;
			int k;
			for (k = 0; k < 2 && k < num2; k++)
			{
				if (!flag && k > 0)
				{
					flag = true;
				}
				AssistRenderCategoriesTd(list[k], sbHtml, 0);
			}
			for (int l = k; l < 2; l++)
			{
				sbHtml.Append(Environment.NewLine);
				sbHtml.Append("<td class=\"");
				sbHtml.Append("ms-HPcdclvCategoryCol2");
				sbHtml.Append(" ");
				sbHtml.Append("ms-HPcdclvCategoryColEmpty");
				sbHtml.Append("\"></td>");
			}
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("</tr>");
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</tbody></table>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
	}

	protected static void AssistRenderCategoriesTd(string helpItem, StringBuilder sbHtml, int nColumnIdx)
	{
		if (string.IsNullOrEmpty(helpItem))
		{
			throw new ArgumentNullException("helpItem");
		}
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<td class=\"");
		switch (nColumnIdx)
		{
		case 0:
			sbHtml.Append("ms-HPcdclvCategoryCol1");
			break;
		case 1:
			sbHtml.Append("ms-HPcdclvCategoryCol2");
			break;
		default:
			sbHtml.Append("ms-HPcdclvCategoryCol2");
			break;
		}
		sbHtml.Append("\">");
		sbHtml.Append(helpItem);
		sbHtml.Append("</td>");
	}

	protected void RenderTopicsInCategory(string[] helpTopicTitles, string[] helpTopicBreadcrumbs, StringBuilder sbHtml, string sSectionBarTitle)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		if (helpTopicTitles == null)
		{
			throw new ArgumentNullException("helpTopicTitles");
		}
		bool flag = true;
		if (helpTopicBreadcrumbs == null)
		{
			flag = false;
		}
		if (sSectionBarTitle == null)
		{
			sSectionBarTitle = "";
		}
		int num = helpTopicTitles.Length;
		if (num <= 0 || (flag && helpTopicBreadcrumbs.Length != num))
		{
			return;
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div id=\"help_topicsList\" class=\"");
		sbHtml.Append("ms-HPcdclvSection");
		sbHtml.Append("\">");
		string leftTitle = sSectionBarTitle;
		string rightTitle = SPHttpUtility.NoEncode(SPResource.GetString("HelpItemsOrSynonym", new object[1] { num.ToString(CultureInfo.InvariantCulture) }));
		RenderSectionTitle(sbHtml, leftTitle, rightTitle, "ms-HPcdclvSuggestTitle");
		bool flag2 = false;
		for (int i = 0; i < num; i++)
		{
			if (flag)
			{
				AssistRenderTopicsInCategoryRow(sbHtml, helpTopicTitles[i], helpTopicBreadcrumbs[i], flag2);
			}
			else
			{
				AssistRenderTopicsInCategoryRow(sbHtml, helpTopicTitles[i], null, flag2);
			}
			flag2 = !flag2;
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
	}

	protected void AssistRenderTopicsInCategoryRow(StringBuilder sbHtml, string itemTitle, string itemBreadCrumbs, bool bWantRowShaded)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		if (bWantRowShaded)
		{
			sbHtml.Append("ms-HPcdclvSuggestResultAlt");
		}
		else
		{
			sbHtml.Append("ms-HPcdclvSuggestResult");
		}
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.AppendFormat(m_currCultureInfo, "<div class=\"{0}\">", new object[1] { "ms-HPTopicsListLineItemText" });
		sbHtml.Append(Environment.NewLine);
		sbHtml.AppendFormat(m_currCultureInfo, "<img height=16 hspace=2 width=16 border=0 alt=\"{0}\" src=\"{1}{2}\" />", new object[3]
		{
			SPHttpUtility.HtmlEncode(SPResource.GetString("HelpAndHowToTopicIconAlt", new object[0])),
			SPUtility.ContextImagesRoot,
			"HHelp.Gif"
		});
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		if (!string.IsNullOrEmpty(itemBreadCrumbs))
		{
			sbHtml.AppendFormat(m_currCultureInfo, "<b>{0}</b><br>", new object[1] { itemTitle });
			sbHtml.AppendFormat(m_currCultureInfo, "<span class=\"{0}\">{1}</span>", new object[2] { "ms-HPBreadcrumbsDiv2", itemBreadCrumbs });
		}
		else
		{
			sbHtml.Append(itemTitle);
		}
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<br style=\"clear:both\" /></div>");
		sbHtml.Append(Environment.NewLine);
	}

	protected static void RenderSectionTitle(StringBuilder sbHtml, string leftTitle, string rightTitle, string cssClass)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<h2 class=\"");
		sbHtml.Append(cssClass);
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdFloatLeft");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(leftTitle));
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdFloatRight");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(rightTitle));
		sbHtml.Append("</div>");
		sbHtml.Append("<br style=\"clear:both\"/></h2>");
	}

	protected override void GetHelpItemData()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (m_helpItemKey == null)
		{
			throw new ArgumentNullException("HelpItemKey");
		}
		m_subcategories = new List<string>();
		m_helptopics = new List<string>();
		string text = "0";
		string text2 = "0";
		int num = 100;
		bool flag = false;
		SPQueryProvider val = CreateSPQueryProvider();
		try
		{
			string[] array = new string[2] { "Title", "ContentTypeId" };
			SPAssetKey val2 = new SPAssetKey(base.HelpItemKey);
			DataTable leafChildAssets = val.GetLeafChildAssets(val2, array, ref text, num);
			DataTable nonLeafChildAssets = val.GetNonLeafChildAssets(val2, array, ref text2, num);
			DataTable assetMetadata = val.GetAssetMetadata(val2, array);
			string text3 = assetMetadata.Rows[0]["ContentTypeId"].ToString();
			SPContentTypeId val3 = default(SPContentTypeId);
			((SPContentTypeId)(ref val3))._002Ector(text3);
			if (((SPContentTypeId)(ref val3)).IsChildOf(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F")))
			{
				m_isTocRoot = true;
			}
			else if (((SPContentTypeId)(ref val3)).IsChildOf(new SPContentTypeId("0x0120008DA1DFDB55E84aa7BE833756C834A9AD")))
			{
				flag = true;
			}
			m_tableHeader = assetMetadata.Rows[0]["Title"].ToString();
			if (leafChildAssets.Rows.Count == 0 && nonLeafChildAssets.Rows.Count == 0)
			{
				if (m_isTocRoot)
				{
					throw new ArgumentException(SPResource.GetVersionedString15("HelpCollectionNoChildren", new object[0]));
				}
				if (flag)
				{
					throw new ArgumentException(SPResource.GetVersionedString15("HelpCategoryNoChildren", new object[0]));
				}
			}
			if (string.IsNullOrEmpty(m_tableHeader))
			{
				m_tableHeader = SPResource.GetVersionedString15("HelpUIRootCategoryTocHeader", new object[0]);
			}
			foreach (DataRow row in leafChildAssets.Rows)
			{
				if (HelpControlBase.IsValidDataRow(row, array))
				{
					m_helptopics.Add(string.Format(m_currCultureInfo, "<a href=\"help.aspx?AssetKey={0}\">{1}</a>", new object[2]
					{
						SPHttpUtility.UrlKeyValueEncode(row["HelpAssetKey"].ToString()),
						SPHttpUtility.HtmlEncode(row["Title"].ToString())
					}));
				}
			}
			foreach (DataRow row2 in nonLeafChildAssets.Rows)
			{
				if (HelpControlBase.IsValidDataRow(row2, array))
				{
					m_subcategories.Add(string.Format(m_currCultureInfo, "<a href=\"help.aspx?AssetKey={0}\">{1}</a>", new object[2]
					{
						SPHttpUtility.UrlKeyValueEncode(row2["HelpAssetKey"].ToString()),
						SPHttpUtility.HtmlEncode(row2["Title"].ToString())
					}));
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
