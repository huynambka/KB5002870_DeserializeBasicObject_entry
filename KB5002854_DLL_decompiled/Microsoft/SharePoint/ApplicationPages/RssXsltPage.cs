using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RssXsltPage : LayoutsPageBase
{
	protected Label ContentFrameDescription;

	protected Label ContentFrameTitle;

	protected Label LastModified;

	protected HtmlGenericControl HtmlRootTag;

	protected override bool AllowAnonymousAccess => true;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
		if (value.HasValue)
		{
			SPList list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(value.Value, true);
			if (list.Direction == "rtl" || list.Direction == "ltr")
			{
				HtmlRootTag.Attributes["dir"] = list.Direction;
			}
		}
		ContentFrameTitle.Text = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("RssXslt_ContentFrameTitle", new object[0]), "<a href='{channel/link}'><xsl:value-of select='channel/title'/></a>");
		ContentFrameDescription.Text = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("RssXslt_ContentFrameDescription", new object[0]), "<a id=\"feedlink\">", "</a>");
		string value2 = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("RssXslt_LastModified", new object[0]), "<xsl:value-of select='pubDate' />", "<xsl:apply-templates select='author' />");
		string value3 = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("RssXslt_LastModifiedAt", new object[0]), "<xsl:value-of select='pubDate' />");
		string value4 = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("RssXslt_LastModifiedBy", new object[0]), "<xsl:apply-templates select='author' />");
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<xsl:choose>");
		stringBuilder.Append("<xsl:when test='number(string-length(pubDate)) != 0'>");
		stringBuilder.Append("<xsl:choose>");
		stringBuilder.Append("<xsl:when test='number(string-length(author)) != 0'>");
		stringBuilder.Append(value2);
		stringBuilder.Append("</xsl:when>");
		stringBuilder.Append("<xsl:otherwise>");
		stringBuilder.Append(value3);
		stringBuilder.Append("</xsl:otherwise>");
		stringBuilder.Append("</xsl:choose>");
		stringBuilder.Append("</xsl:when>");
		stringBuilder.Append("<xsl:otherwise>");
		stringBuilder.Append("<xsl:if test='number(string-length(author)) != 0'>");
		stringBuilder.Append(value4);
		stringBuilder.Append("</xsl:if>");
		stringBuilder.Append("</xsl:otherwise>");
		stringBuilder.Append("</xsl:choose>");
		LastModified.Text = stringBuilder.ToString();
	}
}
