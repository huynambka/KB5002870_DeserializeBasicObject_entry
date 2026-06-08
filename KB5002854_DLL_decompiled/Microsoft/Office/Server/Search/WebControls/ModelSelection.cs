using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ModelSelection : Page, IPostBackEventHandler
{
	protected const string pageTitle = "Ranking models";

	protected const string okMsg = "OK";

	protected const string linearStageErrorMsg = "Choose a ranking model that has at least one linear stage";

	protected const string builtInModelDeleteMsg = "Cannot delete a built-in ranking model";

	protected const string noModelsMsg = "No ranking models are available";

	protected const string deleteUnsuccessfulMsg = "Delete operation was unsuccessful";

	protected const string draftModelCreateErrorMsg = "Could not create draft model";

	protected const string unexpectedErrorMsg = "Unexpected error";

	protected const string accessViolationMsg = "Concurrency violation - an attempt was made to modify the same ranking model in another session";

	protected SPGridView gridViewRankingModels;

	protected PageLevelError pageLevelError;

	protected Button buttonOK;

	protected Dictionary<string, Guid> _modelNameToGuid;

	protected Dictionary<Guid, string> _modelGuidToDisplayName;

	protected Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> _oobRankingModels;

	protected Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> _nonOOBRankingModels;

	protected bool _nonOOBModelListChanged;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	private RemoteRanking _remoteRanking;

	public ModelSelection()
	{
		_modelNameToGuid = new Dictionary<string, Guid>();
		_modelGuidToDisplayName = new Dictionary<Guid, string>();
		_oobRankingModels = new Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel>();
		_nonOOBRankingModels = new Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel>();
		_nonOOBModelListChanged = true;
	}

	protected override void OnInit(EventArgs e)
	{
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRanking = new RemoteRanking(_searchAppProxy, _searchObjectOwner, RankingFilter.Administration);
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		Page.Header.Title = "Ranking models";
		InitialiseOOBModels();
		InitialiseNonOOBModels();
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
		buttonOK.Text = "OK";
	}

	protected void AddNonOOBModelToNameDictionaries(string modelName, Guid modelId)
	{
		string empty = string.Empty;
		if (_modelNameToGuid.ContainsKey(modelName))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} - Copy", new object[1] { modelName });
			if (_modelNameToGuid.ContainsKey(text))
			{
				int num = 0;
				do
				{
					num++;
					text = string.Format(CultureInfo.InvariantCulture, "{0} - Copy {1}", new object[2] { modelName, num });
				}
				while (_modelNameToGuid.ContainsKey(text));
			}
			empty = text;
		}
		else
		{
			empty = modelName;
		}
		_modelNameToGuid.Add(empty, modelId);
		if (!_modelGuidToDisplayName.ContainsKey(modelId))
		{
			_modelGuidToDisplayName.Add(modelId, empty);
		}
	}

	protected void InitialiseOOBModels()
	{
		RemoteRanking remoteRanking = new RemoteRanking(_searchAppProxy, RankerTuningUtils.SearchObjectOwner, RankingFilter.Query);
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list = null;
		try
		{
			list = remoteRanking.GetRankingModels();
		}
		catch (Exception ex)
		{
			list = new List<Microsoft.Office.Server.Search.Administration.RankingModel>();
			DisplayError(ex.Message);
			return;
		}
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel item in list)
		{
			if (item.IsBuiltIn)
			{
				Guid iD = item.ID;
				_oobRankingModels.Add(iD, item);
				string text = iD.ToString();
				string text2 = ((item.Name == null) ? text : item.Name);
				if (_modelNameToGuid.ContainsKey(text2))
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { text2, text });
				}
				_modelNameToGuid.Add(text2, item.ID);
				_modelGuidToDisplayName.Add(item.ID, text2);
			}
		}
		foreach (KeyValuePair<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> oobRankingModel in _oobRankingModels)
		{
			string text3 = oobRankingModel.Key.ToString();
			string text4 = ((oobRankingModel.Value.Name == null) ? text3 : oobRankingModel.Value.Name);
			if (_modelNameToGuid.ContainsKey(text4))
			{
				text4 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { text4, text3 });
			}
		}
	}

	protected void InitialiseNonOOBModels()
	{
		_nonOOBRankingModels = new Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel>();
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list = null;
		try
		{
			list = _remoteRankingTuner.GetAllRankingModels(includeDrafts: false);
		}
		catch (Exception ex)
		{
			list = new List<Microsoft.Office.Server.Search.Administration.RankingModel>();
			DisplayError(ex.Message);
			return;
		}
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel item in list)
		{
			if (!item.IsBuiltIn)
			{
				Guid iD = item.ID;
				if (!(iD == RankerTuningConstants.ExtractionModelGuid))
				{
					_nonOOBRankingModels.Add(iD, item);
					string text = iD.ToString();
					string modelName = ((item.Name == null) ? text : item.Name);
					AddNonOOBModelToNameDictionaries(modelName, iD);
				}
			}
		}
		_nonOOBModelListChanged = false;
	}

	private void BindModelsToGridView()
	{
		bool flag = false;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Name"));
		dataTable.Columns.Add(new DataColumn("ModelId"));
		dataTable.Columns.Add(new DataColumn("IsBaseModel"));
		dataTable.Columns.Add(new DataColumn("ModifiedDate"));
		dataTable.Columns.Add("HiddenMenuItems", typeof(string));
		foreach (KeyValuePair<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> oobRankingModel in _oobRankingModels)
		{
			flag = true;
			DataRow dataRow = dataTable.NewRow();
			string value = _modelGuidToDisplayName[oobRankingModel.Key];
			dataRow["Name"] = value;
			dataRow["ModelId"] = oobRankingModel.Key.ToString();
			dataRow["IsBaseModel"] = "Base model";
			dataRow["ModifiedDate"] = oobRankingModel.Value.LastModified.ToShortDateString();
			dataRow["HiddenMenuItems"] = "menuItemTemplateEdit,menuItemTemplatePublish,menuItemTemplateDelete";
			dataTable.Rows.Add(dataRow);
		}
		foreach (KeyValuePair<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> nonOOBRankingModel in _nonOOBRankingModels)
		{
			flag = true;
			DataRow dataRow2 = dataTable.NewRow();
			string sqlText = _modelGuidToDisplayName[nonOOBRankingModel.Key];
			dataRow2["Name"] = RankerTuningUtils.UnEscapeStringFromSql(sqlText);
			dataRow2["ModelId"] = nonOOBRankingModel.Key.ToString();
			dataRow2["IsBaseModel"] = "Not base model";
			dataRow2["ModifiedDate"] = nonOOBRankingModel.Value.LastModified.ToShortDateString();
			dataRow2["HiddenMenuItems"] = string.Empty;
			dataTable.Rows.Add(dataRow2);
		}
		if (flag)
		{
			((BaseDataBoundControl)(object)gridViewRankingModels).DataSource = dataTable;
			((Control)(object)gridViewRankingModels).DataBind();
			gridViewRankingModels.DataBoundHasBeenRaised = true;
		}
		else
		{
			DataRow row = dataTable.NewRow();
			dataTable.Rows.Add(row);
			((BaseDataBoundControl)(object)gridViewRankingModels).DataSource = dataTable;
			((Control)(object)gridViewRankingModels).DataBind();
			gridViewRankingModels.DataBoundHasBeenRaised = true;
			int count = ((GridView)(object)gridViewRankingModels).Columns.Count;
			((GridView)(object)gridViewRankingModels).Rows[0].Cells.Clear();
			((GridView)(object)gridViewRankingModels).Rows[0].Cells.Add(new TableCell());
			((GridView)(object)gridViewRankingModels).Rows[0].Cells[0].ColumnSpan = count;
			((GridView)(object)gridViewRankingModels).Rows[0].Cells[0].Text = "No ranking models are available";
		}
		((GridView)(object)gridViewRankingModels).AutoGenerateColumns = false;
		gridViewRankingModels.AllowGrouping = false;
		((Control)(object)gridViewRankingModels).EnableViewState = false;
		((WebControl)(object)gridViewRankingModels).BorderStyle = BorderStyle.Solid;
		((GridView)(object)gridViewRankingModels).HeaderRow.Font.Bold = true;
		((GridView)(object)gridViewRankingModels).GridLines = GridLines.Both;
		((GridView)(object)gridViewRankingModels).AllowSorting = false;
		buttonOK.Click += buttonOK_Click;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		string[] array = eventArgument.Split(',');
		if (array.Length != 2)
		{
			return;
		}
		string text = array[0];
		string input = array[1];
		Guid guid = Guid.Parse(input);
		if (!_modelGuidToDisplayName.TryGetValue(guid, out var value))
		{
			DisplayError("Unexpected error");
			return;
		}
		Guid empty = Guid.Empty;
		switch (text)
		{
		case "delete":
		{
			if (_oobRankingModels.ContainsKey(guid))
			{
				DisplayError("Cannot delete a built-in ranking model");
				break;
			}
			int num3 = 0;
			try
			{
				num3 = _remoteRankingTuner.DeleteTuningModel(guid);
			}
			catch (Exception ex4)
			{
				DisplayError(string.Format("{0} : {1}", "Delete operation was unsuccessful", ex4.Message));
				break;
			}
			if (num3 != 0)
			{
				DisplayError("Delete operation was unsuccessful");
			}
			if (_modelNameToGuid.ContainsKey(value))
			{
				_modelNameToGuid.Remove(value);
			}
			if (_modelGuidToDisplayName.ContainsKey(guid))
			{
				_modelGuidToDisplayName.Remove(guid);
			}
			_nonOOBModelListChanged = true;
			InitialiseNonOOBModels();
			BindModelsToGridView();
			break;
		}
		case "copy":
		{
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = (_nonOOBRankingModels.ContainsKey(guid) ? _nonOOBRankingModels[guid] : _oobRankingModels[guid]);
			empty = rankingModel.ResultSourceId;
			Guid guid2 = Guid.NewGuid();
			Guid guid3 = Guid.NewGuid();
			string text4 = string.Format(CultureInfo.InvariantCulture, "{0} - Copy", new object[1] { value });
			string text5 = text4;
			int num = 1;
			int num2 = 0;
			bool flag3 = true;
			while (true)
			{
				try
				{
					num2 = _remoteRankingTuner.CopyModelForTuning(rankingModel.ID, guid2, guid3, empty, text5, RankerTuningConstants.RestrictToLinearModels);
				}
				catch (Exception ex2)
				{
					DisplayError(ex2.Message);
					break;
				}
				if (num2 == -3 && RankerTuningConstants.RestrictToLinearModels)
				{
					flag3 = false;
					DisplayError("Choose a ranking model that has at least one linear stage");
					break;
				}
				switch (num2)
				{
				case -2:
					break;
				case -1:
					flag3 = false;
					DisplayError("Unexpected error");
					return;
				default:
					if (empty != Guid.Empty && flag3)
					{
						try
						{
							_remoteRankingTuner.AddSetForClicksOnHeadQueries(guid2, empty);
						}
						catch (Exception ex3)
						{
							flag3 = false;
							DisplayError(ex3.Message);
							return;
						}
					}
					if (flag3 && StartNewTuningSession(guid3))
					{
						string text6 = $"EditRankingModel.aspx?modelId={guid2}&draftModelId={guid3}&modelName={text5}&seedModelName={value}";
						SPUtility.Redirect(text6, (SPRedirectFlags)1, HttpContext.Current);
					}
					return;
				}
				text5 = text4 + num;
				num++;
			}
			break;
		}
		case "edit":
		{
			bool flag = false;
			try
			{
				flag = _remoteRankingTuner.IsManuallyTunableModel(guid);
			}
			catch (Exception ex)
			{
				DisplayError(ex.Message);
				break;
			}
			if (!flag && RankerTuningConstants.RestrictToLinearModels)
			{
				DisplayError("Choose a ranking model that has at least one linear stage");
				break;
			}
			bool error;
			bool flag2 = ChosenOneHasDrafts(guid, out error);
			if (!error)
			{
				if (flag2)
				{
					string text3 = $"DraftModelSelection.aspx?modelID={guid}";
					SPUtility.Redirect(text3, (SPRedirectFlags)1, HttpContext.Current);
				}
				else
				{
					MoveOnWithNewDraft(guid);
				}
			}
			break;
		}
		case "publish":
		{
			string text2 = $"PublishRankingModel.aspx?modelID={guid}";
			SPUtility.Redirect(text2, (SPRedirectFlags)1, HttpContext.Current);
			break;
		}
		}
	}

	private bool StartNewTuningSession(Guid draftModelId)
	{
		try
		{
			int num = _remoteRankingTuner.BeginTuningSession(draftModelId);
			if (num != -10011)
			{
				if (num < 0)
				{
					DisplayError("Unexpected error");
					return false;
				}
				return true;
			}
			SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			return false;
		}
		return false;
	}

	private void buttonOK_Click(object sender, EventArgs e)
	{
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_nonOOBModelListChanged)
		{
			InitialiseNonOOBModels();
		}
		BindModelsToGridView();
	}

	private void DisplayError(string message)
	{
		((Control)(object)pageLevelError).Visible = true;
		pageLevelError.ErrorText = message;
		buttonOK.Visible = true;
	}

	private bool ChosenOneHasDrafts(Guid rankingModelId, out bool error)
	{
		error = false;
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list = null;
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list2 = null;
		try
		{
			list = _remoteRankingTuner.GetAllRankingModels(includeDrafts: false);
			list2 = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			error = true;
			return false;
		}
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel model in list2)
		{
			if (model.ID == rankingModelId)
			{
				_ = model;
			}
			if (model.IsBuiltIn || list.Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == model.ID) != null)
			{
				continue;
			}
			try
			{
				TunableRankingModel tunableModelDetails = _remoteRankingTuner.GetTunableModelDetails(model.ID);
				if (tunableModelDetails == null || !tunableModelDetails.IsInitialised)
				{
					DisplayError("Unexpected error");
					error = true;
					return false;
				}
				if (tunableModelDetails.LastSavedModelId == rankingModelId)
				{
					return true;
				}
			}
			catch (Exception ex2)
			{
				DisplayError(ex2.Message);
				error = true;
				return false;
			}
		}
		return false;
	}

	private void MoveOnWithNewDraft(Guid modelId)
	{
		Guid guid = Guid.NewGuid();
		int num = 0;
		bool flag = true;
		try
		{
			num = _remoteRankingTuner.CreateDraftModelForTuning(modelId, guid, RankerTuningConstants.RestrictToLinearModels);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			return;
		}
		if (num == -3 && RankerTuningConstants.RestrictToLinearModels)
		{
			flag = false;
			DisplayError("Choose a ranking model that has at least one linear stage");
		}
		else if (num == -1)
		{
			flag = false;
			DisplayError("Unexpected error");
		}
		else if (flag && CopyEvaluations(modelId, guid) && StartNewTuningSession(guid))
		{
			string text = $"EditRankingModel.aspx?modelId={modelId}&draftModelId={guid}";
			SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private bool CopyEvaluations(Guid original, Guid copy)
	{
		try
		{
			foreach (KeyValuePair<int, double> item in _remoteRankingTuner.GetAggregateMetricsForModel(original, DisplayMetrics.DCGAt5))
			{
				_remoteRankingTuner.LogEvaluationRun(copy, item.Key, DisplayMetrics.DCGAt5, item.Value);
				foreach (KeyValuePair<int, double> item2 in _remoteRankingTuner.GetQueryLevelMetricsForModel(original, item.Key, DisplayMetrics.DCGAt5))
				{
					_remoteRankingTuner.LogEvaluation(copy, item2.Key, DisplayMetrics.DCGAt5, item2.Value);
				}
			}
			foreach (KeyValuePair<int, double> item3 in _remoteRankingTuner.GetAggregateMetricsForModel(original, DisplayMetrics.JudgementCoverage))
			{
				_remoteRankingTuner.LogEvaluationRun(copy, item3.Key, DisplayMetrics.JudgementCoverage, item3.Value);
				foreach (KeyValuePair<int, double> item4 in _remoteRankingTuner.GetQueryLevelMetricsForModel(original, item3.Key, DisplayMetrics.JudgementCoverage))
				{
					_remoteRankingTuner.LogEvaluation(copy, item4.Key, DisplayMetrics.JudgementCoverage, item4.Value);
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}
}
