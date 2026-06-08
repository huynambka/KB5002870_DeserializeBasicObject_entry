using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CategoryWebPartDataSource : LevelHierarchyDataSource
{
	private CategoryWebPartDataSourceView view;

	public string WebUrl
	{
		get
		{
			return GetCategoryWebPartViewView().WebUrl;
		}
		set
		{
			GetCategoryWebPartViewView().WebUrl = value;
		}
	}

	public string SourceListName
	{
		get
		{
			return GetCategoryWebPartViewView().SourceListName;
		}
		set
		{
			GetCategoryWebPartViewView().SourceListName = value;
		}
	}

	public string ViewID
	{
		get
		{
			return GetCategoryWebPartViewView().ViewID;
		}
		set
		{
			GetCategoryWebPartViewView().ViewID = value;
		}
	}

	private CategoryWebPartDataSourceView GetCategoryWebPartViewView()
	{
		return ((HierarchicalDataSourceControl)(object)this).GetHierarchicalView("") as CategoryWebPartDataSourceView;
	}

	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		if (view == null)
		{
			view = new CategoryWebPartDataSourceView();
		}
		return (HierarchicalDataSourceView)(object)view;
	}
}
