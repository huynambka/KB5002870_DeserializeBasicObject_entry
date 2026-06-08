using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariationHierarchicalTopSitesDataSourceView : VariationHierarchicalDataSourceView
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		return (IHierarchicalEnumerable)VariationTopSitesDataSourceView.GetVariations(base.Filter, base.CurrentVariationSite);
	}
}
