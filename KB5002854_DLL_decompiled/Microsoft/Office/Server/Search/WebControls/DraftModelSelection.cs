using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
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
public class DraftModelSelection : Page, IPostBackEventHandler
{
	protected const string pageTitle = "Ranking models";

	protected const string okMsg = "OK";

	protected const string createNewMsg = "Create new";

	protected const string draftModelCreateErrorMsg = "Could not create a draft model";

	protected const string builtInModelDeleteMsg = "Cannot delete a built-in ranking model";

	protected const string deleteUnsuccessfulMsg = "Delete operation was unsuccessful";

	protected const string modelNotFoundMsg = "Chosen ranking model was not found";

	protected const string unexpectedErrorMsg = "Unexpected error";

	protected const string accessViolationMsg = "Concurrency violation - an attempt was made to modify the same ranking model in another session";

	protected const string modelIDParameter = "modelID";

	protected SPGridView gridViewRankingModels;

	protected PageLevelError pageLevelError;

	protected Button buttonOK;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	private RemoteRanking _remoteRanking;

	protected Microsoft.Office.Server.Search.Administration.RankingModel _chosenRankingModel;

	protected Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> _draftRankingModels;

	protected Guid _rankingModelId;

	public DraftModelSelection()
	{
		_draftRankingModels = new Dictionary<Guid, Microsoft.Office.Server.Search.Administration.RankingModel>();
	}

	protected override void OnInit(EventArgs e)
	{
		_rankingModelId = Guid.Empty;
		if (!Guid.TryParse(base.Request.QueryString["modelID"], out _rankingModelId))
		{
			throw new InvalidDataException();
		}
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRanking = new RemoteRanking(_searchAppProxy, _searchObjectOwner, RankingFilter.Administration);
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		Page.Header.Title = "Ranking models";
		GetDraftModelsForChosenOne();
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
		buttonOK.Text = "OK";
	}

	private void GetDraftModelsForChosenOne()
	{
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list = null;
		List<Microsoft.Office.Server.Search.Administration.RankingModel> list2 = null;
		_chosenRankingModel = null;
		try
		{
			list = _remoteRankingTuner.GetAllRankingModels(includeDrafts: false);
			list2 = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			return;
		}
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel model in list2)
		{
			if (model.ID == _rankingModelId)
			{
				_chosenRankingModel = model;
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
					break;
				}
				if (tunableModelDetails.LastSavedModelId == _rankingModelId)
				{
					_draftRankingModels.Add(model.ID, model);
				}
			}
			catch (Exception ex2)
			{
				DisplayError(ex2.Message);
				break;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_chosenRankingModel == null)
		{
			DisplayError("Chosen ranking model was not found");
		}
		else
		{
			BindModelsToGridView();
		}
	}

	private void BindModelsToGridView()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Name"));
		dataTable.Columns.Add(new DataColumn("ModelId"));
		dataTable.Columns.Add(new DataColumn("ModifiedDate"));
		dataTable.Columns.Add("HiddenMenuItems", typeof(string));
		foreach (KeyValuePair<Guid, Microsoft.Office.Server.Search.Administration.RankingModel> draftRankingModel in _draftRankingModels)
		{
			DataRow dataRow = dataTable.NewRow();
			string name = draftRankingModel.Value.Name;
			dataRow["Name"] = RankerTuningUtils.UnEscapeStringFromSql(name);
			dataRow["ModelId"] = draftRankingModel.Key.ToString();
			dataRow["ModifiedDate"] = draftRankingModel.Value.LastModified.ToShortDateString();
			dataRow["HiddenMenuItems"] = string.Empty;
			dataTable.Rows.Add(dataRow);
		}
		DataRow dataRow2 = dataTable.NewRow();
		dataRow2["Name"] = "Create new";
		dataRow2["ModelId"] = Guid.Empty.ToString();
		dataRow2["ModifiedDate"] = string.Empty;
		dataRow2["HiddenMenuItems"] = "menuItemTemplateDelete";
		dataTable.Rows.Add(dataRow2);
		((BaseDataBoundControl)(object)gridViewRankingModels).DataSource = dataTable;
		((Control)(object)gridViewRankingModels).DataBind();
		gridViewRankingModels.DataBoundHasBeenRaised = true;
		((GridView)(object)gridViewRankingModels).AutoGenerateColumns = false;
		gridViewRankingModels.AllowGrouping = false;
		((Control)(object)gridViewRankingModels).EnableViewState = false;
		((WebControl)(object)gridViewRankingModels).BorderStyle = BorderStyle.Solid;
		((GridView)(object)gridViewRankingModels).HeaderRow.Font.Bold = true;
		((GridView)(object)gridViewRankingModels).GridLines = GridLines.Both;
		((GridView)(object)gridViewRankingModels).AllowSorting = false;
		buttonOK.Click += buttonOK_Click;
	}

	private void MoveOnWithNewDraft()
	{
		Guid guid = Guid.NewGuid();
		int num = 0;
		try
		{
			num = _remoteRankingTuner.CreateDraftModelForTuning(_rankingModelId, guid, RankerTuningConstants.RestrictToLinearModels);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			return;
		}
		if (num != 0)
		{
			DisplayError("Could not create a draft model");
		}
		else
		{
			GoToEditRankingModel(guid);
		}
	}

	private void GoToEditRankingModel(Guid draftModelId)
	{
		try
		{
			int num = _remoteRankingTuner.BeginTuningSession(draftModelId);
			if (num != -10011 && num < 0)
			{
				DisplayError("Unexpected error");
				return;
			}
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
			return;
		}
		string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={draftModelId}";
		SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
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
		_ = Guid.Empty;
		switch (text)
		{
		case "delete":
		{
			int num = 0;
			try
			{
				num = _remoteRankingTuner.DeleteDraftTuningModel(guid);
			}
			catch (Exception ex)
			{
				DisplayError(string.Format("{0} : {1}", "Delete operation was unsuccessful", ex.Message));
				break;
			}
			if (num != 0)
			{
				DisplayError("Delete operation was unsuccessful");
				break;
			}
			_draftRankingModels.Remove(guid);
			BindModelsToGridView();
			break;
		}
		case "choose":
			if (guid == Guid.Empty)
			{
				MoveOnWithNewDraft();
			}
			else
			{
				GoToEditRankingModel(guid);
			}
			break;
		}
	}

	private void buttonOK_Click(object sender, EventArgs e)
	{
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
	}

	private void DisplayError(string message)
	{
		((Control)(object)pageLevelError).Visible = true;
		pageLevelError.ErrorText = message;
		buttonOK.Visible = true;
	}
}
