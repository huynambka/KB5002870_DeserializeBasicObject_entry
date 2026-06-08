using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariationHierarchicalParentsDataSourceView : VariationHierarchicalDataSourceView
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		return (IHierarchicalEnumerable)VariationParentsDataSourceView.GetVariations(base.Filter, base.CurrentVariationSite);
	}
}
