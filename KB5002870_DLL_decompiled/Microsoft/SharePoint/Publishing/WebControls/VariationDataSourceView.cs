using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class VariationDataSourceView : DataSourceView
{
	private string filter;

	protected PublishingWeb CurrentVariationSite
	{
		get
		{
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
			if (!publishingWeb.IsInVariationHierarchy)
			{
				return null;
			}
			return publishingWeb;
		}
	}

	internal string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
		}
	}

	protected VariationDataSourceView(IDataSource owner, string name)
		: base(owner, name)
	{
	}
}
