using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuerySetManagement : Page, IPostBackEventHandler
{
	protected const string _queryPickingHiddenFieldId = "QueryPickingOptions";

	protected const string _queriesInSetViewStateId = "QueriesInSet";

	protected const string _modelMetricsViewStateId = "ModelMetrics";

	protected const string _baselineMetricsViewStateId = "BaselineMetrics";

	protected const string _draftMetricsViewStateId = "DraftMetrics";

	protected const string _judgementCoverageViewStateId = "JudgementCoverage";

	protected const string _queriesDbStatusViewStateId = "QueryDBStatus";

	protected const string _tuningSessionIdViewStateId = "TuningSessionId";

	protected const string modelIDParameter = "modelID";

	protected const string draftModelIDParameter = "draftModelId";

	protected const string modelNameParameter = "modelName";

	protected const string seedModelNameParameter = "seedModelName";

	protected const string querySetIDParameter = "querySetId";

	protected const string insufficientQueriesParameter = "inSuffQ";

	protected const int _backendOperationMaxRetries = 3;

	protected const string pageTitle = "Edit judgment set";

	protected const string querySetNameMsg = "Judgment set name*:";

	protected const string sampleQueriesMsg = "Add sampled queries";

	protected const string manualAddQueriesMsg = "Add queries manually";

	protected const string importQueriesMsg = "Import judged queries";

	protected const string exportQueriesMsg = "Export judgment set";

	protected const string doneMsg = "Done";

	protected const string discardChangesConfirmMsg = "Confirm discarding any changes you made to the judgment set?";

	protected const string baselineUnavailableMsg = "Baseline unavalable";

	protected const string savedUnavailableMsg = "Saved unavailable";

	protected const string needsJudgementsMsg = "Needs judgments";

	protected const string runEvaluationMsg = "N/A: Run evaluation";

	protected const string addingQueriesMsg = "Adding queries to set";

	protected const string invalidNumQueriesStringMsg = "Enter a positive number of queries to be sampled";

	protected const string invalidQuerySetConstructionMethodMsg = "Unknown judgment set construction method";

	protected const string unexpectedErrorMsg = "Unexpected error";

	protected const string accessViolationMsg = "Concurrency violation - an attempt was made to modify the same ranking model in another session";

	protected const string savingQuerySetMsg = "Saving judgment set";

	protected const string insufficientQueriesMsg = "The query log doesn’t contain enough queries to sample the number specified";

	protected Label labelQuerySetName;

	protected TextBox txtboxQuerySetName;

	protected HyperLink hyperlinkAddSampledQueries;

	protected HyperLink hyperlinkAddQueriesManually;

	protected HyperLink hyperlinkImportQueriesFromFile;

	protected HyperLink hyperlinkExportQueriesToFile;

	protected SPGridView gridQueriesInSet;

	protected Button buttonCallBack;

	protected InputFormButtonAtBottom buttonSaveQuerySet;

	protected InputFormConfirmButtonAtBottom buttonCancelQuerySet;

	protected PageLevelError pageLevelError;

	protected Guid _rankingModelId;

	protected Guid _draftModelId;

	protected string _rankingModelName;

	protected string _seedModelName;

	protected string _querySetName;

	protected int _querySetId;

	protected Dictionary<string, int> _tuningQueriesInThisSet;

	protected Dictionary<int, double> _modelMetrics;

	protected Dictionary<int, double> _baselineMetrics;

	protected Dictionary<int, double> _draftMetrics;

	protected Dictionary<int, double> _judgementCoverage;

	protected HashSet<int> _queriesOnFreshLoad;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	private TunableRankingModel _modelDetails;

	public QuerySetManagement()
	{
		_tuningQueriesInThisSet = new Dictionary<string, int>();
		_modelMetrics = new Dictionary<int, double>();
		_draftMetrics = new Dictionary<int, double>();
		_baselineMetrics = new Dictionary<int, double>();
		_judgementCoverage = new Dictionary<int, double>();
		_queriesOnFreshLoad = new HashSet<int>();
	}

	private void DisplayError(string message)
	{
		pageLevelError.ErrorText = message;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		base.OnInit(e);
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		EnableViewState = true;
		Page.Header.Title = "Edit judgment set";
		if (base.Request.QueryString["querySetId"] != null)
		{
			_querySetId = int.Parse(base.Request.QueryString["querySetId"]);
		}
		else
		{
			_querySetId = -1;
		}
		labelQuerySetName.Text = "Judgment set name*:";
		_rankingModelId = Guid.Parse(base.Request.QueryString["modelID"]);
		_draftModelId = Guid.Parse(base.Request.QueryString["draftModelId"]);
		_rankingModelName = base.Request.QueryString["modelName"];
		_seedModelName = base.Request.QueryString["seedModelName"];
		hyperlinkAddSampledQueries.Text = "Add sampled queries";
		hyperlinkAddSampledQueries.NavigateUrl = "#";
		hyperlinkAddQueriesManually.Text = "Add queries manually";
		hyperlinkAddQueriesManually.NavigateUrl = "#";
		hyperlinkImportQueriesFromFile.Text = "Import judged queries";
		hyperlinkImportQueriesFromFile.NavigateUrl = "#";
		hyperlinkExportQueriesToFile.Text = "Export judgment set";
		hyperlinkExportQueriesToFile.NavigateUrl = $"ExportQueries.aspx?modelID={_rankingModelId}&querySetID={_querySetId}";
		((Button)(object)buttonSaveQuerySet).Text = "Done";
		((WebControl)(object)buttonCancelQuerySet).Attributes.Add("style", "display:none");
		buttonCallBack.Attributes.Add("style", "display:none");
		((GridView)(object)gridQueriesInSet).AutoGenerateColumns = false;
		((GridView)(object)gridQueriesInSet).AllowSorting = false;
		gridQueriesInSet.AllowGrouping = false;
		((Control)(object)gridQueriesInSet).EnableViewState = true;
		((Control)(object)gridQueriesInSet).ViewStateMode = ViewStateMode.Enabled;
		SPMenuField val = (SPMenuField)((GridView)(object)gridQueriesInSet).Columns[0];
		val.TokenNameAndValueFields = "QUERY=QueryId";
		hyperlinkAddSampledQueries.Attributes.Add("onclick", "javascript:SampleQueries();return false;");
		hyperlinkAddQueriesManually.Attributes.Add("onclick", "javascript:ManualAddQueries();return false;");
		hyperlinkImportQueriesFromFile.Attributes.Add("onclick", "javascript:ImportQueries();return false;");
		hyperlinkExportQueriesToFile.NavigateUrl = $"ExportQueries.aspx?modelID={_rankingModelId}&querySetID={_querySetId}";
		buttonCallBack.Click += buttonCallBack_Click;
		((Button)(object)buttonSaveQuerySet).Click += buttonSave_Click;
		((Button)(object)buttonCancelQuerySet).Click += buttonCancel_Click;
		txtboxQuerySetName.Width = Unit.Point(300);
		_querySetName = string.Empty;
		List<QuerySet> list = null;
		try
		{
			list = _remoteRankingTuner.GetAllQuerySets(_rankingModelId);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		if (_querySetId == -1)
		{
			return;
		}
		foreach (QuerySet item in list)
		{
			if (item.QuerySetId != _querySetId)
			{
				continue;
			}
			_querySetName = item.Name;
			txtboxQuerySetName.Text = _querySetName;
			List<TuningQuery> queriesInQuerySet = _remoteRankingTuner.GetQueriesInQuerySet(_querySetId);
			{
				foreach (TuningQuery item2 in queriesInQuerySet)
				{
					_queriesOnFreshLoad.Add(item2.QueryId);
				}
				break;
			}
		}
	}

	private void ReadMetricInfoFromDB()
	{
		try
		{
			_modelMetrics = _remoteRankingTuner.GetQueryLevelMetricsForModel(_rankingModelId, _querySetId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		try
		{
			_baselineMetrics = _remoteRankingTuner.GetQueryLevelMetricsForModel(_modelDetails.BaseModelId, _querySetId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex2)
		{
			DisplayError(ex2.Message);
		}
		try
		{
			_draftMetrics = _remoteRankingTuner.GetQueryLevelMetricsForModel(_draftModelId, _querySetId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex3)
		{
			DisplayError(ex3.Message);
		}
		try
		{
			_judgementCoverage = _remoteRankingTuner.GetQueryLevelMetricsForModel(_draftModelId, _querySetId, DisplayMetrics.JudgementCoverage);
		}
		catch (FaultException<ExceptionDetail> ex4)
		{
			DisplayError(ex4.Message);
		}
		try
		{
			int count = _draftMetrics.Count;
			int count2 = _modelMetrics.Count;
			if (_modelDetails.LastSavedModelId == _rankingModelId && count != count2)
			{
				Dictionary<int, double> queryLevelMetricsForModel = _remoteRankingTuner.GetQueryLevelMetricsForModel(_rankingModelId, _querySetId, DisplayMetrics.JudgementCoverage);
				foreach (KeyValuePair<int, double> item in queryLevelMetricsForModel)
				{
					if (!_judgementCoverage.ContainsKey(item.Key))
					{
						_judgementCoverage.Add(item.Key, item.Value);
					}
				}
				foreach (KeyValuePair<int, double> modelMetric in _modelMetrics)
				{
					if (!_draftMetrics.ContainsKey(modelMetric.Key))
					{
						_draftMetrics.Add(modelMetric.Key, modelMetric.Value);
					}
				}
			}
		}
		catch (FaultException<ExceptionDetail> ex5)
		{
			DisplayError(ex5.Message);
		}
		if (_modelMetrics == null)
		{
			_modelMetrics = new Dictionary<int, double>();
		}
		if (_draftMetrics == null)
		{
			_draftMetrics = new Dictionary<int, double>();
		}
		if (_baselineMetrics == null)
		{
			_baselineMetrics = new Dictionary<int, double>();
		}
		if (_judgementCoverage == null)
		{
			_judgementCoverage = new Dictionary<int, double>();
		}
	}

	private void GetUpToDateQueryLevelInfo(bool reRunEvalIfNeeded)
	{
		ReadMetricInfoFromDB();
		bool flag = false;
		List<TuningQuery> list = null;
		try
		{
			list = _remoteRankingTuner.GetQueriesInQuerySet(_querySetId);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		_tuningQueriesInThisSet = new Dictionary<string, int>();
		for (int i = 0; i < list.Count; i++)
		{
			int queryId = list[i].QueryId;
			if (reRunEvalIfNeeded)
			{
				try
				{
					list[i].ContextValues = _remoteRankingTuner.GetContextValuesForTuningQuery(queryId);
					list[i].Documents = _remoteRankingTuner.GetJudgementsForQuery(list[i].UserQuery);
				}
				catch (Exception ex2)
				{
					DisplayError(ex2.Message);
				}
				int j;
				for (j = 0; j < list[i].Documents.Count && !list[i].Documents[j].IsJudged; j++)
				{
				}
				if (list[i].Documents.Count > 0 && j < list[i].Documents.Count)
				{
					if (!_modelMetrics.ContainsKey(queryId) || !_baselineMetrics.ContainsKey(queryId) || !_draftMetrics.ContainsKey(queryId) || !_judgementCoverage.ContainsKey(queryId) || (_judgementCoverage.ContainsKey(queryId) && _judgementCoverage[queryId] == 0.0))
					{
						UpdateQueryMeasures(list[i]);
						flag = true;
					}
				}
				else
				{
					try
					{
						_remoteRankingTuner.LogEvaluation(_draftModelId, queryId, DisplayMetrics.JudgementCoverage, 0.0);
					}
					catch (Exception ex3)
					{
						DisplayError(ex3.Message);
					}
					flag = true;
				}
			}
			_tuningQueriesInThisSet.Add(list[i].UserQuery, list[i].QueryId);
		}
		ViewState["QueriesInSet"] = _tuningQueriesInThisSet;
		if (flag)
		{
			ReadMetricInfoFromDB();
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction SampleQueries()\r\n{\r\n    var varParams = new Object();\r\n    var url = 'SampleQueries.aspx'\r\n    var _width='500';\r\n    var _height='250';\r\n    var _scrollbars='yes';\r\n    var dialogOptions = {width:_width, height:_height, scrollbars:_scrollbars};\r\n    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(url, dialogOptions, SampleQueriesCallback, null); });\r\n}\r\nfunction SampleQueriesCallback(dialogResult, returnValue)\r\n{               \r\n    if (dialogResult == 1) // Otherwise Cancel was clicked in the dialog\r\n    {\r\n        var hiddenFormField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("QueryPickingOptions") + "');\r\n        hiddenFormField.value = '0\\n'+returnValue[0]+'\\n'+returnValue[1]+'\\n';      \r\n        var button = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(buttonCallBack.ClientID) + "');\r\n        button.click();\r\n    }\r\n}\r\nfunction ManualAddQueries()\r\n{\r\n    var varParams = new Object();\r\n    var url = 'ManualAddQueries.aspx'\r\n    var _width='500';\r\n    var _height='500';\r\n    var _scrollbars='yes';\r\n    var dialogOptions = {width:_width, height:_height, scrollbars:_scrollbars};\r\n    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(url, dialogOptions, ManualAddQueriesCallback, null); });\r\n}\r\nfunction ManualAddQueriesCallback(dialogResult, returnValue)\r\n{               \r\n    if (dialogResult == 1) // Otherwise Cancel was clicked in the dialog\r\n    {\r\n        var hiddenFormField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("QueryPickingOptions") + "');\r\n        hiddenFormField.value = '1\\n'+returnValue+'\\n';      \r\n        var button = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(buttonCallBack.ClientID) + "');\r\n        button.click();\r\n    }\r\n}\r\nfunction ImportQueries()\r\n{\r\n    var varParams = new Object();\r\n    var url = 'ImportQueries.aspx'\r\n    var _width='500';\r\n    var _height='250';\r\n    var _scrollbars='yes';\r\n    var dialogOptions = {width:_width, height:_height, scrollbars:_scrollbars};\r\n    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(url, dialogOptions, ImportQueriesCallback, null); });\r\n}\r\nfunction ImportQueriesCallback(dialogResult, returnValue)\r\n{               \r\n    if (dialogResult == 1) // Otherwise Cancel was clicked in the dialog\r\n    {\r\n        var hiddenFormField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("QueryPickingOptions") + "');\r\n        hiddenFormField.value = '2\\n'+returnValue+'\\n';      \r\n        var button = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(buttonCallBack.ClientID) + "');\r\n        button.click();\r\n    }\r\n}\r\n            </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__QueryPicking__", stringBuilder.ToString());
	}

	private void UpdateQueryMeasures(TuningQuery tuningQuery)
	{
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		int queryId = tuningQuery.QueryId;
		List<Guid> list = new List<Guid>();
		list.Add(_draftModelId);
		list.Add(_rankingModelId);
		list.Add(_modelDetails.BaseModelId);
		List<Guid> modelsOfInterest = list;
		TuningEvaluationHelper tuningEvaluationHelper = new TuningEvaluationHelper(_searchAppProxy, _searchObjectOwner, _modelDetails.SourceId, modelsOfInterest);
		double judgementCoverage = 0.0;
		try
		{
			tuningEvaluationHelper.ConductEvaluation(queryId, DisplayMetrics.DCGAt5, 10, out judgementCoverage);
		}
		catch (Exception ex2)
		{
			DisplayError(ex2.Message);
		}
	}

	private void UpdateViewStateFromMemory()
	{
		ViewState["ModelMetrics"] = _modelMetrics;
		ViewState["BaselineMetrics"] = _baselineMetrics;
		ViewState["DraftMetrics"] = _draftMetrics;
		ViewState["JudgementCoverage"] = _judgementCoverage;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		try
		{
			_modelDetails = _remoteRankingTuner.GetTunableModelDetails(_draftModelId);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		if (_modelDetails == null)
		{
			DisplayError("Unexpected error");
			return;
		}
		if (!_modelDetails.IsInitialised)
		{
			DisplayError("Unexpected error");
			return;
		}
		if (!base.IsPostBack)
		{
			ViewState["TuningSessionId"] = _modelDetails.SessionId;
		}
		GetUpToDateQueryLevelInfo(reRunEvalIfNeeded: false);
		RegisterScripts();
		Page.ClientScript.RegisterHiddenField("QueryPickingOptions", Page.Request.Form["QueryPickingOptions"]);
		UpdateViewStateFromMemory();
		BindQueriesToGridView();
		int result = 0;
		if (!base.IsPostBack && base.Request.QueryString["inSuffQ"] != null && int.TryParse(base.Request.QueryString["inSuffQ"], out result) && result == 1)
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "__InsufficientSampledQueries__", "alert('The query log doesn’t contain enough queries to sample the number specified');");
		}
	}

	private void UpdateMemoryFromViewState()
	{
		_modelMetrics = (Dictionary<int, double>)ViewState["ModelMetrics"];
		_baselineMetrics = (Dictionary<int, double>)ViewState["BaselineMetrics"];
		_draftMetrics = (Dictionary<int, double>)ViewState["DraftMetrics"];
		_judgementCoverage = (Dictionary<int, double>)ViewState["JudgementCoverage"];
	}

	private void BindQueriesToGridView()
	{
		UpdateMemoryFromViewState();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Query"));
		dataTable.Columns.Add(new DataColumn("QueryId"));
		dataTable.Columns.Add(new DataColumn("QueryText"));
		dataTable.Columns.Add(new DataColumn("JudgementCoverage"));
		dataTable.Columns.Add(new DataColumn("VsDefault"));
		dataTable.Columns.Add(new DataColumn("VsSaved"));
		dataTable.Columns.Add("HiddenMenuItems", typeof(string));
		_tuningQueriesInThisSet = (Dictionary<string, int>)ViewState["QueriesInSet"];
		bool flag = false;
		foreach (KeyValuePair<string, int> item in _tuningQueriesInThisSet)
		{
			DataRow dataRow = dataTable.NewRow();
			string key = item.Key;
			int value = item.Value;
			flag = true;
			dataRow["QueryText"] = key;
			dataRow["QueryId"] = value;
			dataRow["Query"] = $"SideBySide.aspx?modelID={_rankingModelId}&draftModelId={_draftModelId}&modelName={_rankingModelName}&seedModel={_seedModelName}&querySetID={_querySetId}&queryId={value}&k={key}";
			if (!_judgementCoverage.ContainsKey(value) || _judgementCoverage[value] == -1.0)
			{
				dataRow["JudgementCoverage"] = "N/A: Run evaluation";
				dataRow["VsDefault"] = "N/A: Run evaluation";
				dataRow["VsSaved"] = "N/A: Run evaluation";
			}
			else if (_judgementCoverage[value] == 0.0)
			{
				dataRow["JudgementCoverage"] = "Needs judgments";
				dataRow["VsDefault"] = "Needs judgments";
				dataRow["VsSaved"] = "Needs judgments";
			}
			else if (!_modelMetrics.ContainsKey(value) || !_baselineMetrics.ContainsKey(value) || !_draftMetrics.ContainsKey(value))
			{
				dataRow["JudgementCoverage"] = "N/A: Run evaluation";
				dataRow["VsDefault"] = "N/A: Run evaluation";
				dataRow["VsSaved"] = "N/A: Run evaluation";
			}
			else
			{
				dataRow["JudgementCoverage"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}%", new object[1] { _judgementCoverage[value] * 100.0 });
				if (_baselineMetrics[value] != 0.0)
				{
					double num = (_draftMetrics[value] - _baselineMetrics[value]) * 100.0 / _baselineMetrics[value];
					dataRow["VsDefault"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}%", new object[1] { num });
				}
				else
				{
					dataRow["VsDefault"] = "-";
				}
				if (_modelMetrics[value] != 0.0)
				{
					double num2 = (_draftMetrics[value] - _modelMetrics[value]) * 100.0 / _modelMetrics[value];
					dataRow["VsSaved"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}%", new object[1] { num2 });
				}
				else
				{
					dataRow["VsSaved"] = "-";
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		if (flag)
		{
			((BaseDataBoundControl)(object)gridQueriesInSet).DataSource = dataTable;
			((Control)(object)gridQueriesInSet).DataBind();
			gridQueriesInSet.DataBoundHasBeenRaised = true;
			return;
		}
		DataRow row = dataTable.NewRow();
		dataTable.Rows.Add(row);
		((BaseDataBoundControl)(object)gridQueriesInSet).DataSource = dataTable;
		((Control)(object)gridQueriesInSet).DataBind();
		gridQueriesInSet.DataBoundHasBeenRaised = true;
		int count = ((GridView)(object)gridQueriesInSet).Columns.Count;
		((GridView)(object)gridQueriesInSet).Rows[0].Cells.Clear();
		((GridView)(object)gridQueriesInSet).Rows[0].Cells.Add(new TableCell());
		((GridView)(object)gridQueriesInSet).Rows[0].Cells[0].ColumnSpan = count;
		((GridView)(object)gridQueriesInSet).Rows[0].Cells[0].Text = "";
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		string[] array = eventArgument.Split(',');
		if (array.Length != 2)
		{
			return;
		}
		string text = array[0];
		if (!int.TryParse(array[1], out var result))
		{
			SPUtility.TransferToErrorPage("Unexpected error");
		}
		string text2 = string.Empty;
		foreach (KeyValuePair<string, int> item in _tuningQueriesInThisSet)
		{
			if (item.Value == result)
			{
				text2 = item.Key;
				break;
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			SPUtility.TransferToErrorPage("Unexpected error");
		}
		switch (text)
		{
		case "judge":
		{
			string text3 = $"SideBySide.aspx?modelID={_rankingModelId}&draftModelId={_draftModelId}&modelName={_rankingModelName}&seedModel={_seedModelName}&querySetID={_querySetId}&queryId={result}&k={HttpUtility.UrlEncode(text2)}";
			SPUtility.Redirect(text3, (SPRedirectFlags)1, HttpContext.Current);
			break;
		}
		case "delete":
			_tuningQueriesInThisSet = (Dictionary<string, int>)ViewState["QueriesInSet"];
			_tuningQueriesInThisSet.Remove(text2);
			ViewState["QueriesInSet"] = _tuningQueriesInThisSet;
			if (_querySetId != -1)
			{
				try
				{
					_remoteRankingTuner.DeleteQueryFromSet(_querySetId, text2);
				}
				catch (Exception ex)
				{
					DisplayError(ex.Message);
				}
			}
			GetUpToDateQueryLevelInfo(reRunEvalIfNeeded: false);
			ReadMetricInfoFromDB();
			UpdateViewStateFromMemory();
			BindQueriesToGridView();
			break;
		}
	}

	private void buttonSave_Click(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0036: Expected O, but got Unknown
		if (!Page.IsValid || _querySetId == -2601 || _querySetId == -1)
		{
			return;
		}
		SPLongOperation val = null;
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			val = val2;
			SPLongOperation val3 = val2;
			try
			{
				val.LeadingHTML = "Saving judgment set";
				val.Begin();
				CreateOrUpdateQuerySet();
				foreach (TuningQuery item in _remoteRankingTuner.GetQueriesInQuerySet(_querySetId))
				{
					string userQuery = item.UserQuery;
					if (!_tuningQueriesInThisSet.ContainsKey(userQuery))
					{
						_remoteRankingTuner.DeleteQueryFromSet(_querySetId, userQuery);
					}
				}
				if (UpdateQuerySetMeasures())
				{
					string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={_draftModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}";
					val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
				}
				else
				{
					val.Dispose();
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (FaultException<ExceptionDetail> ex2)
		{
			DisplayError(ex2.Message);
		}
		catch (Exception ex3)
		{
			val.Dispose();
			SPUtility.TransferToErrorPage(ex3.Message);
		}
	}

	private bool KnownUserId(Guid userId)
	{
		UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.GetContext(Context));
		try
		{
			userProfileManager.GetUserProfile(userId);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool UpdateQuerySetMeasures()
	{
		bool result = true;
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
			result = false;
		}
		double judgementCoverage = 0.0;
		try
		{
			_tuningQueriesInThisSet = (Dictionary<string, int>)ViewState["QueriesInSet"];
			foreach (int value2 in _tuningQueriesInThisSet.Values)
			{
				List<Guid> list = new List<Guid>();
				if (!_judgementCoverage.ContainsKey(value2))
				{
					list.Add(_draftModelId);
				}
				if (!_draftMetrics.ContainsKey(value2) && !list.Contains(_draftModelId))
				{
					list.Add(_draftModelId);
				}
				if (!_modelMetrics.ContainsKey(value2))
				{
					if (!list.Contains(_draftModelId))
					{
						list.Add(_draftModelId);
					}
					list.Add(_rankingModelId);
				}
				if (!_baselineMetrics.ContainsKey(value2))
				{
					if (!list.Contains(_draftModelId))
					{
						list.Add(_draftModelId);
					}
					list.Add(_modelDetails.BaseModelId);
				}
				if (list.Count <= 0)
				{
					continue;
				}
				TuningEvaluationHelper tuningEvaluationHelper = new TuningEvaluationHelper(_searchAppProxy, _searchObjectOwner, _modelDetails.SourceId, list);
				Dictionary<Guid, double> dictionary = tuningEvaluationHelper.ConductEvaluation(value2, DisplayMetrics.DCGAt5, 10, out judgementCoverage);
				if (_judgementCoverage.ContainsKey(value2))
				{
					_judgementCoverage[value2] = judgementCoverage;
				}
				else
				{
					_judgementCoverage.Add(value2, judgementCoverage);
				}
				foreach (KeyValuePair<Guid, double> item in dictionary)
				{
					Guid key = item.Key;
					double value = item.Value;
					if (key == _draftModelId)
					{
						if (_draftMetrics.ContainsKey(value2))
						{
							_draftMetrics[value2] = value;
						}
						else
						{
							_draftMetrics.Add(value2, value);
						}
					}
					else if (key == _rankingModelId)
					{
						if (_modelMetrics.ContainsKey(value2))
						{
							_modelMetrics[value2] = value;
						}
						else
						{
							_modelMetrics.Add(value2, value);
						}
					}
					else if (key == _modelDetails.BaseModelId)
					{
						if (_baselineMetrics.ContainsKey(value2))
						{
							_baselineMetrics[value2] = value;
						}
						else
						{
							_baselineMetrics.Add(value2, value);
						}
					}
				}
			}
			double num = 0.0;
			if (_draftMetrics.Count > 0)
			{
				foreach (KeyValuePair<int, double> draftMetric in _draftMetrics)
				{
					num += draftMetric.Value;
				}
				num /= (double)_draftMetrics.Count;
			}
			_remoteRankingTuner.LogEvaluationRun(_draftModelId, _querySetId, DisplayMetrics.DCGAt5, num);
			num = 0.0;
			if (_modelMetrics.Count > 0)
			{
				foreach (KeyValuePair<int, double> modelMetric in _modelMetrics)
				{
					num += modelMetric.Value;
				}
				num /= (double)_modelMetrics.Count;
			}
			_remoteRankingTuner.LogEvaluationRun(_rankingModelId, _querySetId, DisplayMetrics.DCGAt5, num);
			num = 0.0;
			if (_baselineMetrics.Count > 0)
			{
				foreach (KeyValuePair<int, double> baselineMetric in _baselineMetrics)
				{
					num += baselineMetric.Value;
				}
				num /= (double)_baselineMetrics.Count;
			}
			_remoteRankingTuner.LogEvaluationRun(_modelDetails.BaseModelId, _querySetId, DisplayMetrics.DCGAt5, num);
			num = 0.0;
			if (_judgementCoverage.Count > 0)
			{
				foreach (KeyValuePair<int, double> item2 in _judgementCoverage)
				{
					num += item2.Value;
				}
				num /= (double)_judgementCoverage.Count;
			}
			_remoteRankingTuner.LogEvaluationRun(_draftModelId, _querySetId, DisplayMetrics.JudgementCoverage, num);
			return result;
		}
		catch
		{
			result = false;
			throw;
		}
	}

	private void buttonCancel_Click(object sender, EventArgs e)
	{
		bool flag = true;
		if (_querySetId != -1)
		{
			bool flag2 = false;
			try
			{
				Dictionary<int, double> aggregateMetricsForModel = _remoteRankingTuner.GetAggregateMetricsForModel(_rankingModelId, DisplayMetrics.DCGAt5);
				if (aggregateMetricsForModel.ContainsKey(_querySetId))
				{
					flag = false;
					flag2 = true;
				}
			}
			catch (Exception ex)
			{
				DisplayError(ex.Message);
			}
			if (!flag2)
			{
				foreach (KeyValuePair<string, int> item in _tuningQueriesInThisSet)
				{
					if (item.Value == -1)
					{
						continue;
					}
					if (!_queriesOnFreshLoad.Contains(item.Value))
					{
						try
						{
							_remoteRankingTuner.DeleteQueryFromSet(_querySetId, item.Key);
						}
						catch (Exception ex2)
						{
							DisplayError(ex2.Message);
						}
					}
					else
					{
						flag2 = true;
					}
				}
				bool flag3 = true;
				if (!flag2)
				{
					try
					{
						Dictionary<int, double> aggregateMetricsForModel2 = _remoteRankingTuner.GetAggregateMetricsForModel(_draftModelId, DisplayMetrics.DCGAt5);
						if (aggregateMetricsForModel2.ContainsKey(_querySetId))
						{
							flag3 = false;
						}
					}
					catch (Exception ex3)
					{
						DisplayError(ex3.Message);
					}
				}
				flag = flag3;
			}
		}
		if (flag)
		{
			try
			{
				_remoteRankingTuner.DeleteQuerySet(_querySetId);
			}
			catch (Exception ex4)
			{
				DisplayError(ex4.Message);
			}
		}
		string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={_draftModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}";
		SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
	}

	private void buttonCallBack_Click(object sender, EventArgs e)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_008a: Expected O, but got Unknown
		string[] array = Page.Request.Form["QueryPickingOptions"].Split('\n');
		int num = int.Parse(array[0]);
		int result = -1;
		int result2 = -1;
		if (num == 0)
		{
			if (!int.TryParse(array[1], out result) || result <= 0)
			{
				DisplayError("Enter a positive number of queries to be sampled");
				return;
			}
			if (!int.TryParse(array[2], out result2) || !QuerySet.IsValidQuerySetConstructionMethod((QuerySetConstructionMethods)result2))
			{
				DisplayError("Unknown judgment set construction method");
				return;
			}
		}
		SPLongOperation val = null;
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			val = val2;
			SPLongOperation val3 = val2;
			try
			{
				val.LeadingHTML = "Adding queries to set";
				val.Begin();
				int num2 = 0;
				int numCompleted = 0;
				List<TuningQuery> list = new List<TuningQuery>();
				switch (num)
				{
				case 0:
					list = AddSampledQueriesToSet(result2, result);
					break;
				case 1:
					list = AddGivenQueriesToSet(array);
					break;
				case 2:
					list = AddImportedQueriesToSet(array);
					break;
				}
				num2 = list.Count;
				do
				{
					try
					{
						AddNewQueryDataToBackendAndUpdateDisplay(list, out numCompleted);
					}
					catch (ThreadAbortException)
					{
						Thread.ResetAbort();
					}
				}
				while (numCompleted < num2);
				string text = ((num == 0 && num2 < result) ? "&inSuffQ=1" : string.Empty);
				string text2 = $"QuerySetManagement.aspx?modelId={_rankingModelId}&draftModelId={_draftModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}&querySetId={_querySetId}{text}";
				val.End(text2, (SPRedirectFlags)1, HttpContext.Current, (string)null);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex3)
		{
			val.Dispose();
			SPUtility.TransferToErrorPage(string.Concat(ex3.Message, "\n\n", ex3.InnerException, "\n\n", ex3.Source, "\n\n", ex3.StackTrace));
		}
	}

	private void AddNewQueryDataToBackendAndUpdateDisplay(List<TuningQuery> newQueries, out int numCompleted)
	{
		numCompleted = 0;
		_tuningQueriesInThisSet = (Dictionary<string, int>)ViewState["QueriesInSet"];
		for (int i = 0; i < newQueries.Count; i++)
		{
			string text = newQueries[i].UserQuery.Trim().ToLower();
			if (!_tuningQueriesInThisSet.ContainsKey(text))
			{
				if (_querySetId != -1)
				{
					int num = -1;
					int num2 = 0;
					while (true)
					{
						try
						{
							num = _remoteRankingTuner.AddQueryToQuerySet(_querySetId, text);
						}
						catch (Exception ex)
						{
							num2++;
							if (num2 == 3)
							{
								DisplayError(ex.Message);
							}
							continue;
						}
						break;
					}
					if (num == -1)
					{
						break;
					}
					newQueries[i].QueryId = num;
					newQueries[i].QuerySetId = _querySetId;
					foreach (TuningQueryContext contextValue in newQueries[i].ContextValues)
					{
						num2 = 0;
						while (true)
						{
							try
							{
								_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(newQueries[i].QueryId, contextValue.Name, contextValue.Value);
							}
							catch (Exception ex2)
							{
								num2++;
								if (num2 == 3)
								{
									DisplayError(ex2.Message);
								}
								continue;
							}
							break;
						}
					}
					bool flag = false;
					for (int j = 0; j < newQueries[i].Documents.Count; j++)
					{
						num2 = 0;
						string url = newQueries[i].Documents[j].Url;
						short labelId = (short)newQueries[i].Documents[j].LabelId;
						if (newQueries[i].Documents[j].DocId != -1)
						{
							continue;
						}
						while (true)
						{
							try
							{
								int num3 = _remoteRankingTuner.AddTuningDocument(url);
								if (num3 != -1)
								{
									newQueries[i].Documents[j].DocId = num3;
									_remoteRankingTuner.AddSingleJudgementForTuningQuery(num, num3, labelId);
									if (newQueries[i].Documents[j].IsJudged)
									{
										flag = true;
									}
								}
							}
							catch (Exception ex3)
							{
								num2++;
								if (num2 == 3)
								{
									DisplayError(ex3.Message);
								}
								continue;
							}
							break;
						}
					}
					if (flag)
					{
						UpdateQueryMeasures(newQueries[i]);
					}
				}
				_tuningQueriesInThisSet.Add(text, newQueries[i].QueryId);
			}
			numCompleted++;
		}
		ViewState["QueriesInSet"] = _tuningQueriesInThisSet;
		GetUpToDateQueryLevelInfo(reRunEvalIfNeeded: false);
		UpdateViewStateFromMemory();
		BindQueriesToGridView();
	}

	private List<TuningQuery> AddSampledQueriesToSet(int samplingMethod, int numQueries)
	{
		List<TuningQuery> list = null;
		int num = 0;
		while (true)
		{
			try
			{
				list = _remoteRankingTuner.SampleQueriesForTuning((QuerySetConstructionMethods)samplingMethod, numQueries, _modelDetails.SourceId);
			}
			catch (Exception ex)
			{
				num++;
				if (num == 3)
				{
					DisplayError(ex.Message);
				}
				continue;
			}
			break;
		}
		if (list == null)
		{
			new List<TuningQuery>();
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].ContextValues = GetContextValues(null);
			list[i].Documents = new List<JudgedDocument>();
		}
		return list;
	}

	private List<TuningQuery> AddGivenQueriesToSet(string[] userQueries)
	{
		if (userQueries.Length <= 1)
		{
			return new List<TuningQuery>();
		}
		List<TuningQuery> list = new List<TuningQuery>();
		for (int i = 1; i < userQueries.Length; i++)
		{
			string text = userQueries[i].Trim().ToLower();
			if (text.Length > 0 && !_tuningQueriesInThisSet.ContainsKey(text))
			{
				TuningQuery tuningQuery = new TuningQuery(-1, text, _querySetId);
				tuningQuery.ContextValues = GetContextValues(null);
				tuningQuery.Documents = new List<JudgedDocument>();
				list.Add(tuningQuery);
				UpdateQueryMeasures(tuningQuery);
			}
		}
		return list;
	}

	private List<TuningQuery> AddImportedQueriesToSet(string[] queryPickingOptions)
	{
		if (queryPickingOptions.Length <= 1)
		{
			return new List<TuningQuery>();
		}
		XElement xElement = null;
		try
		{
			xElement = XElement.Load(new StringReader(queryPickingOptions[1]));
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		if (xElement == null || xElement.Elements("Query") == null)
		{
			return new List<TuningQuery>();
		}
		List<TuningQuery> list = new List<TuningQuery>();
		foreach (XElement item in xElement.Elements("Query"))
		{
			if (item.Attribute("QueryString") != null)
			{
				string text = item.Attribute("QueryString").Value.Trim();
				if (text.Length > 0 && !_tuningQueriesInThisSet.ContainsKey(text))
				{
					TuningQuery tuningQuery = new TuningQuery(-1, text, _querySetId);
					tuningQuery.ContextValues = GetContextValues(item);
					tuningQuery.Documents = ((item.Element("Judgements") != null) ? GetJudgedDocumentList(item.Element("Judgements")) : new List<JudgedDocument>());
					list.Add(tuningQuery);
					UpdateQueryMeasures(tuningQuery);
				}
			}
		}
		return list;
	}

	private List<JudgedDocument> GetResultsDocumentList(TuningQuery tuningQuery)
	{
		List<JudgedDocument> list = new List<JudgedDocument>();
		int queryId = tuningQuery.QueryId;
		List<JudgedDocument> list2 = null;
		try
		{
			list2 = _remoteRankingTuner.GetJudgementsForTuningQuery(queryId);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		Dictionary<int, JudgedDocument> dictionary = new Dictionary<int, JudgedDocument>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (JudgedDocument item2 in list2)
		{
			if (dictionary.ContainsKey(item2.DocId))
			{
				if ((short)item2.LabelId > (short)dictionary[item2.DocId].LabelId)
				{
					dictionary[item2.DocId].LabelId = item2.LabelId;
				}
			}
			else
			{
				dictionary.Add(item2.DocId, item2);
			}
			dictionary2.Add(item2.Url, item2.DocId);
		}
		RemoteKeywordQueryHelper remoteKeywordQueryHelper = new RemoteKeywordQueryHelper(_searchAppProxy, _searchObjectOwner);
		List<string> orderedRelevantResultUrls = remoteKeywordQueryHelper.GetOrderedRelevantResultUrls(tuningQuery, _rankingModelId, _modelDetails.SourceId, 10);
		if (orderedRelevantResultUrls != null)
		{
			foreach (string item3 in orderedRelevantResultUrls)
			{
				int num = -1;
				if (dictionary2.ContainsKey(item3))
				{
					num = dictionary2[item3];
				}
				else
				{
					try
					{
						num = _remoteRankingTuner.AddTuningDocument(item3);
					}
					catch (Exception ex2)
					{
						DisplayError(ex2.Message);
					}
				}
				if (num != -1)
				{
					JudgedDocument item = null;
					if (!dictionary.ContainsKey(num))
					{
						try
						{
							if (_remoteRankingTuner.AddSingleJudgementForTuningQuery(queryId, num, 0) == 0)
							{
								item = new JudgedDocument(num, item3, TuningJudgementLabels.Unjudged, queryId);
							}
						}
						catch (Exception ex3)
						{
							DisplayError(ex3.Message);
						}
					}
					else
					{
						item = dictionary[num];
					}
					list.Add(item);
				}
				else
				{
					DisplayError("Unexpected error");
				}
			}
		}
		return list;
	}

	private List<JudgedDocument> GetJudgedDocumentList(XElement judgementElement)
	{
		List<JudgedDocument> list = new List<JudgedDocument>();
		foreach (XElement item in judgementElement.Elements("Document"))
		{
			if (item.Attribute("Url") == null || item.Attribute("Label") == null)
			{
				continue;
			}
			string text = item.Attribute("Url").Value.Trim();
			string text2 = item.Attribute("Label").Value.Trim();
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				continue;
			}
			TuningJudgementLabels lId = TuningJudgementLabels.BrokenLink;
			bool flag = false;
			try
			{
				lId = JudgedDocument.StringToLabelId(text2);
				flag = true;
			}
			catch
			{
			}
			if (!flag)
			{
				int result = 1;
				if (int.TryParse(text2, out result))
				{
					lId = (TuningJudgementLabels)result;
					flag = true;
				}
			}
			if (flag)
			{
				list.Add(new JudgedDocument(-1, text, lId, -1));
			}
		}
		return list;
	}

	private List<TuningQueryContext> GetContextValues(XElement queryElement)
	{
		int num = 0;
		int num2 = -1;
		string empty = string.Empty;
		while (true)
		{
			try
			{
				num2 = RankerTuningUtils.GetCurrentLanguage(ScriptApplicationManager.GetCurrent(this));
				empty = RankerTuningUtils.GetCurrentUser(Context);
				if (queryElement == null)
				{
					break;
				}
				if (queryElement.Attribute(RankerTuningConstants.LanguageIdQueryContextKey) != null)
				{
					string s = queryElement.Attribute(RankerTuningConstants.LanguageIdQueryContextKey).Value.Trim();
					int result = -1;
					if (int.TryParse(s, out result))
					{
						num2 = result;
					}
				}
				if (queryElement.Attribute(RankerTuningConstants.UserIdQueryContextKey) != null)
				{
					queryElement.Attribute(RankerTuningConstants.UserIdQueryContextKey).Value.Trim();
					if (Guid.TryParse(empty, out var result2) && KnownUserId(result2))
					{
						empty = result2.ToString();
					}
				}
			}
			catch (Exception ex)
			{
				num++;
				if (num == 3)
				{
					DisplayError(ex.Message);
				}
				continue;
			}
			break;
		}
		List<TuningQueryContext> list = new List<TuningQueryContext>();
		if (num2 != -1)
		{
			list.Add(new TuningQueryContext(RankerTuningConstants.LanguageIdQueryContextKey, num2.ToString()));
		}
		if (!string.IsNullOrEmpty(empty))
		{
			list.Add(new TuningQueryContext(RankerTuningConstants.UserIdQueryContextKey, empty));
		}
		return list;
	}

	private void GenerateAQuerySetName()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (QuerySet allQuerySet in _remoteRankingTuner.GetAllQuerySets(_rankingModelId))
		{
			if (!hashSet.Contains(allQuerySet.Name))
			{
				hashSet.Add(allQuerySet.Name);
			}
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0} - JudgementSet", new object[1] { _modelDetails.Name });
		string text2 = text;
		int num = 1;
		while (hashSet.Contains(text2))
		{
			text2 = text + num;
			num++;
		}
		_querySetName = text2;
	}

	private void CreateOrUpdateQuerySet()
	{
		_querySetName = txtboxQuerySetName.Text.Trim();
		if (string.IsNullOrEmpty(_querySetName))
		{
			GenerateAQuerySetName();
			txtboxQuerySetName.Text = _querySetName;
		}
		try
		{
			_querySetId = _remoteRankingTuner.CreateOrUpdateQuerySet(_querySetId, _querySetName, _rankingModelId);
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		if (_querySetId == -2601)
		{
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Query set with name {0} already exists.", new object[1] { _querySetName }));
		}
		else if (_querySetId == -1)
		{
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Unable add query set {0}", new object[1] { _querySetName }));
		}
		hyperlinkExportQueriesToFile.NavigateUrl = $"ExportQueries.aspx?modelID={_rankingModelId}&querySetID={_querySetId}";
	}
}
