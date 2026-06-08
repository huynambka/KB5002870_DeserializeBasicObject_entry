using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Help.WebControls;

public abstract class HelpControlBase : WebControl
{
	protected string m_helpItemKey;

	protected uint m_lcid;

	protected string m_preRenderErrorGeneral;

	protected string m_preRenderErrorSpecific;

	protected CultureInfo m_currCultureInfo;

	protected bool m_isRTL;

	public string HelpItemKey
	{
		get
		{
			return m_helpItemKey;
		}
		set
		{
			m_helpItemKey = value;
		}
	}

	public uint Locale
	{
		get
		{
			return m_lcid;
		}
		set
		{
			m_lcid = value;
		}
	}

	internal HelpControlBase()
	{
		try
		{
			m_currCultureInfo = CultureInfo.CurrentUICulture;
			m_lcid = (uint)m_currCultureInfo.LCID;
			string text = (string)HttpContext.GetGlobalResourceObject("wss", "multipages_direction_dir_value", CultureInfo.CurrentUICulture);
			if (!string.IsNullOrEmpty(text) && text.Equals("rtl", StringComparison.OrdinalIgnoreCase))
			{
				m_isRTL = true;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			if (m_currCultureInfo == null)
			{
				m_currCultureInfo = CultureInfo.CurrentUICulture;
			}
			m_isRTL = m_currCultureInfo.TextInfo.IsRightToLeft;
		}
		catch (MissingManifestResourceException)
		{
			m_isRTL = m_currCultureInfo.TextInfo.IsRightToLeft;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		base.OnPreRender(e);
		try
		{
			SPAssetKey key = null;
			if (!string.IsNullOrEmpty(m_helpItemKey))
			{
				key = new SPAssetKey(m_helpItemKey);
			}
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (key == null || HelpContextManager.IsProductHelpAsset(key) || HelpContextManager.IsCurrentSiteCatalogAsset(key))
				{
					GetHelpItemData();
				}
				else
				{
					m_preRenderErrorGeneral = SPResource.GetVersionedString15("HelpUIGenericErrorTitle", new object[0]);
					m_preRenderErrorSpecific = SPResource.GetString("HelpFileNotExistInSharePoint", new object[1] { key.HelpAssetUrl });
				}
			});
		}
		catch (IOException)
		{
			SPAssetKey val = new SPAssetKey(m_helpItemKey);
			m_preRenderErrorGeneral = SPResource.GetVersionedString15("HelpUIGenericErrorTitle", new object[0]);
			m_preRenderErrorSpecific = SPResource.GetString("HelpFileNotExistInSharePoint", new object[1] { val.HelpAssetUrl });
		}
		string text = "\r\n            function SelectHelpCollectionByKeyword(strKeyword, strTargetUrl)\r\n            {\r\n                if (typeof(parent) != 'undefined')\r\n                {\r\n                    try\r\n                    {\r\n                        parent.HelpSelectSourceByKeyword(strKeyword);\r\n                    }\r\n                    catch(err)\r\n                    {\r\n                    }\r\n                }\r\n                window.location = strTargetUrl;\r\n            }\r\n";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "SelectHelpCollectionByKeyword"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "SelectHelpCollectionByKeyword", text);
		}
	}

	protected static void RenderNavigBarPadding(StringBuilder sbHtml)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		sbHtml.Append("<td><img class=\"");
		sbHtml.Append("ms-HPNavigSlicePadding");
		sbHtml.Append("\" src=\"");
		sbHtml.Append(SPUtility.ContextImagesRoot);
		sbHtml.Append("HSlice.Png");
		sbHtml.Append("\" alt=\"\" /></td>");
		sbHtml.Append(Environment.NewLine);
	}

	protected void RenderHeader(StringBuilder sbHtml, string sPageHeader, bool bWantConstantSubheader, bool bWantBackgroundImage, bool bWantUnderborder)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div id=\"help_topicTitle\" class=\"");
		if (bWantBackgroundImage)
		{
			sbHtml.Append("ms-HPHomeHeader");
		}
		else if (bWantUnderborder)
		{
			sbHtml.Append("ms-HPcdclvAssistTitleCont");
		}
		else
		{
			sbHtml.Append("ms-HPcdclvTitleCont");
		}
		sbHtml.Append("\">");
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("<div class=\"");
		if (bWantBackgroundImage)
		{
			sbHtml.Append("ms-HPStandardHeader1");
		}
		else if (bWantUnderborder)
		{
			sbHtml.Append("ms-HPcdclvAssistTitle");
		}
		else
		{
			sbHtml.Append("ms-HPcdclvTitle");
		}
		sbHtml.Append("\">");
		sbHtml.Append(SPHttpUtility.HtmlEncode(sPageHeader));
		sbHtml.Append("</div>");
		if (bWantConstantSubheader)
		{
			sbHtml.Append(Environment.NewLine);
			sbHtml.AppendFormat(m_currCultureInfo, "<div class=\"{0}\">{1}</div>", new object[2]
			{
				"ms-HPStandardHeader2",
				SPHttpUtility.HtmlEncode(SPResource.GetString("HelpSubheaderUnderRootCategory", new object[0]))
			});
		}
		sbHtml.Append(Environment.NewLine);
		sbHtml.Append("</div>");
		sbHtml.Append(Environment.NewLine);
	}

	protected static void RenderErrorAndLogIt(StringBuilder sbHtml, string sErrorInfoGeneral, string sErrorInfoSpecific)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		if (string.IsNullOrEmpty(sErrorInfoGeneral))
		{
			return;
		}
		sbHtml.Append(sErrorInfoGeneral);
		sbHtml.Append(string.Empty);
		sbHtml.Append(string.Empty);
		sbHtml.Append(sErrorInfoSpecific);
		ULS.SendTraceTag(913782070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ServerHelp, (ULSTraceLevel)50, "{0}", new object[1] { sbHtml.ToString() });
		sbHtml.Remove(0, sbHtml.Length);
		if (!string.IsNullOrEmpty(sErrorInfoSpecific))
		{
			sbHtml.Append("<div id=\"help_topicTitle\" class=\"");
			sbHtml.Append("ms-HPcdclvAssistTitleCont");
			sbHtml.Append("\">");
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div class=\"");
			sbHtml.Append("ms-HPcdclvAssistTitle");
			sbHtml.Append("\">");
			sbHtml.Append(SPHttpUtility.HtmlEncode(sErrorInfoGeneral));
			sbHtml.Append("</div>");
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("</div>");
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div class=\"");
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				sbHtml.Append("ms-HPcdclvErrorMessage");
			}
			else
			{
				sbHtml.Append("ms-HPTopicsListLineItemText");
			}
			sbHtml.Append("\">");
			sbHtml.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(sErrorInfoSpecific));
			sbHtml.Append("</div>");
		}
		else
		{
			sbHtml.Length = 0;
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div class=\"");
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				sbHtml.Append("ms-HPcdclvErrorMessage");
			}
			else
			{
				sbHtml.Append("ms-HPTopicsListLineItemText");
			}
			sbHtml.Append("\">");
			sbHtml.Append(SPHttpUtility.HtmlEncode(sErrorInfoGeneral));
			sbHtml.Append("</div>");
		}
	}

	internal SPQueryProvider CreateSPQueryProvider()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (m_helpItemKey == null)
		{
			throw new ArgumentNullException("HelpItemKey");
		}
		return new SPQueryProvider(new SPAssetKey(m_helpItemKey), Locale);
	}

	protected virtual void GetHelpItemData()
	{
	}

	internal string GetNodeBreadcrumbs(SPAssetKey queryAssetKey, SPQueryProvider queryProvider, bool showCurrentItem)
	{
		if (queryAssetKey == null)
		{
			throw new ArgumentNullException("queryAssetKey");
		}
		if (queryProvider == null)
		{
			throw new ArgumentNullException("queryProvider");
		}
		string[] array = new string[1] { "Title" };
		DataTable breadcrumbs = queryProvider.GetBreadcrumbs(queryAssetKey, array);
		string format = "<a href=\"help.aspx?AssetKey={0}\"> {1}</a>";
		string format2 = "{1} > {0}";
		string text = null;
		for (int i = 0; i < breadcrumbs.Rows.Count; i++)
		{
			DataRow dataRow = breadcrumbs.Rows[i];
			if (!IsValidDataRow(dataRow, array))
			{
				continue;
			}
			string text2 = dataRow["Title"].ToString();
			string text3 = dataRow["HelpAssetKey"].ToString();
			if (i == 0)
			{
				if (showCurrentItem)
				{
					text = text2;
				}
				continue;
			}
			string text4 = string.Format(m_currCultureInfo, format, new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(text3),
				SPHttpUtility.HtmlEncode(text2)
			});
			text = ((!string.IsNullOrEmpty(text)) ? string.Format(m_currCultureInfo, format2, new object[2] { text, text4 }) : text4);
		}
		string text5 = string.Format(m_currCultureInfo, "<a href=\"javascript:SelectHelpCollectionByKeyword('{0}','help.aspx?Key={0}&Lcid={1}');\">{2}</a>", new object[3]
		{
			SPHttpUtility.UrlKeyValueEncode("HelpContents"),
			m_lcid,
			SPHttpUtility.HtmlEncode(SPResource.GetString("HelpUITitleHome", new object[0]))
		});
		if (string.IsNullOrEmpty(text))
		{
			return text5;
		}
		return string.Format(m_currCultureInfo, format2, new object[2] { text, text5 });
	}

	internal static bool IsValidDataRow(DataRow row, string[] columNames)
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
