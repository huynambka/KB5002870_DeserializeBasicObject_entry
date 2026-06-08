using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help.WebControls;

public class SeeAlsoControl : HelpControlBase
{
	private List<string> m_seeAlsoAssets;

	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (!string.IsNullOrEmpty(m_preRenderErrorGeneral))
		{
			HelpControlBase.RenderErrorAndLogIt(stringBuilder, m_preRenderErrorGeneral, m_preRenderErrorSpecific);
		}
		else if (m_seeAlsoAssets.Count > 0)
		{
			RenderSeeAlsoRelatedItems(m_seeAlsoAssets.ToArray(), stringBuilder);
		}
		writer.Write(stringBuilder.ToString());
	}

	private static string RenderSeeAlsoRelatedItems(string[] helpItemsToRender, StringBuilder sbHtml)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		if (helpItemsToRender == null || helpItemsToRender.Length == 0)
		{
			return string.Empty;
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div id=\"help_SeeAlso\" class=\"");
		sbHtml.Append("ms-HPcdclvSection");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdSideBox");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdSideBoxTop");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdSideBoxTitle");
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(SPResource.GetVersionedString15("HelpRelatedLinksWithTopic", new object[0])));
		sbHtml.Append("</div></div>");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		sbHtml.Append("ms-HPcdSideBoxBody");
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<ul>");
		foreach (string value in helpItemsToRender)
		{
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<li>");
			sbHtml.Append(value);
			sbHtml.Append("</li>");
			sbHtml.Append(Environment.NewLine);
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</ul></div></div></div></div>");
		sbHtml.Append(Environment.NewLine);
		return sbHtml.ToString();
	}

	protected override void GetHelpItemData()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (m_helpItemKey == null)
		{
			throw new ArgumentNullException("HelpItemKey");
		}
		m_seeAlsoAssets = new List<string>();
		SPQueryProvider val = CreateSPQueryProvider();
		try
		{
			string[] array = new string[1] { "Title" };
			SPAssetKey val2 = new SPAssetKey(base.HelpItemKey);
			if (!val2.HelpAssetUrl.EndsWith(".htm", StringComparison.OrdinalIgnoreCase) && !val2.HelpAssetUrl.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			DataTable seeAlsoAssets = val.GetSeeAlsoAssets(val2, array);
			foreach (DataRow row in seeAlsoAssets.Rows)
			{
				if (HelpControlBase.IsValidDataRow(row, array))
				{
					m_seeAlsoAssets.Add(string.Format(m_currCultureInfo, "<a href=\"help.aspx?AssetKey={0}\">{1}</a>", new object[2]
					{
						SPHttpUtility.UrlKeyValueEncode(row["HelpAssetKey"].ToString()),
						SPHttpUtility.HtmlEncode(row["Title"].ToString())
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
