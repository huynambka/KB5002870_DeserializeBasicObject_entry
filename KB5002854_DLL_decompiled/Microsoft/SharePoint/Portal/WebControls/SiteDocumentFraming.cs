using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SiteDocumentFraming : WebControl
{
	private const string k_InitialIFrameSrc = "/_layouts/images/blank.gif";

	private int m_nMinHeight;

	private int m_nFallbackHeight;

	private string m_Source;

	internal string Source
	{
		get
		{
			return m_Source;
		}
		set
		{
			m_Source = value;
		}
	}

	internal static string InitialIFrameSrc => "/_layouts/images/blank.gif";

	internal SiteDocumentFraming(int nMinHeight, int nFallbackHeight)
	{
		m_nMinHeight = nMinHeight;
		m_nFallbackHeight = nFallbackHeight;
	}

	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.Register(Page, "portal.js", false);
		base.OnLoad(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<table class=\"ms-sitedocs-mysiteviewer\" cellpadding=0 cellspacing=0 width='100%' height='100%'");
		HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "Table", writer);
		writer.Write(" style=\"display:none\" ");
		writer.Write("><tr><td width='100%' height='100%' ");
		writer.Write("><IFrame ");
		HttpEncodingUtility.HtmlAttributeEncode("id", ClientID, writer);
		writer.Write(" frameborder=0 width='100%' height='100%'");
		writer.Write(" scrolling='auto'");
		writer.Write(" onload=\"if (!this.src.endsWith('/_layouts/images/blank.gif')) {");
		writer.Write("document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID + "Table") + "').style.display = '';");
		writer.Write("DocAdjustHeight(this, " + m_nMinHeight.ToString(CultureInfo.InvariantCulture) + ", " + m_nFallbackHeight.ToString(CultureInfo.InvariantCulture) + ");");
		writer.Write("}\"");
		if (Source != null)
		{
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", Source, writer);
		}
		else
		{
			writer.Write(" src = '/_layouts/images/blank.gif' ");
		}
		writer.Write("></IFrame></td></tr></table>");
		base.Render(writer);
	}
}
