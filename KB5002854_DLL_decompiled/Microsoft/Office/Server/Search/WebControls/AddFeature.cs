using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddFeature : Page
{
	protected const string modelIDParameter = "modelID";

	protected const string suggestedFeaturesUnavailableMsg = "Feature suggestions will be available when feature vectors have been extracted for sufficient judged documents";

	protected const string suggestedFeatureOptionMsg = "Suggested feature based on judged queries";

	protected const string searchableFeatureOptionMsg = "Searchable text managed property";

	protected const string sortableFeatureOptionMsg = "Sortable numeric managed property";

	protected const string bucketedStaticFeatureOptionMsg = "Sortable property with a specific value";

	protected const string baseModelFeatureOptionMsg = "Ranking feature from the base model";

	protected const string featureHeadingSuggestedMsg = "Suggested features";

	protected const string featureHeadingManagedPropMsg = "Managed property";

	protected const string featureHeadingFromModelMsg = "Ranking feature";

	protected const string proximityUsageMsg = "Proximity of query terms in the property value is important";

	protected const string defaultValueMsg = "What is the default value for this property?";

	protected const string descriptionMsg = "Description";

	protected const string havingValueMsg = "Having value";

	protected const string addFeatureMsg = "Add feature";

	protected const string cancelMsg = "Cancel";

	protected DropDownList ddlFeaturesPickingOptions;

	protected Label labelRankingFeature;

	protected DropDownList ddlSuggestedFeatures;

	protected DropDownList ddlSearchableFeaturesFromDB;

	protected DropDownList ddlSortableFeaturesFromDB;

	protected DropDownList ddlFeaturesFromModel;

	protected CheckBox chkbxUseProximity;

	protected Label labelUseProximity;

	protected Label labelDefault;

	protected TextBox txtboxDefault;

	protected Panel panelBucketedStatic;

	protected Label labelHavingValue;

	protected TextBox txtboxHavingValue;

	protected Label labelDescription;

	protected TextBox txtboxDescription;

	protected Button buttonAddFeature;

	protected Button buttonCancelFeatureAdd;

	protected CheckBox chkbxCanSuggest;

	private SearchServiceApplicationProxy _searchAppProxy;

	private SearchObjectOwner _searchObjectOwner;

	private RemoteRankingTuner _remoteRankingTuner;

	protected Guid _rankingModelID;

	protected TunableRankingModel _modelDetails;

	protected List<StaticFeature> _staticFeaturesInDB;

	protected List<DynamicFeature> _dynamicFeaturesInDB;

	protected List<StaticFeature> _staticFeaturesInModel;

	protected List<DynamicFeature> _dynamicFeaturesInModel;

	protected bool _canSuggestFeatures;

	protected Dictionary<int, string> _suggestedPIDs;

	public AddFeature()
	{
		_staticFeaturesInDB = new List<StaticFeature>();
		_dynamicFeaturesInDB = new List<DynamicFeature>();
		_staticFeaturesInModel = new List<StaticFeature>();
		_dynamicFeaturesInModel = new List<DynamicFeature>();
		_canSuggestFeatures = false;
		_suggestedPIDs = new Dictionary<int, string>();
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction Cancel()\r\n{               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(0, null);\r\n    }      \r\n}   \r\nfunction SetFeatureChoices()\r\n{\r\n    Reset();\r\n\r\n    var featuresSourceOptions = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesPickingOptions.ClientID));
		stringBuilder.Append("');\r\n    var selectionMethod = featuresSourceOptions.selectedIndex;\r\n\r\n    var featuresSourceOptions = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesPickingOptions.ClientID));
		stringBuilder.Append("');\r\n    if (selectionMethod == 0)\r\n    {\r\n        Suggested();\r\n    }\r\n    if (selectionMethod == 1)\r\n    {\r\n        Searchable();\r\n    }\r\n    else if (selectionMethod == 2)\r\n    {\r\n        Sortable();\r\n    }\r\n    else if (selectionMethod == 3)\r\n    {\r\n        BucketedStatic();\r\n    }\r\n    else if (selectionMethod == 4)\r\n    {\r\n        FromModel();\r\n    }\r\n}\r\nfunction HideControl(controlID)\r\n{\r\n    var elem = document.getElementById(controlID);\r\n    elem.style.display = 'none';\r\n}\r\nfunction SurfaceControl(controlID)\r\n{\r\n    var elem = document.getElementById(controlID);\r\n    elem.style.display = 'inline';\r\n}\r\nfunction Reset()\r\n{\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSuggestedFeatures.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSearchableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSortableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesFromModel.ClientID));
		stringBuilder.Append("');\r\n    var chkBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxUseProximity.ClientID));
		stringBuilder.Append("');\r\n    chkBox.style.display = 'none';\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelUseProximity.ClientID));
		stringBuilder.Append("');   \r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(panelBucketedStatic.ClientID));
		stringBuilder.Append("');     \r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelDefault.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDefault.ClientID));
		stringBuilder.Append("'); \r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelHavingValue.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxHavingValue.ClientID));
		stringBuilder.Append("');   \r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelDescription.ClientID));
		stringBuilder.Append("');\r\n    HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDescription.ClientID));
		stringBuilder.Append("');    \r\n    var btn = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(buttonAddFeature.ClientID));
		stringBuilder.Append("');\r\n    btn.disabled = false;\r\n}\r\nfunction Searchable()\r\n{\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSearchableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    var ddl = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSearchableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    ddl.selectedIndex = 0;\r\n    var chkBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxUseProximity.ClientID));
		stringBuilder.Append("');\r\n    chkBox.style.display = 'inline';\r\n    chkBox.checked = 0;\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelUseProximity.ClientID));
		stringBuilder.Append("');\r\n    var featureLabel = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelRankingFeature.ClientID));
		stringBuilder.Append("');\r\n    featureLabel.innerText= '");
		stringBuilder.Append("Managed property");
		stringBuilder.Append("';    \r\n}\r\nfunction Suggested()\r\n{\r\n    var canSuggest = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxCanSuggest.ClientID));
		stringBuilder.Append("');\r\n    var featureLabel = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelRankingFeature.ClientID));
		stringBuilder.Append("');\r\n    if (canSuggest.checked)\r\n    {\r\n        SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSuggestedFeatures.ClientID));
		stringBuilder.Append("');\r\n        var ddl = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSuggestedFeatures.ClientID));
		stringBuilder.Append("');\r\n        ddl.selectedIndex = 0;\r\n        featureLabel.innerText= '");
		stringBuilder.Append("Suggested features");
		stringBuilder.Append("';\r\n    }\r\n    else\r\n    {\r\n        featureLabel.innerText= '");
		stringBuilder.Append("Feature suggestions will be available when feature vectors have been extracted for sufficient judged documents");
		stringBuilder.Append("';\r\n        var btn = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(buttonAddFeature.ClientID));
		stringBuilder.Append("');\r\n        btn.disabled = true;\r\n    }\r\n}\r\nfunction Sortable()\r\n{\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSortableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelDefault.ClientID));
		stringBuilder.Append("');\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDefault.ClientID));
		stringBuilder.Append("'); \r\n    var defB = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDefault.ClientID));
		stringBuilder.Append("');\r\n    defB.value = '0';\r\n    var ddl = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSortableFeaturesFromDB.ClientID));
		stringBuilder.Append("');\r\n    ddl.selectedIndex = 0;\r\n    var featureLabel = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelRankingFeature.ClientID));
		stringBuilder.Append("');\r\n    featureLabel.innerText= '");
		stringBuilder.Append("Managed property");
		stringBuilder.Append("';\r\n}\r\nfunction FromModel()\r\n{\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesFromModel.ClientID));
		stringBuilder.Append("');\r\n    var ddl = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesFromModel.ClientID));
		stringBuilder.Append("');\r\n    ddl.selectedIndex = 0;\r\n    var featureLabel = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelRankingFeature.ClientID));
		stringBuilder.Append("');\r\n    featureLabel.innerText= '");
		stringBuilder.Append("Ranking feature");
		stringBuilder.Append("';\r\n}\r\nfunction BucketedStatic()\r\n{\r\n    Sortable();\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(panelBucketedStatic.ClientID));
		stringBuilder.Append("');   \r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelHavingValue.ClientID));
		stringBuilder.Append("');    \r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxHavingValue.ClientID));
		stringBuilder.Append("');  \r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelDescription.ClientID));
		stringBuilder.Append("');\r\n    SurfaceControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDescription.ClientID));
		stringBuilder.Append("');\r\n    var valueBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxHavingValue.ClientID));
		stringBuilder.Append("');\r\n    valueBox.value = '0';        \r\n    var descBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDescription.ClientID));
		stringBuilder.Append("');\r\n    descBox.value = '';\r\n}\r\nfunction AddFeature()\r\n{\r\n    var arrRetVal = new Array();\r\n    var featuresSourceOptions = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesPickingOptions.ClientID));
		stringBuilder.Append("');\r\n    \r\n    var selectionMethod = featuresSourceOptions.selectedIndex;\r\n\r\n    arrRetVal[0] = selectionMethod;\r\n\r\n    var dropDownList = null;\r\n    var retVal2 = -1;\r\n    var retVal3 = ' ';\r\n    var retVal4 = ' ';\r\n    if (selectionMethod == 0)\r\n    {\r\n        dropDownList = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSuggestedFeatures.ClientID));
		stringBuilder.Append("');\r\n    }\r\n    if (selectionMethod == 1)\r\n    {\r\n        dropDownList = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSearchableFeaturesFromDB.ClientID));
		stringBuilder.Append("');        \r\n        var chkBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxUseProximity.ClientID));
		stringBuilder.Append("');\r\n        retVal2 = chkBox.checked;\r\n    }\r\n    else if (selectionMethod == 2)\r\n    {\r\n        dropDownList = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSortableFeaturesFromDB.ClientID));
		stringBuilder.Append("');         \r\n        var defVal = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDefault.ClientID));
		stringBuilder.Append("');\r\n        retVal2 = defVal.value;\r\n    }\r\n    else if (selectionMethod == 3)\r\n    {\r\n        dropDownList = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlSortableFeaturesFromDB.ClientID));
		stringBuilder.Append("'); \r\n        var defVal = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDefault.ClientID));
		stringBuilder.Append("');\r\n        retVal2 = defVal.value;\r\n        var valueBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxHavingValue.ClientID));
		stringBuilder.Append("');\r\n        retVal3 = valueBox.value;  \r\n        var descBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDescription.ClientID));
		stringBuilder.Append("');\r\n        retVal4 = descBox.value;          \r\n    }\r\n    else if (selectionMethod == 4)\r\n    {\r\n        dropDownList = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ddlFeaturesFromModel.ClientID));
		stringBuilder.Append("');\r\n    }\r\n\r\n    if (dropDownList.selectedIndex > -1)\r\n    {\r\n        arrRetVal[1] = dropDownList.options[dropDownList.selectedIndex].text\r\n    }\r\n    else\r\n    {\r\n        arrRetVal[1] = ' ';\r\n    }\r\n    arrRetVal[2] = retVal2;\r\n    arrRetVal[3] = retVal3;\r\n    arrRetVal[4] = retVal4;\r\n    \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(1, arrRetVal);\r\n    }\r\n}\r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__AddFeatures__", stringBuilder.ToString());
	}

	private void GetSuggestedManagedProperties()
	{
		try
		{
			if (_remoteRankingTuner.GetAllRankingModels(includeDrafts: true).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == RankerTuningConstants.ExtractionModelGuid) == null)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		foreach (QuerySet allQuerySet in _remoteRankingTuner.GetAllQuerySets(_rankingModelID))
		{
			FeatureSelector featureSelector = new EntropyFeatureSelector(_searchAppProxy, _searchObjectOwner, runningAsProxy: true, RankerTuningConstants.ExtractionModelGuid, RankerTuningConstants.RestrictToLinearModels, allQuerySet.QuerySetId);
			Dictionary<int, double> bestNFeatures = featureSelector.GetBestNFeatures(RankerTuningConstants.NumFeaturesToSuggest);
			foreach (KeyValuePair<int, double> item in bestNFeatures)
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary.Add(item.Key, item.Value);
				}
				else
				{
					dictionary[item.Key] = Math.Max(item.Value, dictionary[item.Key]);
				}
			}
		}
		Dictionary<int, string> dictionary2 = _remoteRankingTuner.PidToFriendlyNameMap();
		Features featuresFromDB = _remoteRankingTuner.GetFeaturesFromDB();
		if (featuresFromDB == null)
		{
			return;
		}
		int[] array = new int[dictionary.Count];
		double[] array2 = new double[dictionary.Count];
		int num = 0;
		foreach (KeyValuePair<int, double> item2 in dictionary)
		{
			array[num] = item2.Key;
			array2[num] = -1.0 * item2.Value;
			num++;
		}
		Array.Sort(array2, array);
		_suggestedPIDs = new Dictionary<int, string>();
		for (num = 0; num < array.Length; num++)
		{
			Feature feature = featuresFromDB.ByID(array[num]);
			int pID = feature.PID;
			if (dictionary2.ContainsKey(pID) && !_suggestedPIDs.ContainsKey(pID))
			{
				_suggestedPIDs.Add(pID, dictionary2[pID]);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		chkbxCanSuggest.Attributes.Add("style", "display:none");
		StringBuilder stringBuilder = new StringBuilder("HideControl('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(chkbxUseProximity.ClientID));
		stringBuilder.Append("');");
		base.ClientScript.RegisterStartupScript(GetType(), "__ChkBoxInvisible__", stringBuilder.ToString(), addScriptTags: true);
		if (_canSuggestFeatures)
		{
			GetSuggestedManagedProperties();
		}
		if (_suggestedPIDs.Count > 0)
		{
			chkbxCanSuggest.Checked = true;
			ddlSuggestedFeatures.Attributes.Add("style", "display:inline");
			foreach (KeyValuePair<int, string> suggestedPID in _suggestedPIDs)
			{
				ddlSuggestedFeatures.Items.Add(new ListItem(suggestedPID.Value, ddlSuggestedFeatures.Items.Count.ToString()));
			}
			labelRankingFeature.Text = "Suggested features";
		}
		else
		{
			chkbxCanSuggest.Checked = false;
			ddlSuggestedFeatures.Enabled = false;
			ddlSuggestedFeatures.Attributes.Add("style", "display:none");
			labelRankingFeature.Text = "Feature suggestions will be available when feature vectors have been extracted for sufficient judged documents";
			buttonAddFeature.Enabled = false;
		}
		labelUseProximity.Text = "Proximity of query terms in the property value is important";
		labelDefault.Text = "What is the default value for this property?";
		labelHavingValue.Text = "Having value";
		labelDescription.Text = "Description";
		buttonAddFeature.Text = "Add feature";
		buttonAddFeature.Attributes.Add("onclick", "javascript:AddFeature();return false;");
		buttonCancelFeatureAdd.Text = "Cancel";
		buttonCancelFeatureAdd.Attributes.Add("onclick", "javascript:Cancel();return false;");
		ddlSuggestedFeatures.SelectedIndex = 0;
		ddlSearchableFeaturesFromDB.SelectedIndex = 0;
		ddlSortableFeaturesFromDB.SelectedIndex = 0;
		ddlFeaturesFromModel.SelectedIndex = 0;
		ddlFeaturesPickingOptions.Items.Add(new ListItem("Suggested feature based on judged queries", ddlFeaturesPickingOptions.Items.Count.ToString()));
		ddlFeaturesPickingOptions.Items.Add(new ListItem("Searchable text managed property", ddlFeaturesPickingOptions.Items.Count.ToString()));
		ddlFeaturesPickingOptions.Items.Add(new ListItem("Sortable numeric managed property", ddlFeaturesPickingOptions.Items.Count.ToString()));
		ddlFeaturesPickingOptions.Items.Add(new ListItem("Sortable property with a specific value", ddlFeaturesPickingOptions.Items.Count.ToString()));
		ddlFeaturesPickingOptions.Items.Add(new ListItem("Ranking feature from the base model", ddlFeaturesPickingOptions.Items.Count.ToString()));
		ddlFeaturesPickingOptions.SelectedIndex = 0;
		ddlFeaturesPickingOptions.Attributes.Add("onchange", "javascript:SetFeatureChoices();return false;");
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DynamicFeature item in _dynamicFeaturesInDB)
		{
			if (!hashSet.Contains(item.PID))
			{
				ddlSearchableFeaturesFromDB.Items.Add(new ListItem(item.ManagedPropertyName, ddlSearchableFeaturesFromDB.Items.Count.ToString()));
				hashSet.Add(item.PID);
			}
		}
		foreach (StaticFeature item2 in _staticFeaturesInDB)
		{
			ddlSortableFeaturesFromDB.Items.Add(new ListItem(item2.ManagedPropertyName, ddlSortableFeaturesFromDB.Items.Count.ToString()));
		}
		foreach (StaticFeature item3 in _staticFeaturesInModel)
		{
			ddlFeaturesFromModel.Items.Add(new ListItem(item3.ManagedPropertyName, ddlFeaturesFromModel.Items.Count.ToString()));
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (DynamicFeature item4 in _dynamicFeaturesInModel)
		{
			string managedPropertyName = item4.ManagedPropertyName;
			if (!hashSet2.Contains(managedPropertyName))
			{
				ddlFeaturesFromModel.Items.Add(new ListItem(managedPropertyName, ddlFeaturesFromModel.Items.Count.ToString()));
				hashSet2.Add(managedPropertyName);
			}
		}
		RegisterScripts();
	}

	protected override void OnInit(EventArgs e)
	{
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		_searchObjectOwner = RankerTuningUtils.SearchObjectOwner;
		_remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, _searchObjectOwner);
		_rankingModelID = Guid.Parse(base.Request.QueryString["modelID"]);
		_modelDetails = _remoteRankingTuner.GetTunableModelDetails(_rankingModelID);
		if (_modelDetails == null)
		{
			throw new InvalidDataException();
		}
		_staticFeaturesInModel = _remoteRankingTuner.TunableStaticFeaturesInModel(_rankingModelID, RankerTuningConstants.RestrictToLinearModels);
		_dynamicFeaturesInModel = _remoteRankingTuner.TunableDynamicFeaturesInModel(_rankingModelID, RankerTuningConstants.RestrictToLinearModels);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (StaticFeature item in _staticFeaturesInModel)
		{
			if (!hashSet.Contains(item.PID))
			{
				hashSet.Add(item.PID);
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (DynamicFeature item2 in _dynamicFeaturesInModel)
		{
			if (!hashSet2.Contains(item2.PID))
			{
				hashSet2.Add(item2.PID);
			}
		}
		List<StaticFeature> list = new List<StaticFeature>();
		List<DynamicFeature> list2 = new List<DynamicFeature>();
		list = _remoteRankingTuner.TunableStaticFeaturesInDB(includeExotic: false);
		list2 = _remoteRankingTuner.TunableDynamicFeaturesInDB(includeExotic: false);
		foreach (StaticFeature item3 in list)
		{
			if (!hashSet.Contains(item3.PID))
			{
				_staticFeaturesInDB.Add(item3);
			}
		}
		foreach (DynamicFeature item4 in list2)
		{
			if (!hashSet2.Contains(item4.PID))
			{
				_dynamicFeaturesInDB.Add(item4);
			}
		}
		MakeSuggestFeaturesEnableDecision();
	}

	private void MakeSuggestFeaturesEnableDecision()
	{
		List<QuerySet> allQuerySets = _remoteRankingTuner.GetAllQuerySets(_rankingModelID);
		if (allQuerySets.Count == 0)
		{
			_canSuggestFeatures = false;
			return;
		}
		int num = 0;
		foreach (QuerySet item in allQuerySets)
		{
			item.Queries = _remoteRankingTuner.GetQueriesInQuerySet(item.QuerySetId);
			foreach (TuningQuery query in item.Queries)
			{
				int num2 = 0;
				foreach (JudgedDocument document in query.Documents)
				{
					if (document.IsJudged)
					{
						num2++;
					}
				}
				if (num2 > RankerTuningConstants.MinNumQDocsPerQueryForAutoTune)
				{
					num++;
				}
			}
		}
		if (num < RankerTuningConstants.MinNumQueriesForAutoTune)
		{
			_canSuggestFeatures = false;
		}
		else
		{
			_canSuggestFeatures = true;
		}
	}
}
