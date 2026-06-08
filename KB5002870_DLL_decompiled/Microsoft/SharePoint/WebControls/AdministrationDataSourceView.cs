using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class AdministrationDataSourceView : DataSourceView, IStateManager
{
	private bool m_tracking;

	private StateBag m_viewState;

	private ParameterCollection m_selectParameters;

	private HttpContext m_context;

	private DataSourceControl m_owner;

	protected HttpContext Context => m_context;

	protected DataSourceControl Owner => m_owner;

	public ParameterCollection SelectParameters
	{
		get
		{
			if (m_selectParameters == null)
			{
				m_selectParameters = new ParameterCollection();
				m_selectParameters.ParametersChanged += SelectParametersChangedEventHandler;
				if (m_tracking)
				{
					((IStateManager)m_selectParameters).TrackViewState();
				}
			}
			return m_selectParameters;
		}
	}

	protected StateBag ViewState
	{
		get
		{
			if (m_viewState == null)
			{
				m_viewState = new StateBag();
				if (m_tracking)
				{
					((IStateManager)m_viewState).TrackViewState();
				}
			}
			return m_viewState;
		}
	}

	public bool IsTrackingViewState => m_tracking;

	public override bool CanSort => false;

	public override bool CanPage => false;

	public override bool CanRetrieveTotalRowCount => false;

	public override bool CanDelete => false;

	public override bool CanInsert => false;

	public override bool CanUpdate => false;

	protected virtual int TotalRowCount => 0;

	protected AdministrationDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName)
	{
		m_owner = owner;
		m_context = context;
	}

	protected virtual void ParseParameters(IDictionary parameterValues)
	{
	}

	protected static T GetFarmObject<T>(IDictionary parameterValues, string parameterName) where T : SPPersistedObject
	{
		string g = (string)parameterValues[parameterName];
		try
		{
			return SPFarm.Local.GetObject(new Guid(g)) as T;
		}
		catch
		{
		}
		return null;
	}

	protected static Guid GetIdAsGuid(IDictionary parameterValues, string parameterName)
	{
		string text = (string)parameterValues[parameterName];
		if (!string.IsNullOrEmpty(text))
		{
			return new Guid(text);
		}
		return Guid.Empty;
	}

	private void SelectParametersChangedEventHandler(object o, EventArgs e)
	{
		OnDataSourceViewChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		if (SelectParameters.Count > 0)
		{
			IDictionary values = SelectParameters.GetValues(Context, Owner);
			ParseParameters(values);
		}
		IEnumerable result = Select(arguments);
		if (CanRetrieveTotalRowCount && arguments.RetrieveTotalRowCount)
		{
			arguments.TotalRowCount = TotalRowCount;
		}
		return result;
	}

	protected abstract IEnumerable Select(DataSourceSelectArguments arguments);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void TrackViewState()
	{
		m_tracking = true;
		if (m_viewState != null)
		{
			((IStateManager)m_viewState).TrackViewState();
		}
		if (m_selectParameters != null)
		{
			((IStateManager)m_selectParameters).TrackViewState();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				((IStateManager)ViewState).LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				((IStateManager)SelectParameters).LoadViewState(array[1]);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public object SaveViewState()
	{
		object[] array = new object[2]
		{
			(m_viewState != null) ? ((IStateManager)m_viewState).SaveViewState() : null,
			(m_selectParameters != null) ? ((IStateManager)m_selectParameters).SaveViewState() : null
		};
		if (array[0] == null && array[1] == null)
		{
			return null;
		}
		return array;
	}
}
