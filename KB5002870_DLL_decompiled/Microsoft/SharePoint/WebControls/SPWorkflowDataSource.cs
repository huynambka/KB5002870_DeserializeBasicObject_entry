using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkflowDataSource : DataSourceControl, IDataSource, IDisposable
{
	private const string DefaultViewName = "DefaultView";

	private SPWorkflowDataSourceView _dataView;

	private string[] _viewNames;

	public string BaseTemplateId
	{
		get
		{
			return _dataView.BaseTemplateId;
		}
		set
		{
			_dataView.BaseTemplateId = value;
		}
	}

	public string AssociatedTemplateId
	{
		get
		{
			return _dataView.AssociatedTemplateId;
		}
		set
		{
			_dataView.AssociatedTemplateId = value;
		}
	}

	public string ListId
	{
		get
		{
			return _dataView.ListId;
		}
		set
		{
			_dataView.ListId = value;
		}
	}

	public int ItemId
	{
		get
		{
			return _dataView.ItemId;
		}
		set
		{
			_dataView.ItemId = value;
		}
	}

	public string FieldXml
	{
		get
		{
			return _dataView.FieldXml;
		}
		set
		{
			_dataView.FieldXml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => _dataView.SelectParameters;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection InsertParameters => _dataView.InsertParameters;

	public SPWorkflowDataSource()
	{
		_dataView = new SPWorkflowDataSourceView(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataSourceView GetView(string viewName)
	{
		return _dataView;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override ICollection GetViewNames()
	{
		if (_viewNames == null)
		{
			_viewNames = new string[1] { "DefaultView" };
		}
		return _viewNames;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
		if (_dataView != null)
		{
			_dataView.Dispose();
		}
		base.Dispose();
	}
}
