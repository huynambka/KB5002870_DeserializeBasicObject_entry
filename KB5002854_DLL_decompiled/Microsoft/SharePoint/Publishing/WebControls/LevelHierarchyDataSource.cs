using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LevelHierarchyDataSource : HierarchicalDataSourceControl, IDataSource
{
	public static readonly object EventDataSourceChanged = new object();

	[DefaultValue("")]
	public string HeaderText
	{
		get
		{
			return GetLevelHierarchyView().HeaderText;
		}
		set
		{
			GetLevelHierarchyView().HeaderText = value;
		}
	}

	[DefaultValue("")]
	public string HeaderTemplate
	{
		get
		{
			return GetLevelHierarchyView().HeaderTemplate;
		}
		set
		{
			GetLevelHierarchyView().HeaderTemplate = value;
		}
	}

	[DefaultValue(3)]
	public int NumLevels
	{
		get
		{
			return GetLevelHierarchyView().NumLevels;
		}
		set
		{
			GetLevelHierarchyView().NumLevels = value;
		}
	}

	[DefaultValue(1)]
	public int NumColumns
	{
		get
		{
			return GetLevelHierarchyView().NumColumns;
		}
		set
		{
			GetLevelHierarchyView().NumColumns = value;
		}
	}

	public string Level1StyleTemplate
	{
		get
		{
			return GetLevelHierarchyView().Level1StyleTemplate;
		}
		set
		{
			GetLevelHierarchyView().Level1StyleTemplate = value;
		}
	}

	public string Level2StyleTemplate
	{
		get
		{
			return GetLevelHierarchyView().Level2StyleTemplate;
		}
		set
		{
			GetLevelHierarchyView().Level2StyleTemplate = value;
		}
	}

	public string Level3StyleTemplate
	{
		get
		{
			return GetLevelHierarchyView().Level3StyleTemplate;
		}
		set
		{
			GetLevelHierarchyView().Level3StyleTemplate = value;
		}
	}

	public event EventHandler DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			base.Events.AddHandler(EventDataSourceChanged, value);
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			base.Events.RemoveHandler(EventDataSourceChanged, value);
		}
	}

	private LevelHierarchyDataSourceView GetLevelHierarchyView()
	{
		return GetHierarchicalView("") as LevelHierarchyDataSourceView;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public DataSourceView GetView(string viewName)
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public ICollection GetViewNames()
	{
		return null;
	}

	protected virtual void IDataSourceOnDataSourceChanged(EventArgs e)
	{
		((EventHandler)base.Events[EventDataSourceChanged])?.Invoke(this, e);
	}
}
