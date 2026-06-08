using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class DeployPathJobDataSourceView : DataSourceView, IStateManager
{
	private DeployPathJobDataSource associatedDataSource;

	private HttpContext httpContext;

	private bool trackingViewState;

	private ParameterCollection selectParameters;

	private StateBag stateBag;

	private int numberOfTimesCalled;

	public ParameterCollection SelectParameters
	{
		get
		{
			if (selectParameters == null)
			{
				selectParameters = new ParameterCollection();
				selectParameters.ParametersChanged += SelectParametersChangedEventHandler;
				if (trackingViewState)
				{
					((IStateManager)selectParameters).TrackViewState();
				}
			}
			return selectParameters;
		}
	}

	public override bool CanDelete => false;

	public override bool CanInsert => false;

	public override bool CanUpdate => false;

	public override bool CanPage => false;

	public override bool CanSort => true;

	public override bool CanRetrieveTotalRowCount => false;

	protected StateBag ViewState
	{
		get
		{
			if (stateBag == null)
			{
				stateBag = new StateBag();
				if (trackingViewState)
				{
					((IStateManager)stateBag).TrackViewState();
				}
			}
			return stateBag;
		}
	}

	protected bool IsTrackingViewState => trackingViewState;

	bool IStateManager.IsTrackingViewState => IsTrackingViewState;

	internal DeployPathJobDataSourceView(DeployPathJobDataSource owner, string name, HttpContext context)
		: base(owner, name)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		associatedDataSource = owner;
		httpContext = context;
		ViewState["View"] = name;
	}

	protected virtual void TrackViewState()
	{
		trackingViewState = true;
		if (stateBag != null)
		{
			((IStateManager)stateBag).TrackViewState();
		}
		if (selectParameters != null)
		{
			((IStateManager)selectParameters).TrackViewState();
		}
	}

	protected virtual object SaveViewState()
	{
		object[] array = new object[2]
		{
			(stateBag != null) ? ((IStateManager)stateBag).SaveViewState() : null,
			(selectParameters != null) ? ((IStateManager)selectParameters).SaveViewState() : null
		};
		if (array[0] == null && array[1] == null)
		{
			return null;
		}
		return array;
	}

	protected virtual void LoadViewState(object savedState)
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

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		object[] data = new object[4]
		{
			checked(++numberOfTimesCalled),
			arguments.SortExpression,
			arguments.StartRowIndex,
			arguments.RetrieveTotalRowCount
		};
		ULS.SendTraceTag(828859763u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployDataSourceView.ExecuteSelect - called {0} times; args: SortExpression='{1}' StartRowIndex='{2}' RetrievTotalRowCount='{3}'", data);
		if (arguments.RetrieveTotalRowCount)
		{
			throw new InvalidDataException();
		}
		DataTable table = GetTable();
		return FilteredDataSetHelper.CreateFilteredDataView(table, arguments.SortExpression, associatedDataSource.FilterExpression, associatedDataSource.FilterParameters.GetValues(httpContext, associatedDataSource));
	}

	private DataTable GetTable()
	{
		string text = associatedDataSource.PopulateDataSet();
		if (text == null)
		{
			ULS.SendTraceTag(828859764u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "DeployDataSourceVew.GetTable: dataindex is null", null);
			throw new InvalidDataException(Resources.GetString("CDManageUIDataTableIsNull"));
		}
		DataTable dataTable = null;
		dataTable = associatedDataSource[text];
		if (dataTable == null)
		{
			ULS.SendTraceTag(828859765u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "DeployDataSourceView.GetTable: DataTable with name {0} is null", base.Name);
			throw new InvalidDataException(Resources.GetString("CDManageUIDataTableIsNull"));
		}
		return dataTable;
	}

	private void SelectParametersChangedEventHandler(object o, EventArgs e)
	{
		ULS.SendTraceTag(828859766u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployDataSourceView.SelectParametersChangedEventHandler - SelectParameters changed", null);
		OnDataSourceViewChanged(EventArgs.Empty);
	}

	void IStateManager.LoadViewState(object savedState)
	{
		LoadViewState(savedState);
	}

	object IStateManager.SaveViewState()
	{
		return SaveViewState();
	}

	void IStateManager.TrackViewState()
	{
		TrackViewState();
	}
}
