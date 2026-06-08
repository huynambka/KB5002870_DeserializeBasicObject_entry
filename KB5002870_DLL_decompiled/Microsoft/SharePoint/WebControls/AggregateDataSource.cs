using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[ProxyDesigner("Microsoft.Web.Design.Remote.FpHierarchicalDataSourceProxyDesigner, Microsoft.Web.Design.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AggregateDataSource : HierarchicalDataSourceControl, IDataSource, ISampleData
{
	private const string DefaultViewName = "DefaultView";

	private AggregateDataSourceView _view;

	[Browsable(false)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[WebPartStorage(Storage.None)]
	public DataSourceCollection Sources => GetView().Sources;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public string DataSourcesString
	{
		get
		{
			return GetView().DataSourcesString;
		}
		set
		{
			GetView().DataSourcesString = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string Aggregate
	{
		get
		{
			return GetView().Aggregate;
		}
		set
		{
			GetView().Aggregate = value;
		}
	}

	[DefaultValue("false")]
	public string IsSynchronous
	{
		get
		{
			return GetView().IsSynchronous;
		}
		set
		{
			GetView().IsSynchronous = value;
		}
	}

	public bool HasSeparateRoot => GetView().HasSeparateRoot;

	[DefaultValue("false")]
	public string SeparateRoot
	{
		get
		{
			return GetView().SeparateRoot;
		}
		set
		{
			GetView().SeparateRoot = value;
		}
	}

	[DefaultValue("dsQueryResponse")]
	public string RootName
	{
		get
		{
			return GetView().RootName;
		}
		set
		{
			GetView().RootName = value;
		}
	}

	[DefaultValue("Rows")]
	public string RowsName
	{
		get
		{
			return GetView().RowsName;
		}
		set
		{
			GetView().RowsName = value;
		}
	}

	[DefaultValue(false)]
	public bool ShowSampleData
	{
		get
		{
			return GetView().ShowSampleData;
		}
		set
		{
			GetView().ShowSampleData = value;
		}
	}

	event EventHandler IDataSource.DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			((IHierarchicalDataSource)this).DataSourceChanged += value;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			((IHierarchicalDataSource)this).DataSourceChanged -= value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override ControlCollection CreateControlCollection()
	{
		return new ControlCollection(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public AggregateDataSourceView GetView()
	{
		if (_view == null)
		{
			_view = CreateDataSourceView("DefaultView");
			if (base.IsTrackingViewState)
			{
				((IStateManager)_view).TrackViewState();
			}
		}
		return _view;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		return GetView();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	DataSourceView IDataSource.GetView(string viewName)
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	ICollection IDataSource.GetViewNames()
	{
		return null;
	}

	protected virtual AggregateDataSourceView CreateDataSourceView(string viewName)
	{
		return new AggregateDataSourceView(this, Context);
	}
}
