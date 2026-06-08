using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAdapter : Control, IFormDelegateControlSource
{
	private const string pathPropName = "Path";

	private const string listItemIDPropName = "ListItemID";

	private const string inplaceSearchQuery = "InplaceSearchQuery";

	private const string inplaceFullListSearch = "InplaceFullListSearch";

	private const string searchAdapterBoostrapScriptName = "SearchAdapterBootstrap";

	private const string searchRegistrationScriptNamePrefix = "listSearchRegistrationScript_";

	private const string searchPage = "OSSSearchResults.aspx";

	private const string searchClientType = "SiteSearch";

	private const string searchClientFunction = "InplaceListSearch";

	private const string ClientFunctionPropertyName = "ClientFunction";

	private const int MinimumSiteCollectionVersionToShowInlineSearchBox = 15;

	private static bool? prerequisitesPresent;

	private static readonly Guid EnableDynamicGroupsKillSwitch = new Guid("F46C14B1-BE48-4E22-925D-AC53E49FE60C");

	private static readonly Guid RespectListThrottling = new Guid("38fc27f6-1b47-405b-a35b-4ab616391cbf");

	private static bool ShouldShowSearchBox(SPSite site)
	{
		bool flag = true;
		if (!prerequisitesPresent.HasValue)
		{
			try
			{
				string value = SPUtility.MakeBrowserCacheSafeScriptResourceUrl("ProfileBrowserScriptRes.resx");
				prerequisitesPresent = !string.IsNullOrWhiteSpace(value);
			}
			catch (SPException)
			{
				prerequisitesPresent = false;
			}
		}
		return site != null && site.CompatibilityLevel >= 15 && prerequisitesPresent.Value;
	}

	private static void RegisterRequiredStartupScripts(XsltListViewWebPart xlvwp)
	{
		Page page = ((Control)(object)xlvwp).Page;
		if (page != null)
		{
			ScriptLink.RegisterOnDemand(page, "sp.ui.listsearchbox.js", false);
			ScriptLink.RegisterScriptAfterUI(page, "sp.ui.listsearchboxbootstrap.js", false);
		}
	}

	public static string[] GetSearchResults(SPList list, string query, string folderUrl)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		SPWeb parentWeb = list.ParentWeb;
		string text = folderUrl;
		if (string.IsNullOrEmpty(text))
		{
			string text2 = (parentWeb.IsAppWeb ? parentWeb.NonHostHeaderUrl : parentWeb.Url);
			text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
			{
				text2,
				list.RootFolder.Url
			});
		}
		string text3 = SPUrlUtility.CombineUrl(text, "*");
		List<string> list2 = new List<string>();
		KeywordQuery val = new KeywordQuery(list.ParentWeb.Site);
		((Query)val).ClientType = "SiteSearch";
		((Query)val).Properties["ClientFunction"] = "InplaceListSearch";
		if (!SPKillSwitch.IsActivated(EnableDynamicGroupsKillSwitch, "1/6/2017", "EnableDynamicGroups"))
		{
			bool? flag = ((parentWeb.Site.GroupId != Guid.Empty) ? parentWeb.Site.IsPrivateGroup : ((bool?)null));
			if (flag.HasValue && flag.Value)
			{
				((Query)val).Properties["EnableDynamicGroups"] = true;
			}
		}
		((Query)val).Culture = Thread.CurrentThread.CurrentUICulture;
		if (!SPKillSwitch.IsActivated(RespectListThrottling, "7/5/2017", "RespectListThrottling"))
		{
			((Query)val).RowLimit = (list.IsThrottled ? 60 : 500);
		}
		else
		{
			((Query)val).RowLimit = 500;
		}
		((Query)val).TrimDuplicates = false;
		((Query)val).ProcessBestBets = false;
		((Query)val).BypassResultTypes = true;
		((Query)val).EnableInterleaving = false;
		((Query)val).EnableQueryRules = false;
		((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "(path:\"{0}\" OR DocumentLink:\"{1}\" OR ParentLink:\"{2}\") AND ({3})", text, text3, text3, query);
		((Query)val).ResultTypes = (ResultType)1;
		val.SelectProperties.Add("Path");
		val.SelectProperties.Add("ListItemID");
		ResultTableCollection val2 = ((Query)val).Execute();
		ResultTable val3 = val2[(ResultType)1];
		int rowCount = val3.RowCount;
		if (rowCount > 0)
		{
			foreach (DataRow resultRow in val3.ResultRows)
			{
				string text4 = resultRow["ListItemID"] as string;
				if (!string.IsNullOrEmpty(text4))
				{
					list2.Add(text4);
				}
			}
		}
		string[] array = new string[list2.Count];
		list2.CopyTo(array);
		return array;
	}

	private static string SearchForIds(SPList targetList = null, string folderUrl = null)
	{
		string result = null;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "InplaceSearchQuery");
		if (!string.IsNullOrEmpty(value))
		{
			string[] array = null;
			try
			{
				if (SPContext.Current != null && SPContext.Current.List != null)
				{
					targetList = SPContext.Current.List;
				}
				array = GetSearchResults(targetList, value, folderUrl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(889242u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "Exception while trying to retrieve results from the Search service: " + ex.ToString());
			}
			result = ((array == null || array.Length <= 0) ? SPInlineSearch.NoResults : string.Join(",", array));
		}
		return result;
	}

	private static void DetermineIfUpscoped(SPDataSourceView dsView)
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "InplaceFullListSearch");
		if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
		{
			dsView.SelectParametersDictionary[SPInlineSearch.IsUpscoped] = "true";
		}
	}

	private void LogSearchBoxDisplaySLAPI()
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("WebTemplate", SPContext.Current.Web.WebTemplate);
			dictionary.Add("PageTemplate", "ListSearchBox");
			SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4293709u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SLAPI::QueryBoxDisplay--Exception: {0}", ex.ToString());
		}
	}

	private static void RetrieveTaxonomyResults(Dictionary<string, object> adapterInterface, SPField queryField, string queryText)
	{
		ULS.SendTraceTag(21362144u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Start.");
		List<Dictionary<string, object>> list = null;
		if (queryField is TaxonomyField taxonomyField)
		{
			ULS.SendTraceTag(21362145u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Calling taxonomy service.");
			SuggestionsReturnObject suggestionsInternal = TaxonomyInternalService.GetSuggestionsInternal(queryText, Thread.CurrentThread.CurrentUICulture.LCID, taxonomyField.SspId.ToString("D"), taxonomyField.TermSetId.ToString("D"), taxonomyField.AnchorId, isSpanTermStores: false, isSpanTermSets: false, isIncludeUnavailable: false, isIncludeDeprecated: false, isAddTerms: false, isIncludePathData: false, excludeKeyword: false, Guid.Empty);
			ULS.SendTraceTag(21362146u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Taxonomy service code returned.");
			List<SuggestionGroupReturnObject> groups = suggestionsInternal.Groups;
			if (groups != null && groups.Count > 0)
			{
				ULS.SendTraceTag(21362147u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Taxonomy service returned results.");
				foreach (SuggestionGroupReturnObject item in groups)
				{
					List<SuggestionReturnObject> suggestions = item.Suggestions;
					if (suggestions == null || suggestions.Count <= 0)
					{
						continue;
					}
					foreach (SuggestionReturnObject item2 in suggestions)
					{
						if (list == null)
						{
							list = new List<Dictionary<string, object>>();
						}
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["DefaultLabel"] = item2.DefaultLabel;
						dictionary["Id"] = item2.Id;
						dictionary["Paths"] = item2.PathsList;
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPConnectorTaxonomy))
						{
							dictionary["Value"] = item2.DefaultLabel + TaxonomyField.TaxonomyGuidLabelDelimiter + item2.Id.ToString();
						}
						list.Add(dictionary);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(21362176u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Taxonomy service returned no results.");
			}
		}
		else
		{
			ULS.SendTraceTag(21362177u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - field is not of type Taxonomy.");
		}
		if (list != null)
		{
			ULS.SendTraceTag(21362178u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - Obtained some results.");
			adapterInterface["results"] = list;
		}
		ULS.SendTraceTag(21362179u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:RetrieveTaxonomyResults - End.");
	}

	private static Dictionary<string, object> TranslateTaxonomyValueToDictionary(TaxonomyFieldValue taxonomyFieldValue)
	{
		ULS.SendTraceTag(24405915u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValueToDictionary - Start.");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["DefaultLabel"] = taxonomyFieldValue.Label;
		dictionary["Id"] = taxonomyFieldValue.TermGuid;
		dictionary["WssId"] = taxonomyFieldValue.WssId;
		dictionary["Paths"] = null;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPConnectorTaxonomy))
		{
			dictionary["Value"] = taxonomyFieldValue.Label + TaxonomyField.TaxonomyGuidLabelDelimiter + taxonomyFieldValue.TermGuid.ToString();
		}
		ULS.SendTraceTag(24405916u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValueToDictionary - End.");
		return dictionary;
	}

	private static void TranslateTaxonomyValue(Dictionary<string, object> adapterInterface, object queryValue)
	{
		ULS.SendTraceTag(21362180u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Start.");
		Dictionary<string, object> dictionary = null;
		if (queryValue != null)
		{
			if (queryValue is TaxonomyFieldValue taxonomyFieldValue)
			{
				ULS.SendTraceTag(21362181u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Translating single value.");
				dictionary = TranslateTaxonomyValueToDictionary(taxonomyFieldValue);
			}
			else
			{
				ULS.SendTraceTag(24405917u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Attempting multi-value.");
				if (queryValue is TaxonomyFieldValueCollection taxonomyFieldValueCollection)
				{
					ULS.SendTraceTag(24405918u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Multi-value detected, translating.");
					List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
					int count = taxonomyFieldValueCollection.Count;
					ULS.SendTraceTag(24405919u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Collection contains {0} values.", count);
					for (int i = 0; i < count; i = checked(i + 1))
					{
						Dictionary<string, object> item = TranslateTaxonomyValueToDictionary(taxonomyFieldValueCollection[i]);
						list.Add(item);
					}
					dictionary = new Dictionary<string, object>();
					dictionary["Values"] = list;
					ULS.SendTraceTag(24405920u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Multi-value successfully translated.");
				}
				else
				{
					ULS.SendTraceTag(24405921u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Value is not a multi-valued taxonomy value.");
				}
			}
			if (dictionary != null)
			{
				ULS.SendTraceTag(21362183u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Successfully translated value.");
				adapterInterface["results"] = dictionary;
			}
		}
		else
		{
			ULS.SendTraceTag(21362184u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - Null in, null out.");
			adapterInterface["results"] = null;
		}
		ULS.SendTraceTag(21362185u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:TranslateTaxonomyValue - End.");
	}

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
		if (!(objOfInterest is KeyValuePair<object, object> keyValuePair))
		{
			return;
		}
		object key = keyValuePair.Key;
		XsltListViewWebPart val = (XsltListViewWebPart)((key is XsltListViewWebPart) ? key : null);
		object value = keyValuePair.Value;
		SPSite val2 = (SPSite)((value is SPSite) ? value : null);
		if (val != null && val2 != null && ShouldShowSearchBox(val2))
		{
			string qualifier = ((WebPart)val).Qualifier;
			if (!string.IsNullOrEmpty(qualifier))
			{
				RegisterRequiredStartupScripts(val);
				SPPageContentManager.RegisterStartupScript(((Control)(object)val).Page, typeof(SearchAdapter), "SearchAdapterBootstrap", "var g_listSearchBoxInfo = [];");
				SPPageContentManager.RegisterStartupScript(((Control)(object)val).Page, typeof(SearchAdapter), "listSearchRegistrationScript_" + qualifier, string.Format(CultureInfo.InvariantCulture, "\r\n                                                        var listSearchBox{0}_initialParameters = new Object();\r\n                                                        listSearchBox{0}_initialParameters.wpq = \"{0}\";\r\n                                                        listSearchBox{0}_initialParameters.searchBoxConstructor=null;\r\n                                                        listSearchBox{0}_initialParameters.sodKey=null;\r\n                                                        listSearchBox{0}_initialParameters.sodFunc=null;\r\n                                                        listSearchBox{0}_initialParameters.loadInProgress=false;\r\n                                                        listSearchBox{0}_initialParameters.fullSearchSiteUrl=\"{1}\";\r\n                                                        g_listSearchBoxInfo.push(listSearchBox{0}_initialParameters);\r\n                                                        ", new object[2]
				{
					qualifier,
					SPContext.Current.Web.Url
				}));
			}
			LogSearchBoxDisplaySLAPI();
		}
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		SPDataSourceView val = (SPDataSourceView)((objOfInterest is SPDataSourceView) ? objOfInterest : null);
		if (val != null)
		{
			string folderUrl = string.Empty;
			if (val.SelectParametersDictionary.ContainsKey(SPInlineSearch.FolderUrl))
			{
				folderUrl = val.SelectParametersDictionary[SPInlineSearch.FolderUrl];
			}
			string value = SearchForIds(val.List, folderUrl);
			if (!string.IsNullOrEmpty(value))
			{
				val.SelectParametersDictionary[SPInlineSearch.SearchIDsParameter] = value;
				DetermineIfUpscoped(val);
			}
			return;
		}
		ULS.SendTraceTag(21362186u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:OnFormSave - non-list search may have been requested.");
		if (!(objOfInterest is Dictionary<string, object> dictionary))
		{
			return;
		}
		ULS.SendTraceTag(21362187u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:OnFormSave - input/output dictionary available.");
		string text;
		SPField val2;
		if (dictionary.TryGetValue("queryType", out var value2) && !string.IsNullOrWhiteSpace(text = value2 as string) && dictionary.TryGetValue("queryText", out var value3) && dictionary.TryGetValue("queryValue", out var value4) && dictionary.TryGetValue("queryField", out var value5) && (val2 = (SPField)((value5 is SPField) ? value5 : null)) != null)
		{
			ULS.SendTraceTag(21362188u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:OnFormSave - queryType {0}, queryField.ID {1}, queryText available.", text, val2.Id);
			string queryText = (string)value3;
			switch (text)
			{
			case "TaxonomyChoices":
				RetrieveTaxonomyResults(dictionary, val2, queryText);
				break;
			case "TaxonomyValue":
				TranslateTaxonomyValue(dictionary, value4);
				break;
			default:
				ULS.SendTraceTag(21362189u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchAdapter:OnFormSave - invalid queryType {0}.", text);
				break;
			}
		}
	}
}
