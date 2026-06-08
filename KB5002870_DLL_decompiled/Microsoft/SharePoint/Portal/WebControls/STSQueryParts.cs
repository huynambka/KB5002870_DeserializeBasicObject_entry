using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:stsqueryparts")]
public class STSQueryParts : CacheableWebPart
{
	protected QueryType m_strQueryType = QueryType.NewestSites;

	[DefaultValue(QueryType.NewestSites)]
	[Resources("SiteRegQueryPartsWebpart_Property_Query_Text", "", "SiteRegQueryPartsWebpart_Property_Query_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public QueryType Query
	{
		get
		{
			return m_strQueryType;
		}
		set
		{
			m_strQueryType = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
	}

	protected static HtmlMenu CreateActionMenusTemplates()
	{
		return new HtmlMenu();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter HtwWriter)
	{
		base.RenderWebPart(HtwWriter);
	}

	protected static void RenderHtml(HtmlTextWriter HtwWriter, SPListItem item)
	{
	}

	protected void RenderNewestStiesHtml(HtmlTextWriter HtwWriter, SPListItem item)
	{
	}

	protected void RenderGroupHeader(HtmlTextWriter HtwWriter, string strGrp)
	{
	}

	protected static string GenerateMenuButtonHtmlForSitesLst(SPListItem item, HtmlMenu mnuToUse)
	{
		return "";
	}
}
