using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariationTopSitesDataSourceView : VariationDataSourceView
{
	public VariationTopSitesDataSourceView(IDataSource owner, string name)
		: base(owner, name)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		return GetVariations(base.Filter, base.CurrentVariationSite);
	}

	internal static IEnumerable GetVariations(string filter, PublishingWeb currentVariationSite)
	{
		if (currentVariationSite == null)
		{
			return new VariationEnumerable();
		}
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return new VariationEnumerable(context.Site, filter, PublishingWeb.GetPublishingWeb(context.Web).Label);
	}
}
