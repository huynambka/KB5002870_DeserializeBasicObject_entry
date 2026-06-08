using System;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.Help.WebControls;

public class BreadCrumbsControl : HelpControlBase
{
	private string itemBreadCrumbs;

	protected override void Render(HtmlTextWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder(8192);
		if (!string.IsNullOrEmpty(m_preRenderErrorGeneral))
		{
			HelpControlBase.RenderErrorAndLogIt(stringBuilder, m_preRenderErrorGeneral, m_preRenderErrorSpecific);
			return;
		}
		RenderBreadcrumbsStandardTop(stringBuilder, itemBreadCrumbs);
		writer.Write(stringBuilder.ToString());
	}

	protected void RenderBreadcrumbsStandardTop(StringBuilder sbHtml, string breadCrumb)
	{
		if (sbHtml == null)
		{
			throw new ArgumentNullException("sbHtml");
		}
		if (itemBreadCrumbs != null)
		{
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("<div id=\"help_breadcrumbs\" class=\"");
			sbHtml.Append("ms-HPBreadcrumbsDiv");
			sbHtml.Append("\">");
			sbHtml.Append(breadCrumb);
			sbHtml.Append(Environment.NewLine);
			sbHtml.Append("</div>");
			sbHtml.Append(Environment.NewLine);
		}
	}

	protected override void GetHelpItemData()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPQueryProvider val = CreateSPQueryProvider();
		try
		{
			SPAssetKey queryAssetKey = new SPAssetKey(base.HelpItemKey);
			itemBreadCrumbs = GetNodeBreadcrumbs(queryAssetKey, val, showCurrentItem: false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
