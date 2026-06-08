using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BdcDataSource : DataSourceControl, INamingContainer, ISampleData
{
	private BdcDataSourceView _view;

	private bool connectionExplicitlyOpened;

	[DefaultValue("")]
	public string MetadataFile
	{
		get
		{
			return GetView().MetadataFile;
		}
		set
		{
			GetView().MetadataFile = value;
		}
	}

	[DefaultValue("")]
	public string LobSystemInstanceName
	{
		get
		{
			return GetView().LobSystemInstanceName;
		}
		set
		{
			GetView().LobSystemInstanceName = value;
		}
	}

	[DefaultValue("")]
	public string EntityNamespace
	{
		get
		{
			return GetView().EntityNamespace;
		}
		set
		{
			GetView().EntityNamespace = value;
		}
	}

	[DefaultValue("")]
	public string EntityName
	{
		get
		{
			return GetView().EntityName;
		}
		set
		{
			GetView().EntityName = value;
		}
	}

	[DefaultValue(0)]
	public long EntityId
	{
		get
		{
			return GetView().EntityId;
		}
		set
		{
			GetView().EntityId = value;
		}
	}

	[DefaultValue("")]
	public string AssociationName
	{
		get
		{
			return GetView().AssociationName;
		}
		set
		{
			GetView().AssociationName = value;
		}
	}

	[DefaultValue(null)]
	public object[] ItemIDs
	{
		get
		{
			return GetView().ItemIDs;
		}
		set
		{
			GetView().ItemIDs = value;
		}
	}

	[DefaultValue("")]
	public string SpecificFinderName
	{
		get
		{
			return GetView().SpecificFinderName;
		}
		set
		{
			GetView().SpecificFinderName = value;
		}
	}

	[DefaultValue("")]
	public string FinderName
	{
		get
		{
			return GetView().FinderName;
		}
		set
		{
			GetView().FinderName = value;
		}
	}

	[DefaultValue(0)]
	public int MaxRows
	{
		get
		{
			return GetView().MaxRows;
		}
		set
		{
			GetView().MaxRows = value;
		}
	}

	[DefaultValue(BdcDataSourceMode.List)]
	public BdcDataSourceMode Mode
	{
		get
		{
			return GetView().Mode;
		}
		set
		{
			GetView().Mode = value;
		}
	}

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => GetView().SelectParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection FilterParameters => GetView().FilterParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SourceEntityParameters => GetView().SourceEntityParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string Sort
	{
		get
		{
			return GetView().Sort;
		}
		set
		{
			GetView().Sort = value;
		}
	}

	[DefaultValue(false)]
	public bool Enabled
	{
		get
		{
			return GetView().Enabled;
		}
		set
		{
			GetView().Enabled = value;
		}
	}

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

	public bool ReturnedAnyData => GetView().ReturnedAnyData;

	[DefaultValue("")]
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

	[DefaultValue("")]
	public string InsertCommand
	{
		get
		{
			return GetView().InsertCommand;
		}
		set
		{
			GetView().InsertCommand = value;
		}
	}

	[DefaultValue("")]
	public string UpdateCommand
	{
		get
		{
			return GetView().UpdateCommand;
		}
		set
		{
			GetView().UpdateCommand = value;
		}
	}

	[DefaultValue("")]
	public string DeleteCommand
	{
		get
		{
			return GetView().DeleteCommand;
		}
		set
		{
			GetView().DeleteCommand = value;
		}
	}

	[DefaultValue(null)]
	public SPList List
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "List"))
			{
				return null;
			}
			return GetView().List;
		}
		set
		{
			GetView().List = value;
		}
	}

	public ICollection<IEntityInstance> ParentEntityInstances => GetView().ParentEntityInstances;

	public BdcDataSource()
	{
	}

	public BdcDataSource(BdcDataSourceMode mode, string metadataFile, string lobSystemInstanceName, string entityNamespace, string entityName, string associationName, object[] itemIDs)
	{
		Mode = mode;
		MetadataFile = metadataFile;
		LobSystemInstanceName = lobSystemInstanceName;
		EntityNamespace = entityNamespace;
		EntityName = entityName;
		AssociationName = associationName;
		ItemIDs = itemIDs;
	}

	public BdcDataSource(SPList list, string strFinderName, string strViewXml)
	{
		List = list;
		SPListDataSource dataSource = list.DataSource;
		MetadataFile = dataSource.GetProperty("Service");
		EntityName = dataSource.GetProperty("Entity");
		EntityNamespace = dataSource.GetProperty("EntityNamespace");
		SpecificFinderName = dataSource.GetProperty("SpecificFinder");
		LobSystemInstanceName = dataSource.GetProperty("LobSystemInstance");
		FinderName = strFinderName;
		SelectCommand = strViewXml;
		InsertCommand = strViewXml;
		UpdateCommand = strViewXml;
		DeleteCommand = strViewXml;
	}

	public void OpenConnection()
	{
		GetView().OpenConnection();
		connectionExplicitlyOpened = true;
	}

	public void CloseConnection()
	{
		if (connectionExplicitlyOpened)
		{
			GetView().CloseConnection();
		}
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return GetView().Select(arguments);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.LoadComplete += LoadCompleteEventHandler;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		CloseConnection();
		base.OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataSourceView GetView(string viewName)
	{
		if (!string.IsNullOrEmpty(viewName))
		{
			bool flag = false;
			ICollection viewNames = GetViewNames();
			foreach (string item in viewNames)
			{
				if (item == viewName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException(SPResource.GetString("BDCDataSourceViewNotValid"), "viewName");
			}
		}
		return GetView();
	}

	internal BdcDataSourceView GetView()
	{
		if (_view == null)
		{
			_view = new BdcDataSourceView(this, string.Empty, Context);
		}
		return _view;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override ICollection GetViewNames()
	{
		return Mode switch
		{
			BdcDataSourceMode.AssociationList => new string[1] { SpecificFinderName }, 
			BdcDataSourceMode.Item => new string[1] { SpecificFinderName }, 
			BdcDataSourceMode.List => new string[1] { FinderName }, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCUnknownDataMode"), new object[1] { Mode })), 
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		Triplet triplet = (Triplet)savedState;
		if (savedState == null)
		{
			base.LoadViewState(null);
			return;
		}
		base.LoadViewState(triplet.First);
		if (triplet.Second != null)
		{
			((IStateManager)GetView()).LoadViewState(triplet.Second);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void TrackViewState()
	{
		base.TrackViewState();
		if (_view != null)
		{
			((IStateManager)_view).TrackViewState();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveViewState()
	{
		Triplet triplet = new Triplet();
		triplet.First = base.SaveViewState();
		if (_view != null)
		{
			triplet.Second = ((IStateManager)_view).SaveViewState();
		}
		if (triplet.First == null && triplet.Second == null)
		{
			return null;
		}
		return triplet;
	}

	private void LoadCompleteEventHandler(object sender, EventArgs e)
	{
		SelectParameters.UpdateValues(Context, this);
	}
}
