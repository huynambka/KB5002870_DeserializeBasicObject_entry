using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsTaxonomyDataSourceView : BaseTableOfContentsDataSourceView
{
	public bool StartFromCurrentNode { get; set; }

	protected override string SiteMapNodeUrl
	{
		get
		{
			if (StartFromCurrentNode)
			{
				return HttpContext.Current.Request.RawUrl;
			}
			return base.SiteMapNodeUrl;
		}
	}

	public TableOfContentsTaxonomyDataSourceView(TaxonomySiteMapProvider provider)
		: base(provider)
	{
	}
}
