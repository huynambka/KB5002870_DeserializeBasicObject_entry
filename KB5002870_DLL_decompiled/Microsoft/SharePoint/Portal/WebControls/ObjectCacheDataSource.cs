using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ObjectCacheDataSource : DataSourceControl
{
	public const string DefaultViewName = "DefaultView";

	private ObjectCacheDataSourceView _view;

	public string WebUrl
	{
		get
		{
			return GetView().WebUrl;
		}
		set
		{
			GetView().WebUrl = value;
		}
	}

	public string ListName
	{
		get
		{
			return GetView().ListName;
		}
		set
		{
			GetView().ListName = value;
		}
	}

	public string SelectCommand
	{
		get
		{
			return GetView().SelectCommand;
		}
		set
		{
			GetView().SelectCommand = value;
		}
	}

	public uint RowLimit
	{
		get
		{
			return GetView().RowLimit;
		}
		set
		{
			GetView().RowLimit = value;
		}
	}

	protected override DataSourceView GetView(string viewName)
	{
		if (viewName == null || (viewName.Length != 0 && viewName != "DefaultView"))
		{
			throw new ArgumentNullException("viewName");
		}
		return GetView();
	}

	public ObjectCacheDataSourceView GetView()
	{
		if (_view == null)
		{
			_view = new ObjectCacheDataSourceView(this, "DefaultView");
		}
		return _view;
	}
}
