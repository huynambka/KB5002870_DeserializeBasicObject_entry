using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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
public class SideBySide : Page
{
	protected const string modelIDParameter = "modelID";

	protected const string draftModelIDParameter = "draftModelId";

	protected const string modelNameParameter = "modelName";

	protected const string seedModelNameParameter = "seedModelName";

	protected const string querySetIDParameter = "querySetId";

	protected const string queryStringParameter = "k";

	protected const string queryIDParameter = "queryId";

	protected const string nextMsg = "Next query";

	protected const string doneMsg = "Done";

	protected const string updatingQueryMsg = "Updating judgments for this query";

	protected const string enterUserNameMsg = "User name";

	protected const string pickLanguageMsg = "Language";

	protected const string userProfileErrorMsg = "Unable to access user profile for the user name";

	protected const string modelTypeToolTipMsg = "Choose the baseline ranking model for comparison";

	protected const string resultsFromSavedModelMsg = "Results with saved model";

	protected const string resultsFromBaselineModelMsg = "Results with base Model";

	protected const string resultsFromCurrentModelMsg = "Results with current model";

	protected DataProviderScriptWebPart BaselineDataProvider;

	protected DataProviderScriptWebPart PrototypeDataProvider;

	protected SearchBoxScriptWebPart SearchBox;

	protected ResultScriptWebPart ResultsBaseline;

	protected ResultScriptWebPart ResultsPrototype;

	protected DropDownList ddlModelType;

	protected Label labelCurrentModel;

	protected Button buttonNextQuery;

	protected Button buttonDoneJudging;

	protected PageLevelError pageLevelError;

	protected Label labelLanguage;

	protected DropDownList ddlLanguage;

	protected Label labelUserName;

	protected TextBox txtboxUserName;

	protected Label labelQueryCounter;

	protected Guid _rankingModelId;

	protected Guid _baselineModelId;

	protected Guid _draftRankingModelId;

	protected Guid _sourceId;

	protected string _rankingModelName;

	protected string _seedModelName;

	protected int _querySetId;

	protected string _userQuery;

	protected int _queryId;

	protected Dictionary<string, JudgedDocument> _judgedDocuments;

	protected string _currUserProfileId;

	protected string _currLanguageId;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	protected Dictionary<string, int> _langNameToId;

	protected Dictionary<string, string> _currQueryContextValues;

	protected List<TuningQuery> _allQueries;

	protected int _index;

	private void GetBaselineModelId()
	{
		TunableRankingModel tunableModelDetails = _remoteRankingTuner.GetTunableModelDetails(_rankingModelId);
		_baselineModelId = tunableModelDetails.BaseModelId;
		_sourceId = tunableModelDetails.SourceId;
	}

	private void DisplayError(string message)
	{
		pageLevelError.ErrorText = message;
	}

	protected override void OnInit(EventArgs e)
	{
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		_rankingModelId = Guid.Parse(base.Request.QueryString["modelID"]);
		_draftRankingModelId = Guid.Parse(base.Request.QueryString["draftModelId"]);
		_rankingModelName = base.Request.QueryString["modelName"];
		_seedModelName = base.Request.QueryString["seedModelName"];
		_querySetId = int.Parse(base.Request.QueryString["querySetId"]);
		_queryId = int.Parse(base.Request.QueryString["queryId"]);
		GetBaselineModelId();
		buttonNextQuery.Text = "Next query";
		buttonDoneJudging.Text = "Done";
		ResultsBaseline.ShowPaging = true;
		ResultsBaseline.ShowSortOptions = false;
		ResultsBaseline.ShowBestBets = false;
		ResultsBaseline.ShowDefinitions = false;
		ResultsBaseline.ShowDidYouMean = false;
		ResultsBaseline.ShowAdvancedLink = false;
		ResultsBaseline.ShowPreferencesLink = false;
		ResultsBaseline.ResultsPerPage = 10;
		ResultsBaseline.ShowLanguageOptions = false;
		ResultsPrototype.ShowPaging = true;
		ResultsPrototype.ShowSortOptions = false;
		ResultsPrototype.ShowBestBets = false;
		ResultsPrototype.ShowDefinitions = false;
		ResultsPrototype.ShowDidYouMean = false;
		ResultsPrototype.ShowAdvancedLink = false;
		ResultsPrototype.ShowPreferencesLink = false;
		ResultsPrototype.ResultsPerPage = 10;
		ResultsPrototype.ShowLanguageOptions = false;
		BaselineDataProvider.FallbackRankingModelID = _baselineModelId.ToString();
		BaselineDataProvider.EnableQueryRules = false;
		BaselineDataProvider.TrimDuplicates = false;
		BaselineDataProvider.EnableInterleaving = false;
		PrototypeDataProvider.FallbackRankingModelID = _draftRankingModelId.ToString();
		PrototypeDataProvider.EnableQueryRules = false;
		PrototypeDataProvider.TrimDuplicates = false;
		PrototypeDataProvider.EnableInterleaving = false;
		if (_sourceId != Guid.Empty)
		{
			BaselineDataProvider.SourceID = _sourceId.ToString();
			PrototypeDataProvider.SourceID = _sourceId.ToString();
		}
		ddlModelType.SelectedIndexChanged += ddlModelType_SelectedIndexChanged;
		ddlModelType.ToolTip = "Choose the baseline ranking model for comparison";
		labelCurrentModel.Text = "Results with current model";
		buttonNextQuery.Click += buttonNextQuery_Click;
		buttonDoneJudging.Click += buttonDoneJudging_Click;
		((Control)(object)pageLevelError).Visible = false;
		_allQueries = _remoteRankingTuner.GetQueriesInQuerySet(_querySetId);
		_index = 0;
		while (_index < _allQueries.Count && _allQueries[_index].QueryId != _queryId)
		{
			_index++;
		}
		_userQuery = _allQueries[_index].UserQuery;
		labelQueryCounter.Text = $"Evaluate query ({_index + 1} / {_allQueries.Count})";
		labelQueryCounter.Font.Bold = true;
		labelQueryCounter.Font.Size = 15;
		buttonNextQuery.Enabled = _allQueries.Count > 1;
		GetCurrentQueryContext();
		InitialiseUser();
		InitialiseLanguages();
	}

	protected void ddlModelType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (ddlModelType.SelectedIndex == 0)
		{
			BaselineDataProvider.FallbackRankingModelID = _baselineModelId.ToString();
		}
		else
		{
			BaselineDataProvider.FallbackRankingModelID = _rankingModelId.ToString();
		}
	}

	private void GetCurrentQueryContext()
	{
		List<TuningQueryContext> contextValuesForTuningQuery = _remoteRankingTuner.GetContextValuesForTuningQuery(_queryId);
		_currQueryContextValues = new Dictionary<string, string>();
		foreach (TuningQueryContext item in contextValuesForTuningQuery)
		{
			_currQueryContextValues.Add(item.Name, item.Value);
		}
	}

	private void InitialiseUser()
	{
		_currUserProfileId = null;
		labelUserName.Text = "User name";
		Guid result = Guid.Empty;
		bool flag = false;
		if (_currQueryContextValues.ContainsKey(RankerTuningConstants.UserIdQueryContextKey))
		{
			flag = Guid.TryParse(_currQueryContextValues[RankerTuningConstants.UserIdQueryContextKey], out result);
		}
		try
		{
			if (!flag)
			{
				string currentUser = RankerTuningUtils.GetCurrentUser(Context);
				if (currentUser != null && Guid.TryParse(currentUser, out result))
				{
					_currUserProfileId = result.ToString();
					_currQueryContextValues.Add(RankerTuningConstants.UserIdQueryContextKey, result.ToString());
					flag = true;
				}
			}
			if (flag)
			{
				SPServiceContext context = SPServiceContext.GetContext(Context);
				UserProfileManager userProfileManager = new UserProfileManager(context);
				UserProfile userProfile = userProfileManager.GetUserProfile(result);
				txtboxUserName.Text = userProfile.AccountName;
			}
		}
		catch (Exception ex)
		{
			pageLevelError.ErrorText = ex.Message;
		}
		txtboxUserName.TextChanged += txtboxUserName_TextChanged;
	}

	protected void txtboxUserName_TextChanged(object sender, EventArgs e)
	{
		string text = txtboxUserName.Text;
		if (text == null || text.Length == 0)
		{
			return;
		}
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(Context);
			UserProfileManager userProfileManager = new UserProfileManager(context);
			UserProfile userProfile = userProfileManager.GetUserProfile(text);
			if (userProfile != null)
			{
				_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(_queryId, RankerTuningConstants.UserIdQueryContextKey, userProfile.ID.ToString());
				if (!_currQueryContextValues.ContainsKey(RankerTuningConstants.UserIdQueryContextKey))
				{
					_currQueryContextValues.Add(RankerTuningConstants.UserIdQueryContextKey, userProfile.ID.ToString());
				}
				else
				{
					_currQueryContextValues[RankerTuningConstants.UserIdQueryContextKey] = userProfile.ID.ToString();
				}
			}
			else
			{
				pageLevelError.ErrorText = string.Format("{0} - {1}", "Unable to access user profile for the user name", text);
			}
		}
		catch (Exception ex)
		{
			pageLevelError.ErrorText = ex.Message;
		}
	}

	private void InitialiseLanguages()
	{
		_currLanguageId = null;
		labelLanguage.Text = "Language";
		int result = int.MinValue;
		bool flag = false;
		if (_currQueryContextValues.ContainsKey(RankerTuningConstants.LanguageIdQueryContextKey))
		{
			flag = int.TryParse(_currQueryContextValues[RankerTuningConstants.LanguageIdQueryContextKey], out result);
		}
		if (!flag)
		{
			int currentLanguage = RankerTuningUtils.GetCurrentLanguage(ScriptApplicationManager.GetCurrent(this));
			if (currentLanguage != -1)
			{
				result = currentLanguage;
				_currLanguageId = result.ToString();
				_currQueryContextValues.Add(RankerTuningConstants.LanguageIdQueryContextKey, result.ToString());
				flag = true;
			}
		}
		_langNameToId = new Dictionary<string, int>();
		int num = 0;
		int index = 0;
		bool flag2 = false;
		int[] queryLanguages = SearchAdminUtils.QueryLanguages;
		foreach (int num2 in queryLanguages)
		{
			string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(num2);
			if (!string.IsNullOrEmpty(queryLanguageDisplayName) && !_langNameToId.ContainsKey(queryLanguageDisplayName))
			{
				_langNameToId.Add(queryLanguageDisplayName, num2);
				ListItem listItem = new ListItem(queryLanguageDisplayName, num.ToString());
				if (flag && result == num2)
				{
					listItem.Selected = true;
					flag2 = true;
				}
				if (num2 == 1033)
				{
					index = num;
				}
				ddlLanguage.Items.Add(listItem);
				num++;
			}
		}
		if (!flag2)
		{
			ddlLanguage.Items[index].Selected = true;
		}
		ddlLanguage.SelectedIndexChanged += ddlLanguage_SelectedIndexChanged;
	}

	protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = ddlLanguage.Items[ddlLanguage.SelectedIndex].Text;
		int num = _langNameToId[text];
		_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(_queryId, RankerTuningConstants.LanguageIdQueryContextKey, num.ToString());
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<script language='javascript'>");
		ScriptLink.RegisterScriptAfterUI(Page, "sp.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "sp.search.js", false);
		stringBuilder.Append(RankerTuningUtils.GetRankingUtilityScript());
		stringBuilder.AppendLine("</script>");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__SideBySideScripts__", stringBuilder.ToString());
	}

	protected override void OnLoad(EventArgs e)
	{
		RegisterScripts();
		if (!base.IsPostBack)
		{
			ddlModelType.Items.Add(new ListItem("Results with base Model"));
			ddlModelType.Items.Add(new ListItem("Results with saved model"));
			ddlModelType.SelectedIndex = 0;
		}
	}

	private void UpdateQueryMeasures(TuningQuery tuningQuery)
	{
		int queryId = tuningQuery.QueryId;
		List<Guid> list = new List<Guid>();
		list.Add(_draftRankingModelId);
		list.Add(_rankingModelId);
		list.Add(_baselineModelId);
		List<Guid> modelsOfInterest = list;
		TuningEvaluationHelper tuningEvaluationHelper = new TuningEvaluationHelper(_searchAppProxy, _searchObjectOwner, _sourceId, modelsOfInterest);
		double judgementCoverage = 0.0;
		try
		{
			tuningEvaluationHelper.ConductEvaluation(queryId, DisplayMetrics.DCGAt5, 10, out judgementCoverage);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private TuningQuery ReturnNextQuery()
	{
		if (!string.IsNullOrEmpty(_currUserProfileId))
		{
			_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(_queryId, RankerTuningConstants.UserIdQueryContextKey, _currUserProfileId);
		}
		if (!string.IsNullOrEmpty(_currLanguageId))
		{
			_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(_queryId, RankerTuningConstants.LanguageIdQueryContextKey, _currLanguageId);
		}
		UpdateQueryMeasures(_allQueries[_index]);
		if (_index == _allQueries.Count - 1)
		{
			_index = 0;
		}
		else
		{
			_index++;
		}
		return _allQueries[_index];
	}

	private void buttonNextQuery_Click(object sender, EventArgs e)
	{
		try
		{
			TuningQuery tuningQuery = ReturnNextQuery();
			int queryId = tuningQuery.QueryId;
			string userQuery = tuningQuery.UserQuery;
			string url = $"SideBySide.aspx?modelID={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={_rankingModelName}&seedModel={_seedModelName}&querySetID={_querySetId}&queryId={queryId}&k={HttpUtility.UrlEncode(userQuery)}#";
			base.Response.Redirect(url, endResponse: false);
		}
		catch (Exception ex)
		{
			pageLevelError.ErrorText = ex.Message;
		}
	}

	private void buttonDoneJudging_Click(object sender, EventArgs e)
	{
		try
		{
			ReturnNextQuery();
			string text = $"QuerySetManagement.aspx?modelID={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}&querySetId={_querySetId}";
			SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
		}
		catch (Exception ex)
		{
			pageLevelError.ErrorText = ex.Message;
		}
	}
}
