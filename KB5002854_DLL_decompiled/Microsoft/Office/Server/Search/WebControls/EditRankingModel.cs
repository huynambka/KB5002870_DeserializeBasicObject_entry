using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditRankingModel : Page, IPostBackEventHandler
{
	private enum CallBackOptions
	{
		InvalidOption = -2,
		AdhocQueryAdd,
		FtrSelectionSuggested,
		FtrSelectionDynamicFeature,
		FtrSelectionGenericStatic,
		FtrSelectionBucketedStatic,
		FtrSelectionFromBaseModel
	}

	protected const int _timeOutMultiplier = 10;

	protected const string _dialogResultHiddenFieldId = "DialogResult";

	protected const string _staticFeaturesViewStateId = "StaticFeaturesToTune";

	protected const string _dynamicFeaturesViewStateId = "DynamicFeaturesToTune";

	protected const string _modelMetricsViewStateId = "ModelMetrics";

	protected const string _draftMetricsViewStateId = "DraftModelMetrics";

	protected const string _baselineMetricsViewStateId = "BaselineMetrics";

	protected const string _judgementCoverageViewStateId = "JudgementCoverage";

	protected const string _tuningSessionIdViewStateId = "TuningSessionId";

	protected const string modelIDParameter = "modelID";

	protected const string draftModelIDParameter = "draftModelId";

	protected const string weightEditControl = "weightEdit";

	protected const string weightEditControlProx = "weightEditProx";

	protected const string showRollbackParameter = "showRollback";

	protected const string doExtractionParameter = "doExtraction";

	protected const string pageTitle = "Edit ranking model";

	protected const string tuningDescriptionMsg = "This model includes the rank features and weights of the ranking model it’s based on. You can customize the model by adding managed properties as additional ranking features, or you can add a feature from the base model and change the weight of that feature";

	protected const string derivedFromModelMsg = "Based on ranking model:";

	protected const string modelNameMsg = "Name of custom ranking model: *";

	protected const string modelGuidMsg = "Ranking model GUID: ";

	protected const string appliesToSourceMsg = "Test queries against this result source:";

	protected const string addQueryStringMsg = "Add judgment set";

	protected const string evaluateQuerySetsMsg = "Save weights";

	protected const string manualTuningMsg = "Manual tuning";

	protected const string addFeaturesMsg = "Add features to customize";

	protected const string saveMsg = "Save";

	protected const string cancelMsg = "Cancel";

	protected const string removeMsg = "Remove";

	protected const string baselineUnavailableMsg = "Baseline unavalable";

	protected const string savedUnavailableMsg = "Saved unavailable";

	protected const string needsJudgementsMsg = "Needs judgments";

	protected const string runEvaluationMsg = "N/A: Run evaluation";

	protected const string resultsFromSavedModelMsg = "Results with saved model";

	protected const string resultsFromBaselineModelMsg = "Results with base model";

	protected const string resultsFromCurrentModelMsg = "Results with current model";

	protected const string modelTypeToolTipMsg = "Choose the baseline ranking model for comparison";

	protected const string discardChangesConfirmMsg = "Please confirm discarding any changes you made to the ranking model";

	protected const string deleteQuerySetMsg = "Please confirm deletion of the judgment set";

	protected const string deleteFeatureMsg = "Please confirm deletion of the feature";

	protected const string runningEvaluationMsg = "Saving the weights and running evaluation on all judgment sets associated with this model";

	protected const string savingModelMsg = "Saving all changes made to the model";

	protected const string revertingModelMsg = "Reverting all changes made to the model";

	protected const string saveModelMsg = "Save the model to associate all displayed judgment sets with it";

	protected const string allQueryToSetMsg = "Add this query to a judgment set";

	protected const string invalidCallbackMsg = "Invalid option returned";

	protected const string invalidNullPropertyName = "Chosen property does not have a valid name";

	protected const string invalidFeatureForPropertyName = "Chosen property does not correspond to a known ranking feature";

	protected const string autoTuneMsg = "Autotune weights";

	protected const string tuningInProgressMsg = "Tuning the weights for the chosen features using judgments provided";

	protected const string noFeaturesToTuneMsg = "You have not added any features to customize";

	protected const string judgeQueriesMsg = "1. Judge queries";

	protected const string addTuneFeaturesMsg = "2. Add and tune features";

	protected const string noQuerySetsMsg = "No judgment sets have been associated with this model";

	protected const string unsuccessfulAutoTuneMsg = "Auto-tuning couldn’t find better weights than the ones you already have";

	protected const string unexpectedErrorMsg = "Unexpected error";

	protected const string modelNotFoundMsg = "Model being edited not found";

	protected const string rankingFeaturesNotFoundMsg = "No ranking features found";

	protected const string accessViolationMsg = "Concurrency violation - an attempt was made to modify the same ranking model in another session";

	protected SPGridView gridJudgedQuerySets;

	protected TextBox txtboxModelName;

	protected Label labelModelName;

	protected Label labelSeedModel;

	protected Label labelSeedModelName;

	protected Label labelSourceName;

	protected Label labelDerivedModelName;

	protected Label labelAppliesToFederatedSource;

	protected DropDownList ddlSourceName;

	protected DropDownList ddlModelType;

	protected Label labelCurrentModel;

	protected LinkButton hyperlinkAddQuerySet;

	protected Button buttonEvaluateQuerySets;

	protected Label labelTuningMessage;

	protected HyperLink hyperlinkAddFeatures;

	protected SPGridView gridFeaturesToTune;

	protected Button buttonCallBack;

	protected HyperLink hyperlinkAddQueryToQuerySet;

	protected InputFormButtonAtBottom buttonSaveRankingModel;

	protected InputFormConfirmButtonAtBottom buttonCancelRankingModel;

	protected PageLevelError pageLevelError;

	protected Button buttonAutoTune;

	protected DataProviderScriptWebPart BaselineDataProvider;

	protected DataProviderScriptWebPart PrototypeDataProvider;

	protected SearchBoxScriptWebPart SearchBox;

	protected ResultScriptWebPart ResultsBaseline;

	protected ResultScriptWebPart ResultsPrototype;

	protected Label labelJudgeQueriesMsg;

	protected Label labelAddTuneFeaturesMsg;

	protected CheckBox chkbxActiveTab;

	protected Guid _rankingModelId;

	protected Guid _draftRankingModelId;

	protected Guid _sourceId;

	protected string _rankingModelName;

	protected string _seedModelName;

	protected Dictionary<int, string> _allQuerySets;

	protected Dictionary<int, int> _allQuerySetsQueryCounts;

	protected bool _seedModelChanged;

	protected bool _showRollback;

	protected bool _judgementsCouldHaveChanged;

	protected List<StaticFeature> _staticFeaturesBeingTuned;

	protected List<DynamicFeature> _dynamicFeaturesBeingTuned;

	protected List<StaticFeature> _staticFeaturesBeingExtracted;

	protected List<DynamicFeature> _dynamicFeaturesBeingExtracted;

	protected Dictionary<Guid, string> _sourceIDs;

	protected Dictionary<int, double> _modelMetrics;

	protected Dictionary<int, double> _draftMetrics;

	protected Dictionary<int, double> _baselineMetrics;

	protected Dictionary<int, double> _judgementCoverage;

	protected TunableRankingModel _modelDetails;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	private RemoteRanking _remoteRanking;

	private bool _initialised;

	protected string autotuneNotEnabledMsg = string.Format(CultureInfo.InvariantCulture, "Auto-tune will be enabled when there are at least {0} queries with {1} judgments each", new object[2]
	{
		RankerTuningConstants.MinNumQueriesForAutoTune,
		RankerTuningConstants.MinNumQDocsPerQueryForAutoTune
	});

	private static bool IsValidCallBackOption(CallBackOptions o)
	{
		switch (o)
		{
		case CallBackOptions.AdhocQueryAdd:
		case CallBackOptions.FtrSelectionSuggested:
		case CallBackOptions.FtrSelectionDynamicFeature:
		case CallBackOptions.FtrSelectionGenericStatic:
		case CallBackOptions.FtrSelectionBucketedStatic:
		case CallBackOptions.FtrSelectionFromBaseModel:
			return true;
		default:
			return false;
		}
	}

	public EditRankingModel()
	{
		_allQuerySets = new Dictionary<int, string>();
		_allQuerySetsQueryCounts = new Dictionary<int, int>();
		_staticFeaturesBeingTuned = new List<StaticFeature>();
		_dynamicFeaturesBeingTuned = new List<DynamicFeature>();
		_sourceIDs = new Dictionary<Guid, string>();
		_modelMetrics = new Dictionary<int, double>();
		_draftMetrics = new Dictionary<int, double>();
		_baselineMetrics = new Dictionary<int, double>();
		_judgementCoverage = new Dictionary<int, double>();
		_staticFeaturesBeingExtracted = new List<StaticFeature>();
		_dynamicFeaturesBeingExtracted = new List<DynamicFeature>();
	}

	private void UpdateRankingModelName()
	{
		string text = RankerTuningUtils.EscapeStringForSql(txtboxModelName.Text);
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _draftRankingModelId);
			if (rankingModel != null)
			{
				rankingModel.rankingManager = _remoteRanking;
				rankingModel.Name = text;
				_remoteRanking.UpdateRankingModel(rankingModel);
			}
		}
		catch
		{
			new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unable to update name for model {0}.", new object[1] { text }));
		}
	}

	private void SaveAlteredRankingModel()
	{
		string text = RankerTuningUtils.EscapeStringForSql(txtboxModelName.Text);
		List<Microsoft.Office.Server.Search.Administration.RankingModel> allRankingModels = _remoteRankingTuner.GetAllRankingModels(includeDrafts: false);
		foreach (Microsoft.Office.Server.Search.Administration.RankingModel item in allRankingModels)
		{
			if (!(item.ID == _rankingModelId) && !(item.ID == _draftRankingModelId))
			{
				item.rankingManager = _remoteRanking;
				string text2 = item.ID.ToString();
				string text3 = ((item.Name == null) ? text2 : item.Name);
				if (text3 == text)
				{
					throw new DuplicateNameException(string.Format(CultureInfo.InvariantCulture, "Model with name {0} already exists.", new object[1] { text }));
				}
			}
		}
		if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
		{
			SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
		}
		int num = _remoteRankingTuner.SaveTuningModel(_rankingModelId, _draftRankingModelId, text, RankerTuningConstants.RestrictToLinearModels);
		if (num == -2)
		{
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Model with name {0} already exists.", new object[1] { text }));
		}
		else if (num < 0)
		{
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Unable to save model {0}.", new object[1] { text }));
		}
		else
		{
			_seedModelChanged = true;
		}
	}

	private void DisplayError(string message)
	{
		pageLevelError.ErrorText = message;
	}

	protected void UpdateQuerySetDictionary()
	{
		string arg = string.Empty;
		List<QuerySet> list = new List<QuerySet>();
		try
		{
			list = _remoteRankingTuner.GetAllQuerySets(_rankingModelId);
		}
		catch (Exception ex)
		{
			arg = $"{arg}\n{ex.Message}";
		}
		_allQuerySets = new Dictionary<int, string>();
		_allQuerySetsQueryCounts = new Dictionary<int, int>();
		for (int i = 0; i < list.Count; i++)
		{
			List<TuningQuery> list2 = new List<TuningQuery>();
			try
			{
				list2 = _remoteRankingTuner.GetQueriesInQuerySet(list[i].QuerySetId);
			}
			catch (Exception ex2)
			{
				arg = $"{arg}\n{ex2.Message}";
			}
			_allQuerySets.Add(list[i].QuerySetId, list[i].Name);
			_allQuerySetsQueryCounts.Add(list[i].QuerySetId, list2.Count);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Header.Title = "Edit ranking model";
		_rankingModelId = Guid.Empty;
		if (!Guid.TryParse(base.Request.QueryString["modelID"], out _rankingModelId))
		{
			throw new InvalidDataException();
		}
		_draftRankingModelId = Guid.Empty;
		if (!Guid.TryParse(base.Request.QueryString["draftModelId"], out _draftRankingModelId))
		{
			throw new InvalidDataException();
		}
		_seedModelChanged = false;
		if (base.Request.QueryString["doExtraction"] == null || !bool.TryParse(base.Request.QueryString["doExtraction"], out _judgementsCouldHaveChanged))
		{
			_judgementsCouldHaveChanged = true;
		}
		if (base.Request.QueryString["showRollback"] == null || !bool.TryParse(base.Request.QueryString["showRollback"], out _showRollback))
		{
			_showRollback = false;
		}
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		try
		{
			_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
			_remoteRanking = new RemoteRanking(_searchAppProxy, _searchObjectOwner, RankingFilter.Administration);
		}
		catch
		{
			_initialised = false;
			return;
		}
		_initialised = true;
		PopulateListOfSources();
		BaselineDataProvider.EnableQueryRules = false;
		PrototypeDataProvider.EnableQueryRules = false;
		BaselineDataProvider.TrimDuplicates = false;
		PrototypeDataProvider.TrimDuplicates = false;
		labelDerivedModelName.Text = "Based on ranking model:";
		labelModelName.Text = "Name of custom ranking model: *";
		labelAppliesToFederatedSource.Text = "Test queries against this result source:";
		ddlSourceName.SelectedIndexChanged += ddlSourceName_SelectedIndexChanged;
		ddlModelType.SelectedIndexChanged += ddlModelType_SelectedIndexChanged;
		ddlModelType.ToolTip = "Choose the baseline ranking model for comparison";
		labelCurrentModel.Text = "Results with current model";
		hyperlinkAddQuerySet.Text = "Add judgment set";
		hyperlinkAddQuerySet.Click += hyperlinkAddQuerySet_Click;
		buttonEvaluateQuerySets.Text = "Save weights";
		buttonEvaluateQuerySets.Click += buttonEvaluateQuerySets_Click;
		labelTuningMessage.Text = "This model includes the rank features and weights of the ranking model it’s based on. You can customize the model by adding managed properties as additional ranking features, or you can add a feature from the base model and change the weight of that feature";
		((GridView)(object)gridFeaturesToTune).EmptyDataText = "You have not added any features to customize";
		hyperlinkAddFeatures.Text = "Add features to customize";
		hyperlinkAddFeatures.NavigateUrl = $"AddFeature.aspx?modelId={_rankingModelId}";
		hyperlinkAddFeatures.Attributes.Add("onclick", "javascript:AddFeature();return false;");
		hyperlinkAddQueryToQuerySet.Text = "Add this query to a judgment set";
		hyperlinkAddQueryToQuerySet.NavigateUrl = $"AddQueryToSet.aspx?modelId={_rankingModelId}";
		hyperlinkAddQueryToQuerySet.Attributes.Add("onclick", "javascript:AddQuery();return false;");
		((Button)(object)buttonSaveRankingModel).Text = "Save";
		((Button)(object)buttonCancelRankingModel).Text = "Cancel";
		buttonCancelRankingModel.ConfirmationMessage = "Please confirm discarding any changes you made to the ranking model";
		buttonAutoTune.Text = "Autotune weights";
		ResultsBaseline.ShowPaging = true;
		ResultsBaseline.ShowSortOptions = false;
		ResultsBaseline.ShowBestBets = false;
		ResultsBaseline.ShowDefinitions = false;
		ResultsBaseline.ShowDidYouMean = false;
		ResultsBaseline.ShowAdvancedLink = false;
		ResultsBaseline.ShowPreferencesLink = false;
		ResultsBaseline.ShowLanguageOptions = false;
		ResultsPrototype.ShowPaging = true;
		ResultsPrototype.ShowSortOptions = false;
		ResultsPrototype.ShowBestBets = false;
		ResultsPrototype.ShowDefinitions = false;
		ResultsPrototype.ShowDidYouMean = false;
		ResultsPrototype.ShowAdvancedLink = false;
		ResultsPrototype.ShowPreferencesLink = false;
		ResultsPrototype.ShowLanguageOptions = false;
		((Control)(object)pageLevelError).Visible = false;
		buttonCallBack.Attributes.Add("style", "display:none");
		buttonCallBack.Click += buttonCallBack_Click;
		buttonAutoTune.Click += buttonAutoTune_Click;
		((Button)(object)buttonSaveRankingModel).Click += buttonSave_Click;
		((Button)(object)buttonCancelRankingModel).Click += buttonCancel_Click;
		labelJudgeQueriesMsg.Text = "1. Judge queries";
		labelJudgeQueriesMsg.Font.Bold = true;
		labelJudgeQueriesMsg.Font.Size = 10;
		labelAddTuneFeaturesMsg.Text = "2. Add and tune features";
		labelAddTuneFeaturesMsg.Font.Bold = true;
		labelAddTuneFeaturesMsg.Font.Size = 10;
		chkbxActiveTab.Attributes.Add("style", "display:none");
		Page.ClientScript.RegisterHiddenField("DialogResult", Page.Request.Form["DialogResult"]);
	}

	private void OnModelNameChange()
	{
		UpdateRankingModelName();
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			_modelDetails.Name = RankerTuningUtils.EscapeStringForSql(txtboxModelName.Text);
			_rankingModelName = txtboxModelName.Text;
			_remoteRankingTuner.SetTunableModelDetails(_modelDetails);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private string GenerateAQuerySetName()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
		{
			if (!hashSet.Contains(allQuerySet.Value))
			{
				hashSet.Add(allQuerySet.Value);
			}
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0} - JudgmentSet", new object[1] { _modelDetails.Name });
		string text2 = text;
		int num = 1;
		while (hashSet.Contains(text2))
		{
			text2 = text + num;
			num++;
		}
		return text2;
	}

	private int CreateQuerySet()
	{
		string text = GenerateAQuerySetName();
		int num = -1;
		try
		{
			num = _remoteRankingTuner.CreateOrUpdateQuerySet(num, text, _rankingModelId);
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		switch (num)
		{
		case -2601:
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Query set with name {0} already exists.", new object[1] { text }));
			break;
		case -1:
			DisplayError(string.Format(CultureInfo.InvariantCulture, "Unable add query set {0}", new object[1] { text }));
			break;
		}
		return num;
	}

	private void hyperlinkAddQuerySet_Click(object sender, EventArgs e)
	{
		if (string.Compare(_rankingModelName, txtboxModelName.Text) != 0)
		{
			OnModelNameChange();
		}
		ExtractionPreRequisites();
		int num = CreateQuerySet();
		if (num != -1)
		{
			string text = $"QuerySetManagement.aspx?modelId={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}&querySetId={num}";
			SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private void ExtractionPreRequisites()
	{
		List<StaticFeature> list = new List<StaticFeature>();
		List<DynamicFeature> list2 = new List<DynamicFeature>();
		List<StaticFeature> list3 = new List<StaticFeature>();
		List<DynamicFeature> list4 = new List<DynamicFeature>();
		try
		{
			list = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
			list2 = _remoteRankingTuner.TunableDynamicFeaturesInDB(includeExotic: false);
			list3 = _remoteRankingTuner.TunableStaticFeaturesInModel(_rankingModelId, RankerTuningConstants.RestrictToLinearModels);
			list4 = _remoteRankingTuner.TunableDynamicFeaturesInModel(_rankingModelId, RankerTuningConstants.RestrictToLinearModels);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		if (list.Count == 0 && list2.Count == 0)
		{
			DisplayError("No ranking features found");
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (StaticFeature item in list)
		{
			hashSet.Add(item.FeatureName);
		}
		foreach (StaticFeature item2 in list3)
		{
			if (!hashSet.Contains(item2.FeatureName))
			{
				list.Add(item2);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		List<DynamicFeature> list5 = new List<DynamicFeature>();
		foreach (DynamicFeature item3 in list2)
		{
			if (item3.FeatureType == TunableFeatureTypes.BM25FStream || item3.RanklogProximityType == "exact_discounted")
			{
				list5.Add(item3);
				hashSet2.Add(item3.FeatureName);
			}
		}
		foreach (DynamicFeature item4 in list4)
		{
			if (!hashSet2.Contains(item4.FeatureName))
			{
				list5.Add(item4);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].FeatureWeights = new List<List<double>>();
			int num = 0;
			if (list[i].FeatureType == TunableFeatureTypes.GenericStatic)
			{
				num = 1;
			}
			else if (StaticFeature.IsCategoricalStaticFeature(list[i]))
			{
				num = list[i].PermissibleValues.Count;
			}
			for (int j = 0; j < num; j++)
			{
				list[i].FeatureWeights.Add(new List<double> { double.Epsilon });
			}
		}
		for (int k = 0; k < list5.Count; k++)
		{
			list5[k].FeatureWeights = new List<double> { double.Epsilon };
		}
		try
		{
			if (_remoteRankingTuner.CreateModel(RankerTuningConstants.ExtractionModelGuid, _sourceId, RankerTuningConstants.ExtractionModelGuid.ToString(), RankerTuningConstants.ExtractionModelGuid.ToString(), list, list5, new List<double> { double.Epsilon }, new List<double> { 0.0 }, double.Epsilon) == 0)
			{
				Features features = _remoteRankingTuner.SetupRequiredTuningFeatures(list, list2);
				_remoteRankingTuner.SetupRequiredTuningFields(list2);
				if (features.Count == 0)
				{
					DisplayError("Unexpected error");
					return;
				}
				_staticFeaturesBeingExtracted = list;
				_dynamicFeaturesBeingExtracted = list5;
			}
			else
			{
				DisplayError("Unexpected error");
			}
		}
		catch (Exception ex2)
		{
			DisplayError(ex2.Message);
		}
	}

	private void UpdateFeatureInfo()
	{
		List<StaticFeature> list = new List<StaticFeature>();
		List<DynamicFeature> list2 = new List<DynamicFeature>();
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			list = _remoteRankingTuner.TunableStaticFeaturesInModel(_draftRankingModelId, RankerTuningConstants.RestrictToLinearModels);
			list2 = _remoteRankingTuner.TunableDynamicFeaturesInModel(_draftRankingModelId, RankerTuningConstants.RestrictToLinearModels);
		}
		catch (Exception ex)
		{
			list = new List<StaticFeature>();
			list2 = new List<DynamicFeature>();
			DisplayError(ex.Message);
		}
		_staticFeaturesBeingTuned = new List<StaticFeature>();
		_dynamicFeaturesBeingTuned = new List<DynamicFeature>();
		for (int i = 0; i < _modelDetails.StaticFeaturesToTune.Length; i++)
		{
			foreach (StaticFeature item in list)
			{
				if (item.FeatureType == TunableFeatureTypes.GenericStatic && item.FeatureName == _modelDetails.StaticFeaturesToTune[i])
				{
					_staticFeaturesBeingTuned.Add(item);
					break;
				}
				if (!StaticFeature.IsCategoricalStaticFeature(item))
				{
					continue;
				}
				for (int j = 0; j < item.PermissibleValues.Count; j++)
				{
					int b = item.PermissibleValues[j];
					if (!(item.BucketFeatureName(b) == _modelDetails.StaticFeaturesToTune[i]))
					{
						continue;
					}
					int num = -1;
					for (int k = 0; k < _staticFeaturesBeingTuned.Count; k++)
					{
						if (_staticFeaturesBeingTuned[k].PID == item.PID && _staticFeaturesBeingTuned[k].FeatureType == item.FeatureType)
						{
							num = k;
							break;
						}
					}
					if (num == -1)
					{
						_staticFeaturesBeingTuned.Add(item);
						num = _staticFeaturesBeingTuned.Count - 1;
					}
					_staticFeaturesBeingTuned[num].ValuesToTuneIndices.Add(j);
					break;
				}
			}
		}
		for (int l = 0; l < _modelDetails.DynamicFeaturesToTune.Length; l++)
		{
			foreach (DynamicFeature item2 in list2)
			{
				if (item2.FeatureName == _modelDetails.DynamicFeaturesToTune[l])
				{
					_dynamicFeaturesBeingTuned.Add(item2);
					break;
				}
			}
		}
		ViewState["StaticFeaturesToTune"] = _staticFeaturesBeingTuned;
		ViewState["DynamicFeaturesToTune"] = _dynamicFeaturesBeingTuned;
	}

	protected void ddlSourceName_SelectedIndexChanged(object sender, EventArgs e)
	{
		_sourceId = _sourceIDs.ElementAt(ddlSourceName.SelectedIndex).Key;
		_modelDetails.SourceId = _sourceId;
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			if (_remoteRankingTuner.SetTunableModelDetails(_modelDetails) != 0)
			{
				DisplayError("Unexpected error");
			}
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private void PopulateListOfSources()
	{
		FederationManager federationManager = new FederationManager(_searchAppProxy);
		SearchObjectFilter filter = new SearchObjectFilter(SearchObjectLevel.SPWeb);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Source item in federationManager.ListSources(filter, includeInactive: false))
		{
			string name = item.Name;
			if (!hashSet.Contains(name))
			{
				_sourceIDs.Add(item.Id, name);
				hashSet.Add(name);
			}
		}
		ddlSourceName.Width = Unit.Point(200);
	}

	private void SetSourceNameChoice()
	{
		int num = -1;
		int num2 = -1;
		Guid guid = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
		int num3 = 0;
		foreach (KeyValuePair<Guid, string> sourceID in _sourceIDs)
		{
			if (_sourceId != Guid.Empty && _sourceId == sourceID.Key)
			{
				num = num3;
				break;
			}
			if (sourceID.Key == guid)
			{
				num2 = num3;
			}
			num3++;
		}
		if (_sourceId != Guid.Empty && num != -1)
		{
			ddlSourceName.SelectedIndex = num;
		}
		else if (num2 != -1)
		{
			ddlSourceName.SelectedIndex = num2;
			_sourceId = guid;
		}
		else
		{
			ddlSourceName.SelectedIndex = 0;
		}
		_modelDetails.SourceId = _sourceId;
		try
		{
			if (_remoteRankingTuner.SetTunableModelDetails(_modelDetails) != 0)
			{
				DisplayError("Unexpected error");
			}
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private void GetModelNames()
	{
		_rankingModelName = null;
		_seedModelName = null;
		try
		{
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = _remoteRankingTuner.GetAllRankingModels(includeDrafts: false).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _rankingModelId);
			if (rankingModel != null)
			{
				rankingModel.rankingManager = _remoteRanking;
				_rankingModelName = RankerTuningUtils.UnEscapeStringFromSql(rankingModel.Name);
				RemoteRanking remoteRanking = new RemoteRanking(_searchAppProxy, RankerTuningUtils.SearchObjectOwner, RankingFilter.Query);
				Microsoft.Office.Server.Search.Administration.RankingModel rankingModel2 = remoteRanking.GetRankingModels().Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _modelDetails.BaseModelId);
				_seedModelName = rankingModel2.Name;
			}
		}
		catch
		{
			DisplayError("Unexpected error");
			return;
		}
		if (string.IsNullOrEmpty(_rankingModelName) || string.IsNullOrEmpty(_seedModelName))
		{
			DisplayError("Model being edited not found");
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!_initialised)
		{
			DisplayError("Unexpected error");
			return;
		}
		RegisterScripts();
		try
		{
			_modelDetails = _remoteRankingTuner.GetTunableModelDetails(_draftRankingModelId);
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
		_sourceId = _modelDetails.SourceId;
		GetModelNames();
		_rankingModelName = RankerTuningUtils.UnEscapeStringFromSql(_modelDetails.Name);
		labelSeedModelName.Text = _seedModelName;
		txtboxModelName.Width = Unit.Point(200);
		labelSeedModelName.Width = Unit.Point(200);
		UpdateQuerySetDictionary();
		ReadMetricInfoFromDB();
		UpdateViewStateFromMemory();
		UpdateFeatureInfo();
		MakeAutoTuneEnableDecision();
		BindQuerySetsToGrid();
		if (!base.IsPostBack)
		{
			txtboxModelName.Text = _rankingModelName;
			ddlModelType.Items.Add(new ListItem("Results with base model"));
			ddlModelType.Items.Add(new ListItem("Results with saved model"));
			ddlModelType.SelectedIndex = 0;
			BaselineDataProvider.FallbackRankingModelID = _modelDetails.BaseModelId.ToString();
			PrototypeDataProvider.FallbackRankingModelID = _draftRankingModelId.ToString();
			ddlSourceName.Items.Clear();
			int num = 0;
			foreach (KeyValuePair<Guid, string> sourceID in _sourceIDs)
			{
				ddlSourceName.Items.Add(new ListItem(sourceID.Value, num.ToString()));
				num++;
			}
			SetSourceNameChoice();
			BindFeaturesToTuneToGrid();
			chkbxActiveTab.Checked = true;
		}
		else
		{
			if (ddlModelType.SelectedIndex == 0)
			{
				BaselineDataProvider.FallbackRankingModelID = _modelDetails.BaseModelId.ToString();
			}
			else
			{
				BaselineDataProvider.FallbackRankingModelID = _rankingModelId.ToString();
			}
			PrototypeDataProvider.FallbackRankingModelID = _draftRankingModelId.ToString();
		}
		if (_sourceId != Guid.Empty)
		{
			BaselineDataProvider.SourceID = _sourceId.ToString();
			PrototypeDataProvider.SourceID = _sourceId.ToString();
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__TabChoice__", "MakeTabChoice();");
		if (_showRollback)
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "__AutoTuneRollback__", "alert('Auto-tuning couldn’t find better weights than the ones you already have');");
			_showRollback = false;
		}
	}

	private void MakeAutoTuneEnableDecision()
	{
		if (((List<StaticFeature>)ViewState["StaticFeaturesToTune"]).Count + ((List<DynamicFeature>)ViewState["DynamicFeaturesToTune"]).Count == 0)
		{
			buttonAutoTune.Enabled = false;
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
		{
			if (allQuerySet.Value == RankerTuningConstants.ClicksOnHeadQueriesSetName)
			{
				continue;
			}
			List<TuningQuery> queriesInQuerySet = _remoteRankingTuner.GetQueriesInQuerySet(allQuerySet.Key);
			foreach (TuningQuery item in queriesInQuerySet)
			{
				item.Documents = _remoteRankingTuner.GetJudgementsForTuningQuery(item.QueryId);
				int num2 = 0;
				foreach (JudgedDocument document in item.Documents)
				{
					if (document.IsJudged)
					{
						num2++;
					}
				}
				if (num2 >= RankerTuningConstants.MinNumQDocsPerQueryForAutoTune)
				{
					num++;
				}
			}
		}
		if (num < RankerTuningConstants.MinNumQueriesForAutoTune)
		{
			buttonAutoTune.Enabled = false;
			buttonAutoTune.ToolTip = autotuneNotEnabledMsg;
		}
		else
		{
			buttonAutoTune.Enabled = true;
		}
	}

	private void ReadMetricInfoFromDB()
	{
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		try
		{
			_modelMetrics = _remoteRankingTuner.GetAggregateMetricsForModel(_rankingModelId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex2)
		{
			DisplayError(ex2.Message);
		}
		try
		{
			_draftMetrics = _remoteRankingTuner.GetAggregateMetricsForModel(_draftRankingModelId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex3)
		{
			DisplayError(ex3.Message);
		}
		try
		{
			_baselineMetrics = _remoteRankingTuner.GetAggregateMetricsForModel(_modelDetails.BaseModelId, DisplayMetrics.DCGAt5);
		}
		catch (FaultException<ExceptionDetail> ex4)
		{
			DisplayError(ex4.Message);
		}
		try
		{
			_judgementCoverage = _remoteRankingTuner.GetAggregateMetricsForModel(_draftRankingModelId, DisplayMetrics.JudgementCoverage);
		}
		catch (FaultException<ExceptionDetail> ex5)
		{
			DisplayError(ex5.Message);
		}
		try
		{
			int count = _draftMetrics.Count;
			int count2 = _modelMetrics.Count;
			if (_modelDetails.LastSavedModelId == _rankingModelId && count != count2)
			{
				Dictionary<int, double> aggregateMetricsForModel = _remoteRankingTuner.GetAggregateMetricsForModel(_rankingModelId, DisplayMetrics.JudgementCoverage);
				foreach (KeyValuePair<int, double> item in aggregateMetricsForModel)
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
		catch (FaultException<ExceptionDetail> ex6)
		{
			DisplayError(ex6.Message);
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

	private void UpdateQuerySetMeasures(int querySetId)
	{
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		if (!_allQuerySets.ContainsKey(querySetId) || !_allQuerySetsQueryCounts.ContainsKey(querySetId))
		{
			return;
		}
		List<TuningQuery> list = new List<TuningQuery>();
		try
		{
			list = _remoteRankingTuner.GetQueriesInQuerySet(querySetId);
		}
		catch (Exception ex2)
		{
			DisplayError(ex2.Message);
		}
		_allQuerySetsQueryCounts[querySetId] = list.Count;
		List<Guid> list2 = new List<Guid>();
		list2.Add(_draftRankingModelId);
		list2.Add(_rankingModelId);
		list2.Add(_modelDetails.BaseModelId);
		List<Guid> modelsOfInterest = list2;
		TuningEvaluationHelper tuningEvaluationHelper = new TuningEvaluationHelper(_searchAppProxy, _searchObjectOwner, _sourceId, modelsOfInterest);
		double judgementCoverage = 0.0;
		try
		{
			tuningEvaluationHelper.ConductEvaluationRun(querySetId, DisplayMetrics.DCGAt5, 10, out judgementCoverage);
		}
		catch (Exception ex3)
		{
			DisplayError(ex3.Message);
		}
	}

	private void RunEvaluationAndUpdateDisplay()
	{
		foreach (int key in _allQuerySets.Keys)
		{
			UpdateQuerySetMeasures(key);
		}
		ReadMetricInfoFromDB();
		UpdateViewStateFromMemory();
		BindQuerySetsToGrid();
	}

	protected void buttonEvaluateQuerySets_Click(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0036: Expected O, but got Unknown
		SPLongOperation val = null;
		int scriptTimeout = Page.Server.ScriptTimeout;
		Page.Server.ScriptTimeout *= 10;
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			val = val2;
			SPLongOperation val3 = val2;
			try
			{
				val.LeadingHTML = "Saving the weights and running evaluation on all judgment sets associated with this model";
				val.Begin();
				SaveDisplayedWeightsIntoModel();
				List<double> list = (from pair in _judgementCoverage
					where pair.Value > 0.0
					select pair.Value).ToList();
				if (list.Count > 0)
				{
					Thread.Sleep(60000);
					RunEvaluationAndUpdateDisplay();
				}
				string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={txtboxModelName.Text}&seedModelName={_seedModelName}";
				val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex2)
		{
			val.Dispose();
			SPUtility.TransferToErrorPage(ex2.Message);
		}
		finally
		{
			Page.Server.ScriptTimeout = scriptTimeout;
		}
	}

	private void RegisterScripts()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode("Please confirm deletion of the judgment set");
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode("Please confirm deletion of the feature");
		string postBackEventReference = base.ClientScript.GetPostBackEventReference(this, "%1");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n            <script type='text/javascript'>  \r\n    function AddQuery()\r\n    {\r\n        var queryString = '';\r\n        var queryGroups = Srch.ScriptApplicationManager.get_current().queryGroups;\r\n        for (var queryGroup in queryGroups) {\r\n            var de = { key: queryGroup, value: queryGroups[queryGroup] };\r\n            if (!Srch.U.n(de)) \r\n            {\r\n                var qg = de.value;\r\n                if (!Srch.U.n(qg) && !Srch.U.n(qg.dataProvider)) \r\n                {\r\n                    queryString = qg.dataProvider.get_currentQueryState().k;\r\n                    if (!Srch.U.n(queryString)) \r\n                    {\r\n                        if (!queryString.length) \r\n                        {\r\n                            queryString = qg.dataProvider.get_queryTemplate();\r\n                            break;\r\n                        }\r\n                    }\r\n                }\r\n            }\r\n        }\r\n        \r\n        var varParams = new Object();\r\n        var url = 'AddQueryToSet.aspx?modelId=" + SPHttpUtility.UrlKeyValueEncode(_rankingModelId.ToString()) + "&userQuery='+queryString\r\n        var _width='500';\r\n        var _height='250';\r\n        var _scrollbars='yes';\r\n        var dialogOptions = {width:_width, height:_height, scrollbars:_scrollbars};\r\n        SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(url, dialogOptions, AddQueryCallback, null); });\r\n    }\r\n    function AddQueryCallback(dialogResult, returnValue)\r\n    {         \r\n        if (dialogResult != -1) // Otherwise Cancel was clicked in the dialog\r\n        {\r\n            var hiddenFormField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("DialogResult") + "');\r\n            hiddenFormField.value = '-1;'+returnValue[0]+';'+returnValue[1]+';'+returnValue[2]+';';              \r\n            var button = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(buttonCallBack.ClientID) + "');\r\n            button.click();\r\n        }\r\n    }\r\n    function AddFeature()\r\n    {\r\n        var varParams = new Object();\r\n        var url = 'AddFeature.aspx?modelId=" + SPHttpUtility.UrlKeyValueEncode(_rankingModelId.ToString()) + "'\r\n        var _width='600';\r\n        var _height='750';\r\n        var _scrollbars='yes';\r\n        var dialogOptions = {width:_width, height:_height, scrollbars:_scrollbars};\r\n        SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(url, dialogOptions, AddFeatureCallback, null); });\r\n    }\r\n    function AddFeatureCallback(dialogResult, returnValue)\r\n    {         \r\n        if (dialogResult == 1) // Otherwise Cancel was clicked in the dialog\r\n        {\r\n            var hiddenFormField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("DialogResult") + "');\r\n            hiddenFormField.value = returnValue[0]+';'+returnValue[1]+';'+returnValue[2]+';'+returnValue[3]+';'+returnValue[4];              \r\n            var button = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(buttonCallBack.ClientID) + "');\r\n            button.click();\r\n        }\r\n    }\r\n    function ConfirmFeatureDelete(params, featureType)\r\n    {\r\n        var msg = '" + text2 + "'        \r\n\r\n        if(confirm(msg))\r\n        {\r\n            " + postBackEventReference.Replace("'%1'", "params") + ";\r\n        }\r\n    }\r\n\r\n    function ConfirmDelete(params)\r\n    {\r\n        if(confirm('" + text + "'))\r\n        {\r\n            " + postBackEventReference.Replace("'%1'", "params") + ";\r\n        }\r\n    }\r\n\r\n    function EvaluateQuerySet(params)\r\n    {\r\n        " + postBackEventReference.Replace("'%1'", "params") + ";\r\n    }\r\n\r\n    function IncreaseWeight(btnId) \r\n    {\r\n        var btn = document.getElementById(btnId);\r\n        var val = parseFloat(btn.value) + " + 0.01 + ";\r\n        btn.value = val.toFixed(2);\r\n    }\r\n\r\n    function DecreaseWeight(btnId) \r\n    {\r\n        var btn = document.getElementById(btnId);\r\n        var val = parseFloat(btn.value) - " + 0.01 + ";\r\n        btn.value = val.toFixed(2);\r\n    }\r\n    function SelectAutoTune() \r\n    {\r\n        var atdiv = document.getElementById('AutoTuneTab');\r\n        atdiv.style.display = 'block';\r\n\r\n        var mtdiv = document.getElementById('ManualTuneTab');\r\n        mtdiv.style.display = 'none';\r\n\r\n        var atcell = document.getElementById('AutoTuneTabOption');\r\n        atcell.style.borderBottomColor = 'white';\r\n\r\n        var mtcell = document.getElementById('ManualTuneTabOption');\r\n        mtcell.style.borderBottomColor = 'black';\r\n\r\n        var activeTab = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxActiveTab.ClientID));
		stringBuilder.Append("');\r\n        activeTab.checked = true;    \r\n\r\n        var ftrsGrid = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)gridFeaturesToTune).ClientID));
		stringBuilder.Append("');\r\n        var inputsInGrid = ftrsGrid.getElementsByTagName('input');\r\n        if (inputsInGrid != null)\r\n        {\r\n            for (var i = 0; i < inputsInGrid.length; i++) \r\n            {\r\n                if (inputsInGrid[i].type == 'text')\r\n                {\r\n                    inputsInGrid[i].readOnly = true;\r\n                }\r\n                else if (inputsInGrid[i].type == 'image')\r\n                {\r\n                    inputsInGrid[i].style.display = 'none';\r\n                }\r\n            }\r\n        }        \r\n    }\r\n    function SelectManualTune() \r\n    {\r\n        var atdiv = document.getElementById('AutoTuneTab');\r\n        atdiv.style.display = 'none';\r\n\r\n        var mtdiv = document.getElementById('ManualTuneTab');\r\n        mtdiv.style.display = 'block';\r\n\r\n        var atcell = document.getElementById('AutoTuneTabOption');\r\n        atcell.style.borderBottomColor = 'black';\r\n\r\n        var mtcell = document.getElementById('ManualTuneTabOption');\r\n        mtcell.style.borderBottomColor = 'white';\r\n\r\n        var activeTab = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxActiveTab.ClientID));
		stringBuilder.Append("');\r\n        activeTab.checked = false; \r\n\r\n        var ftrsGrid = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)gridFeaturesToTune).ClientID));
		stringBuilder.Append("');\r\n        var inputsInGrid = ftrsGrid.getElementsByTagName('input');\r\n        if (inputsInGrid != null)\r\n        {\r\n            for (var i = 0; i < inputsInGrid.length; i++) \r\n            {\r\n                if (inputsInGrid[i].type == 'text')\r\n                {\r\n                    inputsInGrid[i].readOnly = false;\r\n                }\r\n                else if (inputsInGrid[i].type == 'image')\r\n                {\r\n                    inputsInGrid[i].style.display = 'inline';\r\n                }\r\n            }\r\n        }            \r\n    }   \r\n    function MakeTabChoice() \r\n    {\r\n        var activeTab = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxActiveTab.ClientID));
		stringBuilder.Append("');\r\n        if (activeTab.checked)\r\n        {\r\n            SelectAutoTune();\r\n        }\r\n        else\r\n        {\r\n            SelectManualTune();\r\n        }\r\n    }\r\n");
		ScriptLink.RegisterScriptAfterUI(Page, "sp.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "sp.search.js", false);
		stringBuilder.Append(RankerTuningUtils.GetRankingUtilityScript());
		stringBuilder.Append("</script>");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__EditRankingModel__", stringBuilder.ToString());
	}

	private void AddAdhocQueryToSet(string isExistingQSetBool, string qSetName, string userQuery)
	{
		if (isExistingQSetBool != "0" && isExistingQSetBool != "1")
		{
			DisplayError("Invalid option returned");
		}
		else
		{
			if (string.IsNullOrEmpty(userQuery))
			{
				return;
			}
			int num = -1;
			int num2 = -1;
			if (isExistingQSetBool == "0")
			{
				try
				{
					num2 = _remoteRankingTuner.CreateOrUpdateQuerySet(-1, qSetName, _rankingModelId);
				}
				catch (Exception ex)
				{
					DisplayError(ex.Message);
				}
				if (num2 == -2601)
				{
					DisplayError(string.Format(CultureInfo.InvariantCulture, "Query set with name {0} already exists.", new object[1] { qSetName }));
				}
				else if (num2 < 0)
				{
					DisplayError("Unexpected error");
				}
				else
				{
					try
					{
						num = _remoteRankingTuner.AddQueryToQuerySet(num2, userQuery);
					}
					catch (Exception ex2)
					{
						DisplayError(ex2.Message);
					}
					if (num < 0)
					{
						DisplayError("Unexpected error");
					}
				}
			}
			else if (isExistingQSetBool == "1")
			{
				foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
				{
					if (!(allQuerySet.Value == qSetName))
					{
						continue;
					}
					num2 = allQuerySet.Key;
					bool flag = true;
					List<TuningQuery> queriesInQuerySet = _remoteRankingTuner.GetQueriesInQuerySet(num2);
					foreach (TuningQuery item in queriesInQuerySet)
					{
						if (item.UserQuery == userQuery)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						try
						{
							num = _remoteRankingTuner.AddQueryToQuerySet(num2, userQuery);
						}
						catch (Exception ex3)
						{
							DisplayError(ex3.Message);
						}
						if (num < 0)
						{
							DisplayError("Unexpected error");
						}
					}
				}
			}
			if (num != -1)
			{
				AddContextForTuningQuery(num);
			}
			UpdateQuerySetDictionary();
			RunEvaluationAndUpdateDisplay();
		}
	}

	private void AddContextForTuningQuery(int queryID)
	{
		try
		{
			int currentLanguage = RankerTuningUtils.GetCurrentLanguage(ScriptApplicationManager.GetCurrent(this));
			if (currentLanguage != -1)
			{
				_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(queryID, RankerTuningConstants.LanguageIdQueryContextKey, currentLanguage.ToString());
			}
			string currentUser = RankerTuningUtils.GetCurrentUser(Context);
			if (currentUser != null)
			{
				_remoteRankingTuner.AddContextValueFromKeyForTuningQuery(queryID, RankerTuningConstants.UserIdQueryContextKey, currentUser);
			}
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private void ExtractFeatureVectors(TuningQuery tuningQuery)
	{
		List<JudgedDocument> list = null;
		try
		{
			list = _remoteRankingTuner.GetJudgementsForTuningQuery(tuningQuery.QueryId);
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
		if (list == null)
		{
			return;
		}
		RemoteKeywordQueryHelper remoteKeywordQueryHelper = new RemoteKeywordQueryHelper(_searchAppProxy, _searchObjectOwner);
		foreach (JudgedDocument item in list)
		{
			if (!item.IsJudged)
			{
				continue;
			}
			string rankLog = remoteKeywordQueryHelper.GetRankLog(tuningQuery, item.Url, RankerTuningConstants.ExtractionModelGuid, _sourceId);
			if (!string.IsNullOrEmpty(rankLog))
			{
				try
				{
					_remoteRankingTuner.LogFeatureVectorForQDoc(tuningQuery.QueryId, item.DocId, rankLog, _staticFeaturesBeingExtracted, _dynamicFeaturesBeingExtracted);
				}
				catch
				{
				}
			}
		}
	}

	private CallBackOptions DialogOption(string valReturnedByDialog)
	{
		int result = int.MinValue;
		if (!int.TryParse(valReturnedByDialog, out result))
		{
			DisplayError("Invalid option returned");
			return CallBackOptions.InvalidOption;
		}
		CallBackOptions callBackOptions = (CallBackOptions)result;
		if (!IsValidCallBackOption(callBackOptions))
		{
			DisplayError("Invalid option returned");
			return CallBackOptions.InvalidOption;
		}
		return callBackOptions;
	}

	private void ChosenPropertyNameToFeature(string chosenPropertyName, List<StaticFeature> staticFeaturesList, List<DynamicFeature> dynamicFeaturesList, out StaticFeature chosenSF, out DynamicFeature chosenDF)
	{
		chosenSF = null;
		chosenDF = null;
		foreach (StaticFeature staticFeatures in staticFeaturesList)
		{
			if (string.Compare(staticFeatures.ManagedPropertyName, chosenPropertyName, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				chosenSF = staticFeatures;
				return;
			}
		}
		foreach (DynamicFeature dynamicFeatures in dynamicFeaturesList)
		{
			if (dynamicFeatures.FeatureType == TunableFeatureTypes.BM25FStream && string.Compare(dynamicFeatures.ManagedPropertyName, chosenPropertyName, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				chosenDF = dynamicFeatures;
				return;
			}
		}
		foreach (DynamicFeature dynamicFeatures2 in dynamicFeaturesList)
		{
			if (dynamicFeatures2.FeatureType == TunableFeatureTypes.Proximity && string.Compare(dynamicFeatures2.ManagedPropertyName, chosenPropertyName, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				chosenDF = dynamicFeatures2;
				break;
			}
		}
	}

	private void buttonCallBack_Click(object sender, EventArgs e)
	{
		string[] array = Page.Request.Form["DialogResult"].Split(';');
		CallBackOptions callBackOptions = DialogOption(array[0]);
		if (callBackOptions == CallBackOptions.AdhocQueryAdd)
		{
			AddAdhocQueryToSet(array[1], array[2], array[3]);
		}
		if (array[1] == null || array[1].Length == 0)
		{
			DisplayError("Chosen property does not have a valid name");
			return;
		}
		_staticFeaturesBeingTuned = (List<StaticFeature>)ViewState["StaticFeaturesToTune"];
		_dynamicFeaturesBeingTuned = (List<DynamicFeature>)ViewState["DynamicFeaturesToTune"];
		HashSet<string> hashSet = new HashSet<string>();
		foreach (StaticFeature item in _staticFeaturesBeingTuned)
		{
			if (!hashSet.Contains(item.FeatureName))
			{
				hashSet.Add(item.FeatureName);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (DynamicFeature item2 in _dynamicFeaturesBeingTuned)
		{
			if (!hashSet2.Contains(item2.FeatureName))
			{
				hashSet2.Add(item2.FeatureName);
			}
		}
		List<StaticFeature> staticFeaturesList = new List<StaticFeature>();
		List<DynamicFeature> dynamicFeaturesList = new List<DynamicFeature>();
		bool flag = false;
		double result = 0.0;
		int result2 = 0;
		int result3 = int.MinValue;
		string text = null;
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		List<StaticFeature> list = null;
		List<DynamicFeature> list2 = null;
		try
		{
			list = _remoteRankingTuner.TunableStaticFeaturesInModel(_draftRankingModelId, RankerTuningConstants.RestrictToLinearModels);
			list2 = _remoteRankingTuner.TunableDynamicFeaturesInModel(_draftRankingModelId, RankerTuningConstants.RestrictToLinearModels);
		}
		catch (Exception ex2)
		{
			list = new List<StaticFeature>();
			list2 = new List<DynamicFeature>();
			DisplayError(ex2.Message);
		}
		HashSet<string> hashSet3 = new HashSet<string>();
		foreach (StaticFeature item3 in list)
		{
			if (!hashSet3.Contains(item3.FeatureName))
			{
				hashSet3.Add(item3.FeatureName);
			}
		}
		HashSet<string> hashSet4 = new HashSet<string>();
		foreach (DynamicFeature item4 in list2)
		{
			if (!hashSet4.Contains(item4.FeatureName))
			{
				hashSet4.Add(item4.FeatureName);
			}
		}
		try
		{
			switch (callBackOptions)
			{
			case CallBackOptions.FtrSelectionDynamicFeature:
				dynamicFeaturesList = _remoteRankingTuner.TunableDynamicFeaturesInDB(includeExotic: false);
				flag = array[2] == "true";
				break;
			case CallBackOptions.FtrSelectionGenericStatic:
				staticFeaturesList = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
				if (!double.TryParse(array[2], out result))
				{
					DisplayError("Invalid option returned");
				}
				break;
			case CallBackOptions.FtrSelectionBucketedStatic:
				staticFeaturesList = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
				if (!int.TryParse(array[2], out result2))
				{
					DisplayError("Invalid option returned");
				}
				else if (!int.TryParse(array[3], out result3))
				{
					DisplayError("Invalid option returned");
				}
				else
				{
					text = array[4];
				}
				break;
			case CallBackOptions.FtrSelectionFromBaseModel:
				staticFeaturesList = list;
				dynamicFeaturesList = list2;
				break;
			case CallBackOptions.FtrSelectionSuggested:
				staticFeaturesList = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
				dynamicFeaturesList = _remoteRankingTuner.TunableDynamicFeaturesInDB(includeExotic: false);
				break;
			}
		}
		catch (Exception ex3)
		{
			DisplayError(ex3.Message);
			return;
		}
		RankingModelEditor rankingModelEditor = null;
		try
		{
			rankingModelEditor = new RankingModelEditor(_searchAppProxy, _searchObjectOwner, runningAsProxy: true, _draftRankingModelId, RankerTuningConstants.RestrictToLinearModels, commitToDbByDefault: false);
		}
		catch (KeyNotFoundException ex4)
		{
			DisplayError(string.Format("{0} : {1}", "Model being edited not found", ex4.Message));
			return;
		}
		catch (ModelNotTunableException ex5)
		{
			DisplayError(ex5.Message);
			return;
		}
		catch (NoLinearStageException ex6)
		{
			DisplayError(ex6.Message);
			return;
		}
		catch (Exception ex7)
		{
			DisplayError(string.Format("{0} : {1}", "Unexpected error", ex7.Message));
			return;
		}
		string chosenPropertyName = array[1];
		StaticFeature chosenSF = null;
		DynamicFeature chosenDF = null;
		ChosenPropertyNameToFeature(chosenPropertyName, staticFeaturesList, dynamicFeaturesList, out chosenSF, out chosenDF);
		if (chosenSF != null)
		{
			switch (callBackOptions)
			{
			case CallBackOptions.FtrSelectionSuggested:
			case CallBackOptions.FtrSelectionGenericStatic:
				if (hashSet.Contains(chosenSF.FeatureName))
				{
					break;
				}
				chosenSF.FeatureType = TunableFeatureTypes.GenericStatic;
				chosenSF.DefaultValue = result;
				if (!hashSet3.Contains(chosenSF.FeatureName))
				{
					rankingModelEditor.AddStaticFeatureToModel(chosenSF);
				}
				else
				{
					foreach (StaticFeature item5 in list)
					{
						if (item5.FeatureName == chosenSF.FeatureName)
						{
							chosenSF = item5;
							break;
						}
					}
				}
				_staticFeaturesBeingTuned.Add(chosenSF);
				break;
			case CallBackOptions.FtrSelectionBucketedStatic:
			{
				if (!hashSet.Contains(chosenSF.FeatureName))
				{
					chosenSF.FeatureType = ((chosenSF.PID == RankerTuningConstants.SocialDistancePID) ? TunableFeatureTypes.SocialDistance : TunableFeatureTypes.BucketedStaticFeature);
					List<int> list3 = new List<int>();
					List<string> list4 = new List<string>();
					List<List<double>> list5 = new List<List<double>>();
					List<int> list6 = new List<int>();
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					list3.Add(result2);
					list4.Add(result2.ToString());
					list5.Add(new List<double> { 0.0 });
					dictionary.Add(result2, dictionary.Count);
					if (result3 != result2)
					{
						list3.Add(result3);
						list4.Add((text == null || text.Length == 0) ? result3.ToString() : text);
						list5.Add(new List<double> { double.Epsilon });
						dictionary.Add(result3, dictionary.Count);
						list6.Add(dictionary[result3]);
					}
					if (!hashSet3.Contains(chosenSF.FeatureName))
					{
						chosenSF.PermissibleValues = list3;
						chosenSF.BucketNames = list4;
						chosenSF.DefaultValue = result2;
						chosenSF.ValuesToTuneIndices = list6;
						chosenSF.FeatureWeights = list5;
						rankingModelEditor.AddStaticFeatureToModel(chosenSF);
					}
					else
					{
						foreach (StaticFeature item6 in list)
						{
							if (item6.FeatureType != chosenSF.FeatureType || item6.PID != chosenSF.PID)
							{
								continue;
							}
							bool flag2 = false;
							chosenSF.DefaultValue = item6.DefaultValue;
							chosenSF.PermissibleValues = item6.PermissibleValues;
							chosenSF.BucketNames = item6.BucketNames;
							chosenSF.FeatureWeights = item6.FeatureWeights;
							for (int j = 0; j < list3.Count; j++)
							{
								if (!chosenSF.PermissibleValues.Contains(list3[j]))
								{
									chosenSF.PermissibleValues.Add(list3[j]);
									chosenSF.BucketNames.Add(list4[j]);
									chosenSF.FeatureWeights.Add(list5[j]);
									flag2 = true;
								}
							}
							chosenSF.ValuesToTuneIndices = item6.ValuesToTuneIndices;
							for (int k = 0; k < list6.Count; k++)
							{
								if (!chosenSF.ValuesToTuneIndices.Contains(list6[k]))
								{
									chosenSF.ValuesToTuneIndices.Add(list6[k]);
								}
							}
							if (flag2)
							{
								rankingModelEditor.DeleteCategoricalFeature(item6);
								rankingModelEditor.AddStaticFeatureToModel(chosenSF);
							}
						}
					}
					_staticFeaturesBeingTuned.Add(chosenSF);
					break;
				}
				int l;
				for (l = 0; l < _staticFeaturesBeingTuned.Count; l++)
				{
					if (_staticFeaturesBeingTuned[l].PID != chosenSF.PID)
					{
						continue;
					}
					chosenSF = _staticFeaturesBeingTuned[l];
					rankingModelEditor.ResetStaticFeatureFromBaseModel(_staticFeaturesBeingTuned[l]);
					if (!chosenSF.PermissibleValues.Contains(result3))
					{
						chosenSF.PermissibleValues.Add(result3);
						chosenSF.BucketNames.Add((text == null || text.Length == 0) ? result3.ToString() : text);
						chosenSF.FeatureWeights.Add(new List<double> { double.Epsilon });
						chosenSF.ValuesToTuneIndices.Add(chosenSF.PermissibleValues.Count - 1);
						break;
					}
					for (int m = 0; m < chosenSF.PermissibleValues.Count; m++)
					{
						if (chosenSF.PermissibleValues[m] == result3)
						{
							chosenSF.BucketNames[m] = ((text == null || text.Length == 0) ? result3.ToString() : text);
							chosenSF.ValuesToTuneIndices.Add(m);
						}
					}
					break;
				}
				if (l >= _staticFeaturesBeingTuned.Count)
				{
					break;
				}
				try
				{
					List<StaticFeature> list7 = _remoteRankingTuner.TunableStaticFeaturesInModel(_modelDetails.LastSavedModelId, RankerTuningConstants.RestrictToLinearModels);
					bool flag3 = true;
					foreach (StaticFeature item7 in list7)
					{
						if (item7.PID == chosenSF.PID && StaticFeature.IsCategoricalStaticFeature(item7))
						{
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						rankingModelEditor.AddStaticFeatureToModel(chosenSF);
					}
					_staticFeaturesBeingTuned[l] = chosenSF;
				}
				catch (Exception ex8)
				{
					DisplayError(ex8.Message);
				}
				break;
			}
			case CallBackOptions.FtrSelectionFromBaseModel:
				if (!hashSet3.Contains(chosenSF.FeatureName))
				{
					rankingModelEditor.AddStaticFeatureToModel(chosenSF);
				}
				if (hashSet.Contains(chosenSF.FeatureName))
				{
					break;
				}
				if (StaticFeature.IsCategoricalStaticFeature(chosenSF))
				{
					for (int i = 0; i < chosenSF.PermissibleValues.Count; i++)
					{
						chosenSF.ValuesToTuneIndices.Add(i);
					}
				}
				_staticFeaturesBeingTuned.Add(chosenSF);
				break;
			}
		}
		else
		{
			if (chosenDF == null)
			{
				DisplayError("Chosen property does not correspond to a known ranking feature");
				return;
			}
			switch (callBackOptions)
			{
			case CallBackOptions.FtrSelectionSuggested:
			case CallBackOptions.FtrSelectionDynamicFeature:
			{
				if (hashSet2.Contains(chosenDF.FeatureName))
				{
					break;
				}
				if (!hashSet4.Contains(chosenDF.FeatureName))
				{
					rankingModelEditor.AddStreamToBM25F(chosenDF);
				}
				else
				{
					foreach (DynamicFeature item8 in list2)
					{
						if (item8.FeatureName == chosenDF.FeatureName)
						{
							chosenDF = item8;
							break;
						}
					}
				}
				_dynamicFeaturesBeingTuned.Add(chosenDF);
				DynamicFeature dynamicFeature = new DynamicFeature(chosenDF.PID, chosenDF.ManagedPropertyName, new List<double> { double.Epsilon }, new List<double> { 0.0, 1.0, 1.0, 1.0 }, TunableFeatureTypes.Proximity, Transformation.TransformationTypes.Linear, new List<double> { 1.0, 0.0, 10000.0 });
				if (!flag)
				{
					break;
				}
				if (!hashSet4.Contains(dynamicFeature.FeatureName))
				{
					rankingModelEditor.AddProximityFeatureToModel(dynamicFeature);
				}
				else
				{
					foreach (DynamicFeature item9 in list2)
					{
						if (item9.FeatureName == dynamicFeature.FeatureName)
						{
							dynamicFeature = item9;
							break;
						}
					}
				}
				if (!hashSet2.Contains(dynamicFeature.FeatureName))
				{
					_dynamicFeaturesBeingTuned.Add(dynamicFeature);
				}
				break;
			}
			case CallBackOptions.FtrSelectionFromBaseModel:
				if (!hashSet4.Contains(chosenDF.FeatureName))
				{
					rankingModelEditor.AddStreamToBM25F(chosenDF);
				}
				if (hashSet2.Contains(chosenDF.FeatureName))
				{
					break;
				}
				_dynamicFeaturesBeingTuned.Add(chosenDF);
				foreach (DynamicFeature item10 in list2)
				{
					if (item10.FeatureType == TunableFeatureTypes.Proximity && item10.PID == chosenDF.PID && item10.RanklogProximityType == "exact_discounted")
					{
						_dynamicFeaturesBeingTuned.Add(item10);
					}
				}
				break;
			}
		}
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			rankingModelEditor.UpdateModelInDb();
		}
		catch (Exception ex9)
		{
			DisplayError(ex9.Message);
			return;
		}
		ViewState["StaticFeaturesToTune"] = _staticFeaturesBeingTuned;
		ViewState["DynamicFeaturesToTune"] = _dynamicFeaturesBeingTuned;
		try
		{
			SaveModelDetails(toDraft: true);
		}
		catch (Exception ex10)
		{
			DisplayError(ex10.Message);
			return;
		}
		MakeAutoTuneEnableDecision();
		BindFeaturesToTuneToGrid();
	}

	private void SaveModelDetails(bool toDraft)
	{
		int num = 0;
		foreach (StaticFeature item in _staticFeaturesBeingTuned)
		{
			if (item.FeatureType == TunableFeatureTypes.GenericStatic)
			{
				num++;
			}
			else if (StaticFeature.IsCategoricalStaticFeature(item))
			{
				num += item.ValuesToTuneIndices.Count;
			}
		}
		_modelDetails.StaticFeaturesToTune = new string[num];
		_modelDetails.DynamicFeaturesToTune = new string[_dynamicFeaturesBeingTuned.Count];
		int num2 = 0;
		foreach (StaticFeature item2 in _staticFeaturesBeingTuned)
		{
			if (item2.FeatureType == TunableFeatureTypes.GenericStatic)
			{
				_modelDetails.StaticFeaturesToTune[num2] = item2.FeatureName;
				num2++;
			}
			else if (StaticFeature.IsCategoricalStaticFeature(item2))
			{
				for (int i = 0; i < item2.ValuesToTuneIndices.Count; i++)
				{
					int b = item2.PermissibleValues[item2.ValuesToTuneIndices[i]];
					_modelDetails.StaticFeaturesToTune[num2] = item2.BucketFeatureName(b);
					num2++;
				}
			}
		}
		num2 = 0;
		foreach (DynamicFeature item3 in _dynamicFeaturesBeingTuned)
		{
			_modelDetails.DynamicFeaturesToTune[num2] = item3.FeatureName;
			num2++;
		}
		_sourceId = _sourceIDs.ElementAt(ddlSourceName.SelectedIndex).Key;
		_modelDetails.SourceId = _sourceId;
		if (toDraft)
		{
			if (_remoteRankingTuner.SetTunableModelDetails(_modelDetails) != 0)
			{
				DisplayError("Unexpected error");
			}
			return;
		}
		if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
		{
			SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int j = 0; j < _modelDetails.StaticFeaturesToTune.Length; j++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder.Append(_modelDetails.StaticFeaturesToTune[j]);
		}
		for (int k = 0; k < _modelDetails.DynamicFeaturesToTune.Length; k++)
		{
			if (stringBuilder2.Length > 0)
			{
				stringBuilder2.Append(TunableRankingModel.SemiColon);
			}
			stringBuilder2.Append(_modelDetails.DynamicFeaturesToTune[k]);
		}
		TunableRankingModel tunableModelDetails = _remoteRankingTuner.GetTunableModelDetails(_rankingModelId);
		if (tunableModelDetails == null || _remoteRankingTuner.SetTunableModelDetails(new TunableRankingModel(_rankingModelId, _modelDetails.Name, IsBuiltIn: false, tunableModelDetails.BaseModelId, DateTime.UtcNow, tunableModelDetails.LastSavedModelId, _modelDetails.SourceId, stringBuilder.ToString(), stringBuilder2.ToString(), -1)) != 0)
		{
			DisplayError("Unexpected error");
		}
		_seedModelChanged = true;
	}

	private void buttonSave_Click(object sender, EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004f: Expected O, but got Unknown
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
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
				val.LeadingHTML = "Saving all changes made to the model";
				val.Begin();
				SaveDisplayedWeightsIntoModel();
				SaveModelDetails(toDraft: false);
				SaveAlteredRankingModel();
				string text = "ModelSelection.aspx";
				val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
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
			SPUtility.TransferToErrorPage(ex3.Message);
		}
	}

	private void buttonCancel_Click(object sender, EventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_000c: Expected O, but got Unknown
		SPLongOperation val = null;
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			val = val2;
			SPLongOperation val3 = val2;
			try
			{
				val.LeadingHTML = "Reverting all changes made to the model";
				val.Begin();
				TunableRankingModel tunableModelDetails = _remoteRankingTuner.GetTunableModelDetails(_rankingModelId);
				bool flag = tunableModelDetails != null && _modelDetails != null && tunableModelDetails.BaseModelId == _modelDetails.BaseModelId && tunableModelDetails.LastSavedModelId == Guid.Empty;
				_remoteRankingTuner.DeleteDraftTuningModel(_draftRankingModelId);
				if (!_seedModelChanged && flag)
				{
					_remoteRankingTuner.DeleteTuningModel(_rankingModelId);
				}
				string text = "ModelSelection.aspx";
				val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex2)
		{
			val.Dispose();
			SPUtility.TransferToErrorPage(ex2.Message);
		}
	}

	private void SaveDisplayedWeightsIntoModel()
	{
		if (!RankerTuningConstants.RestrictToLinearModels)
		{
			return;
		}
		_staticFeaturesBeingTuned = (List<StaticFeature>)ViewState["StaticFeaturesToTune"];
		_dynamicFeaturesBeingTuned = (List<DynamicFeature>)ViewState["DynamicFeaturesToTune"];
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		RankingModelEditor rankingModelEditor = null;
		try
		{
			rankingModelEditor = new RankingModelEditor(_searchAppProxy, _searchObjectOwner, runningAsProxy: true, _draftRankingModelId, RankerTuningConstants.RestrictToLinearModels, commitToDbByDefault: false);
		}
		catch (KeyNotFoundException ex2)
		{
			DisplayError(string.Format("{0} : {1}", "Model being edited not found", ex2.Message));
			return;
		}
		catch (ModelNotTunableException ex3)
		{
			DisplayError(ex3.Message);
			return;
		}
		catch (NoLinearStageException ex4)
		{
			DisplayError(ex4.Message);
			return;
		}
		catch (Exception ex5)
		{
			DisplayError(string.Format("{0} : {1}", "Unexpected error", ex5.Message));
			return;
		}
		int count = _staticFeaturesBeingTuned.Count;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < ((GridView)(object)gridFeaturesToTune).Rows.Count; i++)
		{
			GridViewRow gridViewRow = ((GridView)(object)gridFeaturesToTune).Rows[i];
			TextBox textBox = (TextBox)gridViewRow.FindControl("weightEdit");
			if (!double.TryParse(textBox.Text, out var result))
			{
				continue;
			}
			if (num < count)
			{
				StaticFeature staticFeature = _staticFeaturesBeingTuned[num];
				if (staticFeature.FeatureType == TunableFeatureTypes.GenericStatic)
				{
					List<List<double>> list = new List<List<double>>();
					list.Add(new List<double> { result });
					staticFeature.FeatureWeights = list;
					rankingModelEditor.UpdateGenericStaticFeature(staticFeature);
					_staticFeaturesBeingTuned[num].FeatureWeights = list;
				}
				else
				{
					List<List<double>> featureWeights = staticFeature.FeatureWeights;
					int count2 = staticFeature.ValuesToTuneIndices.Count;
					for (int j = 0; j < count2; j++)
					{
						GridViewRow gridViewRow2 = ((GridView)(object)gridFeaturesToTune).Rows[i + j];
						TextBox textBox2 = (TextBox)gridViewRow2.FindControl("weightEdit");
						if (double.TryParse(textBox2.Text, out result))
						{
							int index = staticFeature.ValuesToTuneIndices[j];
							featureWeights[index][0] = result;
						}
					}
					staticFeature.FeatureWeights = featureWeights;
					rankingModelEditor.UpdateCategoricalFeature(staticFeature);
					_staticFeaturesBeingTuned[num].FeatureWeights = featureWeights;
					i += count2 - 1;
				}
				num++;
				continue;
			}
			DynamicFeature dynamicFeature = _dynamicFeaturesBeingTuned[num2];
			dynamicFeature.FeatureParameters[0] = result;
			rankingModelEditor.UpdateStreamInBM25F(dynamicFeature);
			_dynamicFeaturesBeingTuned[num2].FeatureParameters[0] = result;
			num2++;
			if (num2 < _dynamicFeaturesBeingTuned.Count && _dynamicFeaturesBeingTuned[num2].PID == _dynamicFeaturesBeingTuned[num2 - 1].PID && _dynamicFeaturesBeingTuned[num2].FeatureType == TunableFeatureTypes.Proximity)
			{
				TextBox textBox3 = (TextBox)gridViewRow.FindControl("weightEditProx");
				if (double.TryParse(textBox3.Text, out var result2))
				{
					DynamicFeature dynamicFeature2 = _dynamicFeaturesBeingTuned[num2];
					dynamicFeature2.FeatureWeights = new List<double> { result2 };
					rankingModelEditor.UpdateProximityFeature(dynamicFeature2);
					_dynamicFeaturesBeingTuned[num2].FeatureWeights[0] = result2;
					num2++;
				}
			}
		}
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			rankingModelEditor.UpdateModelInDb();
			_modelDetails.LastSavedModelId = _draftRankingModelId;
			_remoteRankingTuner.SetTunableModelDetails(_modelDetails);
		}
		catch (Exception ex6)
		{
			DisplayError(ex6.Message);
			return;
		}
		ViewState["StaticFeaturesToTune"] = _staticFeaturesBeingTuned;
		ViewState["DynamicFeaturesToTune"] = _dynamicFeaturesBeingTuned;
	}

	protected void GridViewFeatureWeightButtons(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			TextBox textBox = (TextBox)e.Row.FindControl("weightEdit");
			ImageButton imageButton = (ImageButton)e.Row.FindControl("IncreaseWeight");
			imageButton.Attributes.Add("onclick", "javascript:IncreaseWeight('" + SPHttpUtility.EcmaScriptStringLiteralEncode(textBox.ClientID) + "'); return false;");
			ImageButton imageButton2 = (ImageButton)e.Row.FindControl("DecreaseWeight");
			imageButton2.Attributes.Add("onclick", "javascript:DecreaseWeight('" + SPHttpUtility.EcmaScriptStringLiteralEncode(textBox.ClientID) + "'); return false;");
			TextBox textBox2 = (TextBox)e.Row.FindControl("weightEditProx");
			ImageButton imageButton3 = (ImageButton)e.Row.FindControl("IncreaseWeightProx");
			imageButton3.Attributes.Add("onclick", "javascript:IncreaseWeight('" + SPHttpUtility.EcmaScriptStringLiteralEncode(textBox2.ClientID) + "'); return false;");
			ImageButton imageButton4 = (ImageButton)e.Row.FindControl("DecreaseWeightProx");
			imageButton4.Attributes.Add("onclick", "javascript:DecreaseWeight('" + SPHttpUtility.EcmaScriptStringLiteralEncode(textBox2.ClientID) + "'); return false;");
			HyperLink hyperLink = (HyperLink)e.Row.FindControl("removeLink");
			hyperLink.Text = "Remove";
			hyperLink.NavigateUrl = "#";
			DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			hyperLink.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "javascript:ConfirmFeatureDelete('deletefeature,{0}', {1});", new object[2]
			{
				e.Row.RowIndex,
				dataRowView["Type"].ToString()
			}));
		}
	}

	private void BindFeaturesToTuneToGrid()
	{
		if (!RankerTuningConstants.RestrictToLinearModels)
		{
			return;
		}
		_staticFeaturesBeingTuned = (List<StaticFeature>)ViewState["StaticFeaturesToTune"];
		_dynamicFeaturesBeingTuned = (List<DynamicFeature>)ViewState["DynamicFeaturesToTune"];
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Feature"));
		dataTable.Columns.Add(new DataColumn("Weight"));
		dataTable.Columns.Add(new DataColumn("WeightProx"));
		dataTable.Columns.Add(new DataColumn("Index"));
		dataTable.Columns.Add(new DataColumn("Type"));
		dataTable.Columns.Add(new DataColumn("Proximity"));
		int num = 0;
		if (_staticFeaturesBeingTuned.Count > 0)
		{
			Dictionary<int, double> dictionary = new Dictionary<int, double>();
			Dictionary<int, List<double>> dictionary2 = new Dictionary<int, List<double>>();
			foreach (StaticFeature item in _staticFeaturesBeingTuned)
			{
				if (item.FeatureType == TunableFeatureTypes.GenericStatic)
				{
					dictionary.Add(item.PID, item.FeatureWeights[0][0]);
					continue;
				}
				dictionary2.Add(item.PID, new List<double>());
				for (int i = 0; i < item.PermissibleValues.Count; i++)
				{
					dictionary2[item.PID].Add(item.FeatureWeights[i][0]);
				}
			}
			foreach (StaticFeature item2 in _staticFeaturesBeingTuned)
			{
				if (item2.FeatureType == TunableFeatureTypes.GenericStatic)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Feature"] = item2.FeatureName;
					dataRow["Weight"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}", new object[1] { dictionary[item2.PID] });
					dataRow["Index"] = num++;
					dataRow["Type"] = 0;
					dataRow["Proximity"] = false;
					dataRow["WeightProx"] = string.Empty;
					dataTable.Rows.Add(dataRow);
					continue;
				}
				List<double> list = dictionary2[item2.PID];
				for (int j = 0; j < item2.PermissibleValues.Count; j++)
				{
					if (item2.ValuesToTuneIndices.Contains(j))
					{
						DataRow dataRow2 = dataTable.NewRow();
						int b = item2.PermissibleValues[j];
						dataRow2["Feature"] = item2.BucketFeatureName(b);
						dataRow2["Weight"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}", new object[1] { list[j] });
						dataRow2["Index"] = num++;
						dataRow2["Type"] = 1;
						dataRow2["Proximity"] = false;
						dataRow2["WeightProx"] = string.Empty;
						dataTable.Rows.Add(dataRow2);
					}
				}
			}
		}
		if (_dynamicFeaturesBeingTuned.Count > 0)
		{
			Dictionary<int, double> dictionary3 = new Dictionary<int, double>();
			Dictionary<int, double> dictionary4 = new Dictionary<int, double>();
			foreach (DynamicFeature item3 in _dynamicFeaturesBeingTuned)
			{
				if (item3.FeatureType == TunableFeatureTypes.BM25FStream)
				{
					dictionary3.Add(item3.PID, item3.FeatureParameters[0]);
				}
				else if (item3.FeatureType == TunableFeatureTypes.Proximity && item3.RanklogProximityType == "exact_discounted")
				{
					dictionary4.Add(item3.PID, item3.FeatureWeights[0]);
				}
			}
			foreach (DynamicFeature item4 in _dynamicFeaturesBeingTuned)
			{
				DataRow dataRow3 = dataTable.NewRow();
				dataRow3["Feature"] = item4.ManagedPropertyName;
				if (item4.FeatureType == TunableFeatureTypes.BM25FStream)
				{
					int pID = item4.PID;
					dataRow3["Weight"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}", new object[1] { dictionary3[pID] });
					if (dictionary4.ContainsKey(pID))
					{
						dataRow3["Proximity"] = true;
						dataRow3["WeightProx"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}", new object[1] { dictionary4[pID] });
					}
					else
					{
						dataRow3["Proximity"] = false;
						dataRow3["WeightProx"] = string.Empty;
					}
					dataRow3["Index"] = num++;
					dataRow3["Type"] = 0;
					dataTable.Rows.Add(dataRow3);
				}
			}
		}
		((GridView)(object)gridFeaturesToTune).RowDataBound += GridViewFeatureWeightButtons;
		((BaseDataBoundControl)(object)gridFeaturesToTune).DataSource = dataTable;
		((Control)(object)gridFeaturesToTune).DataBind();
		((GridView)(object)gridFeaturesToTune).AutoGenerateColumns = false;
		((GridView)(object)gridFeaturesToTune).AllowSorting = false;
		gridFeaturesToTune.AllowGrouping = false;
		((Control)(object)gridFeaturesToTune).EnableViewState = true;
		((WebControl)(object)gridFeaturesToTune).BorderStyle = BorderStyle.Solid;
		((GridView)(object)gridFeaturesToTune).GridLines = GridLines.Horizontal;
		if (_staticFeaturesBeingTuned.Count > 0 || _dynamicFeaturesBeingTuned.Count > 0)
		{
			((GridView)(object)gridFeaturesToTune).HeaderRow.Font.Bold = true;
			buttonEvaluateQuerySets.Enabled = true;
		}
		else
		{
			buttonEvaluateQuerySets.Enabled = false;
		}
	}

	private void UpdateMemoryFromViewState()
	{
		_modelMetrics = (Dictionary<int, double>)ViewState["ModelMetrics"];
		_baselineMetrics = (Dictionary<int, double>)ViewState["BaselineMetrics"];
		_draftMetrics = (Dictionary<int, double>)ViewState["DraftModelMetrics"];
		_judgementCoverage = (Dictionary<int, double>)ViewState["JudgementCoverage"];
	}

	private void BindQuerySetsToGrid()
	{
		UpdateMemoryFromViewState();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("NameText"));
		dataTable.Columns.Add(new DataColumn("Name"));
		dataTable.Columns.Add(new DataColumn("QueryCount"));
		dataTable.Columns.Add(new DataColumn("JudgementCoverage"));
		dataTable.Columns.Add(new DataColumn("VsDefault"));
		dataTable.Columns.Add(new DataColumn("VsSaved"));
		dataTable.Columns.Add(new DataColumn("HiddenMenuItems"));
		dataTable.Columns.Add(new DataColumn("QuerySetID"));
		bool flag = false;
		foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
		{
			int key = allQuerySet.Key;
			if (_allQuerySetsQueryCounts[key] == 0)
			{
				continue;
			}
			flag = true;
			DataRow dataRow = dataTable.NewRow();
			dataRow["NameText"] = allQuerySet.Value;
			dataRow["Name"] = $"QuerySetManagement.aspx?modelId={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}&querySetId={allQuerySet.Key}";
			dataRow["QuerySetID"] = key;
			dataRow["QueryCount"] = _allQuerySetsQueryCounts[key];
			if (!_judgementCoverage.ContainsKey(allQuerySet.Key) || _judgementCoverage[allQuerySet.Key] == -1.0)
			{
				dataRow["JudgementCoverage"] = "N/A: Run evaluation";
				dataRow["VsDefault"] = "N/A: Run evaluation";
				dataRow["VsSaved"] = "N/A: Run evaluation";
			}
			else if (_judgementCoverage[allQuerySet.Key] == 0.0)
			{
				dataRow["JudgementCoverage"] = "Needs judgments";
				dataRow["VsDefault"] = "Needs judgments";
				dataRow["VsSaved"] = "Needs judgments";
			}
			else if (!_modelMetrics.ContainsKey(allQuerySet.Key) || !_baselineMetrics.ContainsKey(allQuerySet.Key) || !_draftMetrics.ContainsKey(allQuerySet.Key))
			{
				dataRow["JudgementCoverage"] = "N/A: Run evaluation";
				dataRow["VsDefault"] = "N/A: Run evaluation";
				dataRow["VsSaved"] = "N/A: Run evaluation";
			}
			else
			{
				dataRow["JudgementCoverage"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}%", new object[1] { _judgementCoverage[allQuerySet.Key] * 100.0 });
				if (_baselineMetrics[allQuerySet.Key] != 0.0)
				{
					double num = (_draftMetrics[allQuerySet.Key] - _baselineMetrics[allQuerySet.Key]) * 100.0 / _baselineMetrics[allQuerySet.Key];
					dataRow["VsDefault"] = string.Format(CultureInfo.InvariantCulture, "{0:F2}%", new object[1] { num });
				}
				else
				{
					dataRow["VsDefault"] = "-";
				}
				if (_modelMetrics[allQuerySet.Key] != 0.0)
				{
					double num2 = (_draftMetrics[allQuerySet.Key] - _modelMetrics[allQuerySet.Key]) * 100.0 / _modelMetrics[allQuerySet.Key];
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
			((BaseDataBoundControl)(object)gridJudgedQuerySets).DataSource = dataTable;
			((Control)(object)gridJudgedQuerySets).DataBind();
			gridJudgedQuerySets.DataBoundHasBeenRaised = true;
		}
		else
		{
			DataRow row = dataTable.NewRow();
			dataTable.Rows.Add(row);
			((BaseDataBoundControl)(object)gridJudgedQuerySets).DataSource = dataTable;
			((Control)(object)gridJudgedQuerySets).DataBind();
			gridJudgedQuerySets.DataBoundHasBeenRaised = true;
			int count = ((GridView)(object)gridJudgedQuerySets).Columns.Count;
			((GridView)(object)gridJudgedQuerySets).Rows[0].Cells.Clear();
			((GridView)(object)gridJudgedQuerySets).Rows[0].Cells.Add(new TableCell());
			((GridView)(object)gridJudgedQuerySets).Rows[0].Cells[0].ColumnSpan = count;
			((GridView)(object)gridJudgedQuerySets).Rows[0].Cells[0].Text = "No judgment sets have been associated with this model";
		}
		((GridView)(object)gridJudgedQuerySets).AutoGenerateColumns = false;
		((GridView)(object)gridJudgedQuerySets).AllowSorting = false;
		gridJudgedQuerySets.AllowGrouping = false;
		((Control)(object)gridJudgedQuerySets).EnableViewState = false;
		((WebControl)(object)gridJudgedQuerySets).BorderStyle = BorderStyle.Solid;
		((GridView)(object)gridJudgedQuerySets).GridLines = GridLines.Horizontal;
		((GridView)(object)gridJudgedQuerySets).ShowHeaderWhenEmpty = true;
		((GridView)(object)gridJudgedQuerySets).HeaderRow.Font.Bold = true;
	}

	private bool MakeRollbackDecision(string preTrainingModel, Dictionary<int, double> preTrainingMetrics, Dictionary<int, double> postTrainingMetrics)
	{
		double num = 0.0;
		foreach (KeyValuePair<int, double> postTrainingMetric in postTrainingMetrics)
		{
			if (preTrainingMetrics.ContainsKey(postTrainingMetric.Key))
			{
				num += postTrainingMetric.Value - preTrainingMetrics[postTrainingMetric.Key];
			}
		}
		if (num < 0.0)
		{
			List<Microsoft.Office.Server.Search.Administration.RankingModel> allRankingModels = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true);
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = allRankingModels.Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _draftRankingModelId);
			if (rankingModel != null)
			{
				rankingModel.rankingManager = _remoteRanking;
				rankingModel.RankingModelXML = preTrainingModel;
				_remoteRanking.UpdateRankingModel(rankingModel);
				Thread.Sleep(60000);
				foreach (int key in _allQuerySets.Keys)
				{
					UpdateQuerySetMeasures(key);
				}
				return true;
			}
		}
		return false;
	}

	private void buttonAutoTune_Click(object sender, EventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_009a: Expected O, but got Unknown
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
		}
		catch (FaultException<ExceptionDetail> ex)
		{
			DisplayError(ex.Message);
		}
		if (string.Compare(_rankingModelName, txtboxModelName.Text) != 0)
		{
			OnModelNameChange();
		}
		SPLongOperation val = null;
		int scriptTimeout = Page.Server.ScriptTimeout;
		Page.Server.ScriptTimeout *= 10;
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			val = val2;
			SPLongOperation val3 = val2;
			try
			{
				val.LeadingHTML = "Tuning the weights for the chosen features using judgments provided";
				val.Begin();
				SaveModelDetails(toDraft: true);
				SaveDisplayedWeightsIntoModel();
				Dictionary<int, double> aggregateMetricsForModel = _remoteRankingTuner.GetAggregateMetricsForModel(_draftRankingModelId, DisplayMetrics.DCGAt5);
				Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _draftRankingModelId);
				rankingModel.rankingManager = _remoteRanking;
				if (_judgementsCouldHaveChanged)
				{
					RunExtraction();
				}
				DoTraining();
				Thread.Sleep(60000);
				SaveModelDetails(toDraft: true);
				foreach (int key in _allQuerySets.Keys)
				{
					UpdateQuerySetMeasures(key);
				}
				Dictionary<int, double> aggregateMetricsForModel2 = _remoteRankingTuner.GetAggregateMetricsForModel(_draftRankingModelId, DisplayMetrics.DCGAt5);
				bool flag = MakeRollbackDecision(rankingModel.RankingModelXML, aggregateMetricsForModel, aggregateMetricsForModel2);
				bool flag2 = false;
				string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={_draftRankingModelId}&modelName={_rankingModelName}&seedModelName={_seedModelName}&showRollback={flag}&doExtraction={flag2}";
				val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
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
			SPUtility.TransferToErrorPage(ex3.Message);
		}
		finally
		{
			Page.Server.ScriptTimeout = scriptTimeout;
		}
	}

	private void RunExtraction()
	{
		ExtractionPreRequisites();
		foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
		{
			if (string.Compare(allQuerySet.Value, RankerTuningConstants.ClicksOnHeadQueriesSetName) == 0)
			{
				continue;
			}
			List<TuningQuery> queriesInQuerySet = _remoteRankingTuner.GetQueriesInQuerySet(allQuerySet.Key);
			int i = 0;
			do
			{
				try
				{
					for (; i < queriesInQuerySet.Count; i++)
					{
						ExtractFeatureVectors(queriesInQuerySet[i]);
					}
				}
				catch (ThreadAbortException)
				{
					Thread.ResetAbort();
				}
			}
			while (i < queriesInQuerySet.Count);
		}
	}

	private RunParameters SetupDefaultRunParameters()
	{
		RunParameters runParameters = new RunParameters();
		runParameters.RestrictToLinearModels = RankerTuningConstants.RestrictToLinearModels;
		runParameters.ResetUnpinnedFeaturesToZero = RankerTuningConstants.ResetUnpinnedFeatures;
		runParameters.RateReductionFlip = 0.05;
		runParameters.InitLearningRate = 0.001;
		runParameters.WeightRestartNoiseVariance = 0.001;
		runParameters.MinRestartPeriod = 128;
		runParameters.NumEpochs = 128;
		runParameters.Seed = 0;
		runParameters.ValidateRankMetric = TrainMetrics.Ndcg10;
		runParameters.TrainRankMetric = TrainMetrics.Ndcg10;
		return runParameters;
	}

	private void DoTraining()
	{
		int[] array = _allQuerySets.Keys.ToArray();
		Random random = new Random(0);
		double[] array2 = new double[array.Length];
		int num = int.MinValue;
		int num2 = 0;
		foreach (KeyValuePair<int, string> allQuerySet in _allQuerySets)
		{
			array2[num2] = random.NextDouble();
			if (allQuerySet.Value == RankerTuningConstants.ClicksOnHeadQueriesSetName)
			{
				num = allQuerySet.Key;
			}
			num2++;
		}
		Array.Sort(array2, array);
		List<StaticFeature> knownStaticFeatures = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
		List<DynamicFeature> knownDynamicFeatures = _remoteRankingTuner.TunableDynamicFeaturesInDB(includeExotic: false);
		RunParameters runParameters = SetupDefaultRunParameters();
		runParameters.RankerModelID = _draftRankingModelId;
		CrankLiteExptParams crankLiteExptParams = new CrankLiteExptParams();
		crankLiteExptParams.RunParams.Add(runParameters);
		if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
		{
			SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
		}
		for (num2 = 0; num2 < array.Length; num2++)
		{
			if (num != int.MinValue && array[num2] == num)
			{
				continue;
			}
			CoffinLiteSplitManager splitManager = new CoffinLiteSplitManager(_searchAppProxy, _searchObjectOwner, runningAsProxy: true, _draftRankingModelId, RankerTuningConstants.RestrictToLinearModels, array[num2], int.MaxValue, 0);
			CrankLiteController crankLiteController = new CrankLiteController(crankLiteExptParams, splitManager);
			crankLiteController.DoExperiment();
			string text = RankingModelParser.ModelFromCrankRanker(crankLiteController.CurrentRanker.ToXml(), _draftRankingModelId, knownStaticFeatures, knownDynamicFeatures);
			if (!string.IsNullOrEmpty(text))
			{
				Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = _remoteRankingTuner.GetAllRankingModels(includeDrafts: true).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _draftRankingModelId);
				if (rankingModel == null)
				{
					break;
				}
				rankingModel.rankingManager = _remoteRanking;
				rankingModel.RankingModelXML = text;
				_remoteRanking.UpdateRankingModel(rankingModel);
			}
		}
	}

	protected void ddlModelType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (ddlModelType.SelectedIndex == 0)
		{
			BaselineDataProvider.FallbackRankingModelID = _modelDetails.BaseModelId.ToString();
		}
		else
		{
			BaselineDataProvider.FallbackRankingModelID = _rankingModelId.ToString();
		}
	}

	private void UpdateViewStateFromMemory()
	{
		ViewState["ModelMetrics"] = _modelMetrics;
		ViewState["DraftModelMetrics"] = _draftMetrics;
		ViewState["BaselineMetrics"] = _baselineMetrics;
		ViewState["JudgementCoverage"] = _judgementCoverage;
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_0179: Expected O, but got Unknown
		string[] array = eventArgument.Split(',');
		if (array.Length != 2)
		{
			return;
		}
		switch (array[0])
		{
		case "delete":
		{
			int num = int.Parse(array[1]);
			try
			{
				if (_remoteRankingTuner.DeleteQuerySet(num) != 0)
				{
					DisplayError("Unexpected error");
					break;
				}
			}
			catch (Exception ex)
			{
				DisplayError(ex.Message);
				break;
			}
			if (_modelMetrics.ContainsKey(num))
			{
				_modelMetrics.Remove(num);
			}
			if (_draftMetrics.ContainsKey(num))
			{
				_draftMetrics.Remove(num);
			}
			if (_baselineMetrics.ContainsKey(num))
			{
				_baselineMetrics.Remove(num);
			}
			if (_judgementCoverage.ContainsKey(num))
			{
				_judgementCoverage.Remove(num);
			}
			if (_allQuerySets.ContainsKey(num))
			{
				_allQuerySets.Remove(num);
			}
			if (_allQuerySetsQueryCounts.ContainsKey(num))
			{
				_allQuerySetsQueryCounts.Remove(num);
			}
			UpdateViewStateFromMemory();
			BindQuerySetsToGrid();
			break;
		}
		case "evaluate":
		{
			int num2 = int.Parse(array[1]);
			if (!_allQuerySets.ContainsKey(num2))
			{
				DisplayError("Save the model to associate all displayed judgment sets with it");
				break;
			}
			SPLongOperation val = null;
			try
			{
				SPLongOperation val2 = new SPLongOperation((Page)this);
				val = val2;
				SPLongOperation val3 = val2;
				try
				{
					val.LeadingHTML = "Saving the weights and running evaluation on all judgment sets associated with this model";
					val.Begin();
					SaveDisplayedWeightsIntoModel();
					UpdateQuerySetMeasures(num2);
					ReadMetricInfoFromDB();
					UpdateViewStateFromMemory();
					BindQuerySetsToGrid();
					string text = $"EditRankingModel.aspx?modelId={_rankingModelId}&draftModelId={_draftRankingModelId}";
					val.End(text, (SPRedirectFlags)1, HttpContext.Current, (string)null);
					break;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (ThreadAbortException)
			{
				break;
			}
			catch (Exception ex3)
			{
				val.Dispose();
				SPUtility.TransferToErrorPage(ex3.Message);
				break;
			}
		}
		case "deletefeature":
			if (RankerTuningConstants.RestrictToLinearModels)
			{
				int index = int.Parse(array[1]);
				DeleteFeature(index);
			}
			break;
		}
	}

	private void DeleteFeature(int index)
	{
		_staticFeaturesBeingTuned = (List<StaticFeature>)ViewState["StaticFeaturesToTune"];
		_dynamicFeaturesBeingTuned = (List<DynamicFeature>)ViewState["DynamicFeaturesToTune"];
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DynamicFeature item in _dynamicFeaturesBeingTuned)
		{
			if (item.FeatureType == TunableFeatureTypes.Proximity && !hashSet.Contains(item.PID))
			{
				hashSet.Add(item.PID);
			}
		}
		RankingModelEditor rankingModelEditor = null;
		try
		{
			rankingModelEditor = new RankingModelEditor(_searchAppProxy, _searchObjectOwner, runningAsProxy: true, _draftRankingModelId, RankerTuningConstants.RestrictToLinearModels, commitToDbByDefault: false);
		}
		catch (KeyNotFoundException ex)
		{
			DisplayError(string.Format("{0} : {1}", "Model being edited not found", ex.Message));
			return;
		}
		catch (ModelNotTunableException ex2)
		{
			DisplayError(ex2.Message);
			return;
		}
		catch (NoLinearStageException ex3)
		{
			DisplayError(ex3.Message);
			return;
		}
		catch (Exception ex4)
		{
			DisplayError(string.Format("{0} : {1}", "Unexpected error", ex4.Message));
			return;
		}
		int count = _staticFeaturesBeingTuned.Count;
		int num = 0;
		int num2 = 0;
		bool flag = false;
		for (int i = 0; i < ((GridView)(object)gridFeaturesToTune).Rows.Count; i++)
		{
			_ = ((GridView)(object)gridFeaturesToTune).Rows[i];
			if (num < count)
			{
				StaticFeature staticFeature = _staticFeaturesBeingTuned[num];
				if (staticFeature.FeatureType == TunableFeatureTypes.GenericStatic)
				{
					if (i == index)
					{
						rankingModelEditor.ResetStaticFeatureFromBaseModel(staticFeature);
						_staticFeaturesBeingTuned.RemoveAt(num);
						break;
					}
				}
				else
				{
					List<List<double>> featureWeights = staticFeature.FeatureWeights;
					for (int j = 0; j < featureWeights.Count; j++)
					{
						if (staticFeature.ValuesToTuneIndices.Contains(j))
						{
							if (i == index)
							{
								_staticFeaturesBeingTuned[num].ValuesToTuneIndices.Remove(j);
								flag = true;
							}
							i++;
						}
					}
					if (flag)
					{
						rankingModelEditor.ResetStaticFeatureFromBaseModel(staticFeature);
						if (_staticFeaturesBeingTuned[num].ValuesToTuneIndices.Count == 0)
						{
							_staticFeaturesBeingTuned.RemoveAt(num);
						}
						else
						{
							rankingModelEditor.AddStaticFeatureToModel(_staticFeaturesBeingTuned[num]);
						}
						break;
					}
					i--;
				}
				num++;
				continue;
			}
			DynamicFeature dynamicFeature = _dynamicFeaturesBeingTuned[num2];
			if (i == index)
			{
				rankingModelEditor.ResetBM25FStreamFromBaseModel(dynamicFeature);
				if (hashSet.Contains(dynamicFeature.PID))
				{
					DynamicFeature thisProximityFeature = _dynamicFeaturesBeingTuned[num2 + 1];
					rankingModelEditor.ResetProximityFeatureFromBaseModel(thisProximityFeature);
					_dynamicFeaturesBeingTuned.RemoveAt(num2 + 1);
				}
				_dynamicFeaturesBeingTuned.RemoveAt(num2);
				break;
			}
			num2 += ((!hashSet.Contains(dynamicFeature.PID)) ? 1 : 2);
		}
		try
		{
			if (!_remoteRankingTuner.VerifyTuningSession(_draftRankingModelId, (int)ViewState["TuningSessionId"]))
			{
				SPUtility.TransferToErrorPage("Concurrency violation - an attempt was made to modify the same ranking model in another session");
			}
			rankingModelEditor.UpdateModelInDb();
		}
		catch (Exception ex5)
		{
			DisplayError(ex5.Message);
			return;
		}
		ViewState["StaticFeaturesToTune"] = _staticFeaturesBeingTuned;
		ViewState["DynamicFeaturesToTune"] = _dynamicFeaturesBeingTuned;
		try
		{
			SaveModelDetails(toDraft: true);
		}
		catch (Exception ex6)
		{
			DisplayError(ex6.Message);
			return;
		}
		BindFeaturesToTuneToGrid();
	}
}
