using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsTaxonomyDataSource : BaseTableOfContentsDataSource
{
	private TableOfContentsTaxonomyDataSourceView view;

	public bool StartFromCurrentNode
	{
		get
		{
			EnsureView();
			return view.StartFromCurrentNode;
		}
		set
		{
			EnsureView();
			view.StartFromCurrentNode = value;
		}
	}

	public TableOfContentsTaxonomyDataSource(TaxonomySiteMapProvider provider)
		: base(provider)
	{
	}

	private void EnsureView()
	{
		if (view == null)
		{
			view = new TableOfContentsTaxonomyDataSourceView((TaxonomySiteMapProvider)base.Provider);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		EnsureView();
		return view;
	}
}
