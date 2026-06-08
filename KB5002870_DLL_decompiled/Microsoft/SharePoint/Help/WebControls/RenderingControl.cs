using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help.WebControls;

public class RenderingControl : HelpControlBase
{
	private string m_helpTopicText;

	private string m_helpTopicTitle;

	private bool m_isTocRoot;

	private string[] m_hcCss;

	private string[] m_hcScript;

	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (!string.IsNullOrEmpty(m_preRenderErrorGeneral))
		{
			HelpControlBase.RenderErrorAndLogIt(stringBuilder, m_preRenderErrorGeneral, m_preRenderErrorSpecific);
			writer.Write(stringBuilder.ToString());
			HttpContext.Current.Response.Flush();
			HttpContext.Current.Response.End();
			return;
		}
		if (!string.IsNullOrEmpty(m_helpTopicTitle))
		{
			if (m_isTocRoot)
			{
				RenderHeader(stringBuilder, m_helpTopicTitle, bWantConstantSubheader: true, bWantBackgroundImage: true, bWantUnderborder: true);
			}
			else
			{
				RenderHeader(stringBuilder, m_helpTopicTitle, bWantConstantSubheader: false, bWantBackgroundImage: false, bWantUnderborder: true);
			}
		}
		if (!string.IsNullOrEmpty(m_helpTopicText))
		{
			RenderTopicContent(stringBuilder);
		}
		writer.Write(stringBuilder.ToString());
	}

	private void RenderTopicContent(StringBuilder sbHtml)
	{
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.AppendFormat(m_currCultureInfo, "<div id=\"help_topicText\" class=\"{0}\">", new object[1] { "ms-HPcdclvSection" });
		sbHtml.Append(Environment.NewLine);
		sbHtml.AppendFormat(m_currCultureInfo, "<div class=\"{0}\">", new object[1] { "ms-HPArticleBody" });
		sbHtml.Append(Environment.NewLine);
		RenderResourceFiles(sbHtml);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(m_helpTopicText);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div></div>");
		sbHtml.Append(Environment.NewLine);
	}

	protected void RenderResourceFiles(StringBuilder sbHtml)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		if (m_hcCss != null)
		{
			string[] hcCss = m_hcCss;
			foreach (string text in hcCss)
			{
				sbHtml.AppendFormat(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\" >", new object[1] { text });
			}
		}
		if (m_hcScript != null)
		{
			string[] hcScript = m_hcScript;
			foreach (string text2 in hcScript)
			{
				sbHtml.AppendFormat(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"{0}\" ></script>", new object[1] { text2 });
			}
		}
	}

	protected override void GetHelpItemData()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		SPQueryProvider val = CreateSPQueryProvider();
		try
		{
			string[] array = new string[2] { "Title", "ContentTypeId" };
			SPAssetKey val2 = new SPAssetKey(base.HelpItemKey);
			DataTable assetMetadata = val.GetAssetMetadata(val2, array);
			if (!HelpControlBase.IsValidDataRow(assetMetadata.Rows[0], array))
			{
				throw new ArgumentException(SPResource.GetString("HelpItemNotFound", new object[1] { val2.HelpAssetUrl }));
			}
			m_helpTopicTitle = assetMetadata.Rows[0]["Title"].ToString();
			string text = assetMetadata.Rows[0]["ContentTypeId"].ToString();
			SPContentTypeId val3 = default(SPContentTypeId);
			((SPContentTypeId)(ref val3))._002Ector(text);
			if (((SPContentTypeId)(ref val3)).IsChildOf(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652")))
			{
				m_helpTopicText = val.GetAssetFileAsString(val2);
			}
			else if (((SPContentTypeId)(ref val3)).IsChildOf(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F")))
			{
				m_isTocRoot = true;
			}
			if (string.IsNullOrEmpty(m_helpTopicText))
			{
				return;
			}
			array = new string[1] { "Title" };
			assetMetadata = val.GetCollectionResources(val2, array);
			if (assetMetadata.Rows.Count <= 0)
			{
				return;
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			foreach (DataRow row in assetMetadata.Rows)
			{
				if (HelpControlBase.IsValidDataRow(row, array))
				{
					string text2 = row["HelpAssetKey"].ToString();
					if (text2.Contains(".css"))
					{
						list.Add(string.Format(m_currCultureInfo, "helpContent.aspx?AssetKey={0}&lcid={1}&ext={2}", new object[3]
						{
							SPHttpUtility.UrlKeyValueEncode(text2),
							base.Locale,
							"css"
						}));
					}
					if (text2.Contains(".js"))
					{
						list2.Add(string.Format(m_currCultureInfo, "helpContent.aspx?AssetKey={0}&lcid={1}&ext={2}", new object[3]
						{
							SPHttpUtility.UrlKeyValueEncode(text2),
							base.Locale,
							"js"
						}));
					}
				}
			}
			m_hcCss = list.ToArray();
			m_hcScript = list2.ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
