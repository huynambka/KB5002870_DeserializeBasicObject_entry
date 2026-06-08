using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BdcDataSource : DataSourceControl, INamingContainer, ISampleData
{
	private const string DEFAULTVIEWNAME = "DefaultView";

	private BdcDataSourceView associatedView;

	private ICollection viewNames;

	private bool connectionExplicitlyOpened;

	[DefaultValue("")]
	public string Application
	{
		get
		{
			return AssociatedView.Application;
		}
		set
		{
			AssociatedView.Application = value;
		}
	}

	[DefaultValue("")]
	public string Entity
	{
		get
		{
			return AssociatedView.EntityName;
		}
		set
		{
			AssociatedView.EntityName = value;
		}
	}

	[DefaultValue("")]
	public string AssociationName
	{
		get
		{
			return AssociatedView.AssociationName;
		}
		set
		{
			AssociatedView.AssociationName = value;
		}
	}

	[DefaultValue("")]
	public object[] ItemIDs
	{
		get
		{
			return AssociatedView.ItemIDs;
		}
		set
		{
			AssociatedView.ItemIDs = value;
		}
	}

	[DefaultValue("")]
	public string ViewName
	{
		get
		{
			return AssociatedView.ViewName;
		}
		set
		{
			AssociatedView.ViewName = value;
		}
	}

	[DefaultValue(0)]
	public int MaxRows
	{
		get
		{
			return AssociatedView.MaxRows;
		}
		set
		{
			AssociatedView.MaxRows = value;
		}
	}

	[DefaultValue(BdcDataSourceMode.List)]
	public BdcDataSourceMode Mode
	{
		get
		{
			return AssociatedView.Mode;
		}
		set
		{
			AssociatedView.Mode = value;
		}
	}

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => AssociatedView.SelectParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection FilterParameters => AssociatedView.FilterParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SourceEntityParameters => AssociatedView.SourceEntityParameters;

	[DefaultValue(null)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string Sort
	{
		get
		{
			return AssociatedView.Sort;
		}
		set
		{
			AssociatedView.Sort = value;
		}
	}

	[DefaultValue("")]
	public string SharedResourceProviderName
	{
		get
		{
			return AssociatedView.SharedResourceProviderName;
		}
		set
		{
			AssociatedView.SharedResourceProviderName = value;
		}
	}

	[DefaultValue("")]
	public bool Enabled
	{
		get
		{
			return AssociatedView.Enabled;
		}
		set
		{
			AssociatedView.Enabled = value;
		}
	}

	public bool ShowSampleData
	{
		get
		{
			return AssociatedView.ShowSampleData;
		}
		set
		{
			AssociatedView.ShowSampleData = value;
		}
	}

	public bool ReturnedAnyData => AssociatedView.ReturnedAnyData;

	public string ErrorMessage => AssociatedView.ErrorMessage;

	public EntityInstanceCollection ParentEntityInstances => AssociatedView.ParentEntityInstances;

	private BdcDataSourceView AssociatedView
	{
		get
		{
			if (associatedView == null)
			{
				associatedView = new BdcDataSourceView(this, "DefaultView", Context);
			}
			return associatedView;
		}
	}

	public BdcDataSource()
	{
	}

	public BdcDataSource(BdcDataSourceMode mode, string application, string entity, string associationName, object[] itemIDs)
	{
		Mode = mode;
		Application = application;
		Entity = entity;
		AssociationName = associationName;
		ItemIDs = itemIDs;
	}

	public void OpenConnection()
	{
		AssociatedView.OpenConnection();
		connectionExplicitlyOpened = true;
	}

	public void CloseConnection()
	{
		if (connectionExplicitlyOpened)
		{
			AssociatedView.CloseConnection();
		}
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return AssociatedView.Select(arguments);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.LoadComplete += LoadCompleteEventHandler;
	}

	protected override void OnUnload(EventArgs e)
	{
		CloseConnection();
		base.OnUnload(e);
	}

	protected override DataSourceView GetView(string viewName)
	{
		if (viewName == null || (viewName.Length != 0 && viewName != "DefaultView"))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)5940), "viewName");
		}
		return AssociatedView;
	}

	protected override ICollection GetViewNames()
	{
		if (viewNames == null)
		{
			viewNames = new string[1] { "DefaultView" };
		}
		return viewNames;
	}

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
			((IStateManager)AssociatedView).LoadViewState(triplet.Second);
		}
	}

	protected override void TrackViewState()
	{
		base.TrackViewState();
		if (associatedView != null)
		{
			((IStateManager)associatedView).TrackViewState();
		}
	}

	protected override object SaveViewState()
	{
		Triplet triplet = new Triplet();
		triplet.First = base.SaveViewState();
		if (associatedView != null)
		{
			triplet.Second = ((IStateManager)associatedView).SaveViewState();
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
