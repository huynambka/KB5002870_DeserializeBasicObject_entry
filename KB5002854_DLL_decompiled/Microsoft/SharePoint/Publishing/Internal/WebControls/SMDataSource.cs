using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[ParseChildren(true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PersistChildren(false)]
public class SMDataSource : DataSourceControl
{
	public delegate void ViewRelatedContextEventHandler(object sender, SMContextEventArgs e);

	private const string DEFAULTVIEWNAME = "DefaultView";

	public const string ContainerView = "ContainerView";

	public const string ListItemView = "ListItemView";

	public const string ViewRelatedView = "ViewRelatedView";

	public const string PictureDetailView = "PictureDetailView";

	public const string PictureLibraryView = "PictureLibraryView";

	public const string UniqueColumnView = "UniqueColumnView";

	public const string QueryResultsView = "QueryResultsView";

	public const string ErrorInfoView = "ErrorInfoView";

	internal const string PageIndexParam = "pgidx";

	internal const string PageIndexPropertyName = "PageIndex";

	internal const string PageSizeParam = "pgsz";

	internal const string PageSizePropertyName = "PageIndex";

	internal const string SortFieldParam = "sort";

	internal const string SortFieldPropertyName = "SortExpression";

	internal const string SortDirectionParam = "dir";

	internal const string SortDirectionPropertyName = "SortDirection";

	private const string SmtPagingKey = "SmtPagingInfo";

	private const string SmtDSPageSizeKey = "SmtDataSourcePageSize";

	private SMDataSourceView associatedView;

	private ICollection viewNames;

	private DataSet dataSet;

	private int records;

	private ParameterCollection filterParameters;

	private ParameterCollection selectParameters;

	internal CultureInfo cultureToUse = Thread.CurrentThread.CurrentCulture;

	private string errorinfo;

	public static readonly object EventRelatedContext = new object();

	private string smtcontext;

	private string listviewname;

	private int thumbcols = 4;

	private int thumbrows = 2;

	private ParameterCollection backupFilterParameters = new ParameterCollection();

	private bool defaultShowHiddenLists;

	private bool defaultShowWebLists = true;

	private bool defaultShowWebFolders;

	private bool defaultShowListFolders = true;

	private bool isconfigured;

	private SMQueryParams queryParams;

	private bool overrideToErrorReporting;

	private string lroErrorContext;

	private string sortexp;

	private string sortdir;

	private int totalrows;

	private int maxrows;

	private int pageindex;

	private SmtColumnDefinitionCollection columnDefinitions;

	public string ErrorInfoMessage
	{
		get
		{
			return errorinfo;
		}
		set
		{
			errorinfo = value;
		}
	}

	public string SiteMgmtContext
	{
		get
		{
			return smtcontext;
		}
		set
		{
			smtcontext = value;
		}
	}

	public string ListViewName
	{
		get
		{
			return listviewname;
		}
		set
		{
			listviewname = value;
		}
	}

	public int ThumbnailColumns
	{
		get
		{
			return thumbcols;
		}
		set
		{
			thumbcols = value;
		}
	}

	public int ThumbnailRows
	{
		get
		{
			return thumbrows;
		}
		set
		{
			thumbrows = value;
		}
	}

	public ParameterCollection FilterParameters
	{
		get
		{
			if (filterParameters == null)
			{
				filterParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)filterParameters).TrackViewState();
				}
			}
			return filterParameters;
		}
	}

	public string FilterExpression
	{
		get
		{
			object obj = ViewState["FilterExpression"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			if (ViewState["FilterExpression"] as string != value)
			{
				ViewState["FilterExpression"] = value;
				RaiseDataSourceChangedEvent(EventArgs.Empty);
			}
		}
	}

	public bool ShowHiddenLists
	{
		get
		{
			return defaultShowHiddenLists;
		}
		set
		{
			defaultShowHiddenLists = Convert.ToBoolean(value);
		}
	}

	public bool ShowWebLists
	{
		get
		{
			return defaultShowWebLists;
		}
		set
		{
			defaultShowWebLists = Convert.ToBoolean(value);
		}
	}

	public bool ShowWebFolders
	{
		get
		{
			return defaultShowWebFolders;
		}
		set
		{
			defaultShowWebFolders = Convert.ToBoolean(value);
		}
	}

	public bool ShowListFolders
	{
		get
		{
			return defaultShowListFolders;
		}
		set
		{
			defaultShowListFolders = Convert.ToBoolean(value);
		}
	}

	internal bool CancelPaging
	{
		set
		{
			associatedView.CancelPaging = value;
		}
	}

	internal bool CancelSorting
	{
		set
		{
			associatedView.CancelSorting = value;
		}
	}

	internal bool IsConfigured
	{
		get
		{
			return isconfigured;
		}
		set
		{
			isconfigured = value;
		}
	}

	internal SMQueryParams QueryParams
	{
		get
		{
			return queryParams;
		}
		set
		{
			queryParams = value;
		}
	}

	internal bool OverrideAndShowErrorReport
	{
		get
		{
			return overrideToErrorReporting;
		}
		set
		{
			overrideToErrorReporting = value;
		}
	}

	internal string ErrorContext
	{
		get
		{
			if (OverrideAndShowErrorReport)
			{
				return lroErrorContext;
			}
			return string.Empty;
		}
		set
		{
			if (OverrideAndShowErrorReport)
			{
				lroErrorContext = value;
			}
			else
			{
				lroErrorContext = string.Empty;
			}
		}
	}

	public string SortExpression
	{
		get
		{
			return sortexp;
		}
		set
		{
			sortexp = value;
		}
	}

	public string SortDirection
	{
		get
		{
			return sortdir;
		}
		set
		{
			sortdir = value;
		}
	}

	[DefaultValue("")]
	public string ViewName
	{
		get
		{
			return getDataSourceView().ViewName;
		}
		set
		{
			createDataSourceView(value);
			getDataSourceView().ViewName = value;
		}
	}

	[DefaultValue(0)]
	public int TotalRowCount
	{
		get
		{
			return totalrows;
		}
		set
		{
			totalrows = value;
		}
	}

	[DefaultValue(0)]
	public int MaxRows
	{
		get
		{
			return maxrows;
		}
		set
		{
			maxrows = value;
		}
	}

	[DefaultValue(null)]
	public ParameterCollection SelectParameters
	{
		get
		{
			if (selectParameters == null)
			{
				selectParameters = new ParameterCollection();
				selectParameters.ParametersChanged += SelectParametersChangedEventHandler;
				((IStateManager)selectParameters).TrackViewState();
			}
			return selectParameters;
		}
	}

	[DefaultValue(0)]
	public int StartRowIndex
	{
		get
		{
			return Convert.ToInt32(ViewState["StartRowIndex"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["StartRowIndex"] = value;
		}
	}

	[DefaultValue(0)]
	internal int PageIndex
	{
		get
		{
			return pageindex;
		}
		set
		{
			pageindex = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}

	[DefaultValue(null)]
	internal ArrayList PagingInfoArray
	{
		get
		{
			if (ViewState["SmtPagingInfo"] == null)
			{
				ViewState["SmtPagingInfo"] = new ArrayList();
			}
			return ViewState["SmtPagingInfo"] as ArrayList;
		}
	}

	[DefaultValue(2)]
	public int PageSize
	{
		get
		{
			if (ViewState["SmtDataSourcePageSize"] == null)
			{
				return 2;
			}
			return Convert.ToInt32(ViewState["SmtDataSourcePageSize"], CultureInfo.CurrentCulture);
		}
		set
		{
			if (ViewState["SmtDataSourcePageSize"] != null)
			{
				int num = Convert.ToInt32(ViewState["SmtDataSourcePageSize"], CultureInfo.InvariantCulture);
				int num2 = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				if (num != num2 && PagingInfoArray != null)
				{
					PagingInfoArray.Clear();
					StartRowIndex = 0;
				}
			}
			ViewState["SmtDataSourcePageSize"] = value;
		}
	}

	public DataTable this[string siteMgmtContext] => dataSet.Tables[siteMgmtContext];

	internal SmtColumnDefinitionCollection ColumnDefinitions
	{
		get
		{
			return columnDefinitions;
		}
		set
		{
			columnDefinitions = value;
		}
	}

	public event ViewRelatedContextEventHandler NewRelatedContext
	{
		add
		{
			base.Events.AddHandler(EventRelatedContext, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRelatedContext, value);
		}
	}

	internal void BackupResetFilterParameters(string columnName)
	{
		Parameter parameter = null;
		foreach (Parameter filterParameter in FilterParameters)
		{
			backupFilterParameters.Add(filterParameter);
			if (filterParameter.Name.Equals(columnName))
			{
				parameter = filterParameter;
				break;
			}
		}
		if (parameter != null)
		{
			FilterParameters.Remove(parameter);
		}
	}

	internal void RestoreFilterParameters()
	{
		foreach (Parameter backupFilterParameter in backupFilterParameters)
		{
			if (!FilterParameters.Contains(backupFilterParameter))
			{
				FilterParameters.Add(backupFilterParameter);
			}
		}
		backupFilterParameters.Clear();
	}

	internal static Type MapSPFieldTypeToSystemType(SPFieldType fieldtype)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected I4, but got Unknown
		Type type = null;
		switch (fieldtype - 1)
		{
		case 3:
			return Type.GetType("System.String");
		case 8:
			return Type.GetType("System.Double");
		case 9:
			return Type.GetType("System.Decimal");
		case 0:
		case 4:
			return Type.GetType("System.Int32");
		case 7:
			return Type.GetType("System.Boolean");
		default:
			return Type.GetType("System.String");
		}
	}

	private void createDataSourceView(string viewName)
	{
		switch (viewName)
		{
		case "ListItemView":
			associatedView = new SMListItemDataSourceView(this, "DefaultView", Context);
			break;
		case "ContainerView":
			associatedView = new SMContainerDataSourceView(this, "DefaultView", Context);
			break;
		case "ViewRelatedView":
			associatedView = new SMViewRelatedDataSourceView(this, "DefaultView", Context);
			break;
		case "UniqueColumnView":
			associatedView = new SMUniqueColumnDataSourceView(this, "DefaultView", Context);
			break;
		case "PictureDetailView":
			associatedView = new SMListItemDataSourceView(this, "DefaultView", Context);
			break;
		case "PictureLibraryView":
			associatedView = new SMPictureLibraryDataSourceView(this, "DefaultView", Context);
			break;
		case "QueryResultsView":
			associatedView = new SMQueryResultsView(this, "DefaultView", Context);
			break;
		case "ErrorInfoView":
			associatedView = new SMErrorInfoDataSourceView(this, "DefaultView", Context);
			break;
		default:
			associatedView = new SMContainerDataSourceView(this, "DefaultView", Context);
			break;
		}
	}

	internal void UpdateSelectParams()
	{
		IOrderedDictionary values = SelectParameters.GetValues(Context, this);
		SiteMgmtContext = values["Context"] as string;
		PageSize = Convert.ToInt32(values["DataSourcePageSize"], cultureToUse);
		PageIndex = Convert.ToInt32(values["pgidx"], CultureInfo.InvariantCulture);
		ShowHiddenLists = Convert.ToBoolean(values["ShowHiddenLists"], CultureInfo.InvariantCulture);
		ShowWebFolders = Convert.ToBoolean(values["ShowWebFolders"], CultureInfo.InvariantCulture);
		ShowWebLists = Convert.ToBoolean(values["ShowListFolders"], CultureInfo.InvariantCulture);
		ShowListFolders = Convert.ToBoolean(values["ShowListFolders"], CultureInfo.InvariantCulture);
		associatedView.CancelPaging = Convert.ToBoolean(values["CancelPaging"], CultureInfo.InvariantCulture);
		associatedView.CancelSorting = Convert.ToBoolean(values["CancelSort"], CultureInfo.InvariantCulture);
		ListViewName = values["lvn"] as string;
		QueryParams = (SMQueryParams)values["SmtQueryParameters"];
		if (QueryParams != null)
		{
			QueryParams.SmtScopeObjectId = SiteMgmtContext;
		}
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return getDataSourceView().Select(arguments);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.LoadComplete += LoadCompleteEventHandler;
	}

	protected override DataSourceView GetView(string viewName)
	{
		return getDataSourceView();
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
		object[] array = (object[])savedState;
		if (savedState == null)
		{
			base.LoadViewState(null);
			return;
		}
		base.LoadViewState(array[0]);
		if (array[1] != null)
		{
			((IStateManager)getDataSourceView()).LoadViewState(array[1]);
		}
		if (array[2] != null)
		{
			((IStateManager)FilterParameters).LoadViewState(array[2]);
		}
		if (array[3] != null)
		{
			((IStateManager)SelectParameters).LoadViewState(array[3]);
		}
	}

	protected override void TrackViewState()
	{
		base.TrackViewState();
		if (associatedView != null)
		{
			((IStateManager)associatedView).TrackViewState();
		}
		if (FilterParameters != null)
		{
			((IStateManager)FilterParameters).TrackViewState();
		}
		if (SelectParameters != null)
		{
			((IStateManager)SelectParameters).TrackViewState();
		}
	}

	protected override object SaveViewState()
	{
		object[] array = new object[4]
		{
			base.SaveViewState(),
			null,
			null,
			null
		};
		if (associatedView != null)
		{
			array[1] = ((IStateManager)associatedView).SaveViewState();
		}
		if (FilterParameters != null)
		{
			array[2] = ((IStateManager)FilterParameters).SaveViewState();
		}
		if (SelectParameters != null)
		{
			array[3] = ((IStateManager)SelectParameters).SaveViewState();
		}
		if (array[0] == null && array[1] == null && array[2] == null && array[3] == null)
		{
			return null;
		}
		return array;
	}

	protected void SetNewRelatedContext()
	{
		DataTable dataTable = dataSet.Tables[SiteMgmtContext];
		SMContextEventArgs e = new SMContextEventArgs();
		int num = checked(PageSize * PageIndex);
		if (dataTable != null && dataTable.Columns.Contains("EncodedID") && dataTable.Rows.Count > num)
		{
			e.ViewRelatedContextId = dataTable.Rows[num]["EncodedID"] as string;
			((ViewRelatedContextEventHandler)base.Events[EventRelatedContext])?.Invoke(this, e);
		}
	}

	private SMDataSourceView getDataSourceView()
	{
		if (associatedView == null)
		{
			createDataSourceView("DefaultView");
		}
		return associatedView;
	}

	public string PopulateContainerDataSet()
	{
		//IL_0066: Expected O, but got Unknown
		DateTime now = DateTime.Now;
		UpdateSelectParams();
		try
		{
			if (dataSet == null)
			{
				PagingInfoArray.Clear();
				SMContainerData sMContainerData = new SMContainerData(this);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMContainerData.Fill(dataSet);
				if (records > 0)
				{
					SetNewRelatedContext();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(828995942u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulateContainerDataSet", now);
		}
		return SiteMgmtContext;
	}

	public string PopulateListItemDataSet()
	{
		//IL_005b: Expected O, but got Unknown
		DateTime now = DateTime.Now;
		UpdateSelectParams();
		try
		{
			if (dataSet == null)
			{
				SMListItemData sMListItemData = new SMListItemData(this);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMListItemData.Fill(dataSet);
				if (records > 0)
				{
					SetNewRelatedContext();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(828995944u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateListItemDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulateListItemDataSet", now);
		}
		return SiteMgmtContext;
	}

	public string PopulateViewRelatedDataSet(DataSourceSelectArguments arguments)
	{
		//IL_0075: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(arguments, "arguments");
		DateTime now = DateTime.Now;
		SelectParameters.UpdateValues(Context, this);
		UpdateSelectParams();
		sortexp = arguments.SortExpression;
		try
		{
			if (dataSet == null)
			{
				SMViewRelatedData sMViewRelatedData = new SMViewRelatedData(this);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMViewRelatedData.Fill(dataSet);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(828995946u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateViewRelatedDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulateViewRelatedDataSet", now);
		}
		return SiteMgmtContext;
	}

	public string PopulateQueryResultsDataSet()
	{
		//IL_006e: Expected O, but got Unknown
		UpdateSelectParams();
		DateTime now = DateTime.Now;
		try
		{
			if (dataSet == null)
			{
				PagingInfoArray.Clear();
				SMReportsData sMReportsData = new SMReportsData(this);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMReportsData.Fill(dataSet);
				if (records > 0 && !OverrideAndShowErrorReport)
				{
					SetNewRelatedContext();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(896429105u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulateQueryResultsDataSet", now);
		}
		return SiteMgmtContext;
	}

	public string PopulateUniqueColumnDataSet(DataSourceSelectArguments arguments)
	{
		//IL_009d: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(arguments, "arguments");
		DateTime now = DateTime.Now;
		UpdateSelectParams();
		sortexp = arguments.SortExpression;
		IOrderedDictionary values = SelectParameters.GetValues(Context, this);
		string columnName = (string)values["ColumnName"];
		string viewName = (string)values["ViewName"];
		try
		{
			if (dataSet == null)
			{
				SMColumnData sMColumnData = new SMColumnData(this, columnName, viewName);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMColumnData.Fill(dataSet);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(828995948u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateUniqueColumnDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulateUniqueColumnDataSet", now);
		}
		return SiteMgmtContext;
	}

	public string PopulatePictureLibraryDataSet(DataSourceSelectArguments arguments)
	{
		//IL_0072: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(arguments, "arguments");
		DateTime now = DateTime.Now;
		UpdateSelectParams();
		sortexp = arguments.SortExpression;
		try
		{
			if (dataSet == null)
			{
				SMPictureLibraryData sMPictureLibraryData = new SMPictureLibraryData(this);
				dataSet = new DataSet();
				dataSet.Locale = cultureToUse;
				records = sMPictureLibraryData.Fill(dataSet);
				if (records > 0)
				{
					SetNewRelatedContext();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(846674231u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMDataSource.PopulateViewRelatedDataSet - WSS Exception = '{0}'", ((Exception)(object)ex2).Message);
			throw;
		}
		finally
		{
			ObjectSerializer.LogElapsedTime("SMDataSource.PopulatePictureLibraryDataSet", now);
		}
		return SiteMgmtContext;
	}

	private void SelectParametersChangedEventHandler(object o, EventArgs e)
	{
		ULS.SendTraceTag(828995950u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMDataSource.SelectParametersChangedEventHandler - SelectParameters changed", null);
	}

	private void LoadCompleteEventHandler(object sender, EventArgs e)
	{
		SelectParameters.UpdateValues(HttpContext.Current, this);
	}
}
