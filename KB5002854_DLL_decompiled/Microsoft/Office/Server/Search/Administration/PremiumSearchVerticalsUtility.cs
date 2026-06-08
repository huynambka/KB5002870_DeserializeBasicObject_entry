using System;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal static class PremiumSearchVerticalsUtility
{
	internal delegate void VideoResultsWebPageFileUpdateOperationDelegate(SPFile pageFile);

	internal delegate void VideoQueryRuleUpdateOperationDelegate(QueryRule existingRule, SPWeb web, SearchServiceApplicationProxy searchAppProxy);

	private const string VideoRuleIdPropertyName = "__SearchVideoRuleId";

	private const string PublishingWebPagesListIdWebPropertyName = "__PagesListId";

	private const string VideoResultsPageFileName = "videoresults.aspx";

	internal const string UpgradeQueryRuleLocalizationOperationName = "UpgradeQueryRuleLocalization";

	internal const string UpgradeQueryRuleConditionTypeOperationName = "UpgradeQueryRuleConditionType";

	internal static SearchServiceApplicationProxy GetSearchServiceApplicationProxy(SPSite site)
	{
		SearchServiceApplicationProxy result = null;
		try
		{
			result = SearchServiceApplicationProxy.GetProxy(SPServiceContext.GetContext(site)) as SearchServiceApplicationProxy;
		}
		catch (SearchServiceNotFoundException ex)
		{
			ULS.SendTraceTag(1073858u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility GetSearchServiceApplicationProxy could not find search service app proxy due to exception: {0}.", ex.GetType());
		}
		return result;
	}

	internal static void ProvisionVideoRule(SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		QueryRuleCollection queryRules = GetQueryRules(web, searchAppProxy);
		RemoveExistingVideoRule(web, queryRules);
		Source sharePointSource = GetSharePointSource(searchAppProxy, web);
		if (sharePointSource == null)
		{
			throw new NotSupportedException("Cannot provision the video query rule if the SharePoint source does not exist");
		}
		ProvisionVideoRuleCore(web, queryRules, sharePointSource);
	}

	internal static QueryRule GetExistingVideoRule(SPWeb web, QueryRuleCollection queryRules)
	{
		QueryRule queryRule = null;
		Guid result = Guid.Empty;
		object property = web.GetProperty((object)"__SearchVideoRuleId");
		if (property != null)
		{
			string text = property as string;
			if (Guid.TryParse(text, out result) && queryRules.Contains(result))
			{
				queryRule = queryRules[result];
			}
			if (queryRule == null)
			{
				ULS.SendTraceTag(905233u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility: No existing video rule with id {0}.", text);
			}
		}
		return queryRule;
	}

	internal static QueryRuleCollection GetQueryRules(SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAppProxy");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SearchObjectFilter searchObjectFilter = GetSearchObjectFilter(web);
		QueryRuleManager queryRuleManager = new QueryRuleManager(searchAppProxy);
		return queryRuleManager.GetQueryRules(searchObjectFilter);
	}

	internal static Source GetSharePointSource(SearchServiceApplicationProxy searchAppProxy, SPWeb web)
	{
		FederationManager federationManager = new FederationManager(searchAppProxy);
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPWeb, web);
		return federationManager.GetSource(Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89"), owner);
	}

	private static SearchObjectFilter GetSearchObjectFilter(SPWeb web)
	{
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.SPWeb, web);
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(owner);
		searchObjectFilter.IncludeHigherLevel = false;
		return searchObjectFilter;
	}

	private static void ProvisionVideoRuleCore(SPWeb web, QueryRuleCollection queryRules, Source sharePointSource)
	{
		ULS.SendTraceTag(905228u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility ProvisionVideoRule: Creating new video rule.");
		QueryRule queryRule = queryRules.CreateQueryRule(StringResourceManager.GetString(LocStringId.QueryRule_Video), null, null, active: true);
		KeywordCondition keywordCondition = queryRule.QueryConditions.CreateKeywordCondition(new string[1] { "tempterm" }, createdWithSimpleUI: false);
		keywordCondition.ResourceStringName = "VideoQueryConditionKeywords";
		keywordCondition.SubjectTermsOrigin = BoundVariableOrigin.Remainder;
		keywordCondition.MatchingOptions = MatchingOptions.ProperPrefix | MatchingOptions.ProperSuffix;
		Guid guid = new Guid("78B793CE-7956-4669-AA3B-451FC5DEFEBF");
		queryRule.QueryConditions.CreateCommonQueryCondition(guid, createdWithSimpleUI: false);
		CommonlyClickedPropertyCondition commonlyClickedPropertyCondition = queryRule.QueryConditions.CreateCommonlyClickedPropertyCondition("ResultItemType", new List<string> { "15F4277C-4674-45E8-BFBD-D295D168F725" }, createdWithSimpleUI: false);
		commonlyClickedPropertyCondition.Threshold = 0.33;
		queryRule.CreateSourceContextCondition(sharePointSource);
		CreateResultBlockAction createResultBlockAction = (CreateResultBlockAction)queryRule.CreateQueryAction(QueryActionType.CreateResultBlock);
		createResultBlockAction.ResultTitle.ResourceStringName = "VideoResultTitle";
		createResultBlockAction.ResultTitleUrl = string.Format(CultureInfo.InvariantCulture, "videoresults.aspx?k={{{0}}}", new object[1] { "subjectTerms" });
		createResultBlockAction.ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Video_CompactHorizontal.js";
		createResultBlockAction.QueryTransform.QueryTemplate = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { "subjectTerms" });
		createResultBlockAction.QueryTransform.SourceId = guid;
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		queryTransformProperties["RowLimitInterleaved"] = 4;
		queryTransformProperties["HighConfidenceSplit"] = Convert.ToInt32(16.666666666666664);
		createResultBlockAction.QueryTransform.OverrideProperties = queryTransformProperties;
		queryRule.IsSystem = true;
		queryRule.Update(queryRule.IsSystem);
		ULS.SendTraceTag(905230u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility ProvisionVideoRule: successfully created new video rule with id {0}.", queryRule.Id.ToString());
		web.SetProperty((object)"__SearchVideoRuleId", (object)queryRule.Id.ToString());
		web.Update();
		ULS.SendTraceTag(905231u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility ProvisionVideoRule: successfully stored video rule id {0} in web properties.", queryRule.Id.ToString());
	}

	internal static void RemoveExistingVideoRule(SPWeb web, QueryRuleCollection queryRules)
	{
		QueryRule existingVideoRule = GetExistingVideoRule(web, queryRules);
		if (existingVideoRule != null)
		{
			queryRules.RemoveQueryRule(existingVideoRule, removeReadOnly: true);
			ULS.SendTraceTag(905232u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility: Removed previously existing video rule with id {0}.", existingVideoRule.Id.ToString());
		}
	}

	internal static void AddWorkItemToProvisionVideoRule(SPWeb web, string operationType = null)
	{
		web.Site.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), VideoQueryRuleProvisionerJobDefinition.VideoQueryRuleProvisionerWorkItemGuid, web.ID, web.Site.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)web.CurrentUser).ID, (byte[])null, operationType, Guid.Empty);
	}

	internal static void EnsureVideoQueryRuleProvisioner(SPWebApplication webApp)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		VideoQueryRuleProvisionerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<VideoQueryRuleProvisionerJobDefinition>(VideoQueryRuleProvisionerJobDefinition.DefaultTimerJobName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<VideoQueryRuleProvisionerJobDefinition>(VideoQueryRuleProvisionerJobDefinition.VideoQueryRuleProvisionerWorkItemGuid.ToString());
		}
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1073859u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility - EnsureVideoQueryRuleProvisioner: creating new job definition.");
			VideoQueryRuleProvisionerJobDefinition videoQueryRuleProvisionerJobDefinition = new VideoQueryRuleProvisionerJobDefinition(webApp);
			((SPJobDefinition)videoQueryRuleProvisionerJobDefinition).Schedule = (SPSchedule)new SPDailySchedule();
			((SPPersistedObject)videoQueryRuleProvisionerJobDefinition).Update();
			ULS.SendTraceTag(1073860u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility - EnsureVideoQueryRuleProvisioner: new job definition created.");
		}
		else
		{
			ULS.SendTraceTag(1073861u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "PremiumSearchVerticalsUtility - EnsureVideoQueryRuleProvisioner: found existing job definition.");
		}
	}

	internal static bool IsExceptionRecoverable(Exception ex)
	{
		if (!(ex is SearchServiceNotFoundException) && !(ex is TimeoutException) && !(ex is SPEndpointAddressNotFoundException))
		{
			return ex is EndpointNotFoundException;
		}
		return true;
	}

	internal static SPFile GetVideoResultsWebPageFile(SPWeb web)
	{
		SPFile result = null;
		Guid result2 = Guid.Empty;
		if (web.AllProperties.ContainsKey("__PagesListId") && Guid.TryParse(web.AllProperties["__PagesListId"] as string, out result2))
		{
			SPList val = web.Lists[result2];
			if (val != null)
			{
				result = web.GetFile(SPUrlUtility.CombineUrl(val.RootFolder.ServerRelativeUrl, "videoresults.aspx"));
			}
		}
		else
		{
			string text = SPUrlUtility.CombineUrl(web.Url, StringResourceManager.GetString(LocStringId.List_Pages_UrlName));
			result = web.GetFile(SPUrlUtility.CombineUrl(text, "videoresults.aspx"));
		}
		return result;
	}

	internal static void PerformVideoResultsWebPageFileUpdateOperation(SPWeb web, VideoResultsWebPageFileUpdateOperationDelegate operation, string loggingPrefix, string operationDescription)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (operation == null)
		{
			throw new ArgumentNullException("operation");
		}
		try
		{
			SPFile videoResultsWebPageFile = GetVideoResultsWebPageFile(web);
			if (videoResultsWebPageFile == null || !videoResultsWebPageFile.Exists)
			{
				ULS.SendTraceTag(1905811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsUtility {0}: Cannot {1} for video vertical page because it is not found on the web.", loggingPrefix, operationDescription);
				return;
			}
			if ((int)videoResultsWebPageFile.CheckOutType != 2)
			{
				ULS.SendTraceTag(1905812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsUtility {0}: Cannot {1} for video vertical page because it is checked out to {2}.", loggingPrefix, operationDescription, (videoResultsWebPageFile.CheckedOutByUser != null) ? "<PII pageFile.CheckedOutByUser.LoginName>" : "user");
				return;
			}
			if (videoResultsWebPageFile.Item.ParentList.ForceCheckout)
			{
				videoResultsWebPageFile.CheckOut();
			}
			operation(videoResultsWebPageFile);
			if (videoResultsWebPageFile.Item.ParentList.ForceCheckout && (int)videoResultsWebPageFile.CheckOutType != 2)
			{
				videoResultsWebPageFile.CheckIn(string.Empty, (SPCheckinType)1);
			}
			if (videoResultsWebPageFile.Item.ParentList.EnableModeration)
			{
				videoResultsWebPageFile.Approve(string.Empty);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1905813u, ULSCat.msoulscat_SEARCH_Featurization, ex, "PremiumSearchVerticalsUtility {0}: Failed to {1} for video vertical page due to \n{2}, proceed without blocking spweb upgrade.\n Stacktrace: {3}.", loggingPrefix, operationDescription, ex.GetType(), ex.StackTrace);
		}
	}

	internal static void PerformVideoQueryRuleUpdateOperation(SPWeb web, SearchServiceApplicationProxy searchAppProxy, VideoQueryRuleUpdateOperationDelegate operation, string loggingPrefix, string operationDescription)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (operation == null)
		{
			throw new ArgumentNullException("operation");
		}
		try
		{
			if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
			{
				searchAppProxy = GetSearchServiceApplicationProxy(web.Site);
			}
			if ((SPPersistedObject)(object)searchAppProxy != (SPPersistedObject)null)
			{
				QueryRuleCollection queryRules = GetQueryRules(web, searchAppProxy);
				QueryRule existingVideoRule = GetExistingVideoRule(web, queryRules);
				if (existingVideoRule != null)
				{
					operation(existingVideoRule, web, searchAppProxy);
					existingVideoRule.Update(skipReadonlyCheckForSystem: true);
					return;
				}
				ULS.SendTraceTag(2433292u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsUtility {0}: Failed to {1} for video query rule since an existing video rule could not be found, so provisioning a fresh one.", loggingPrefix, operationDescription);
				ProvisionVideoRule(web, searchAppProxy);
			}
			else
			{
				ULS.SendTraceTag(2433293u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsUtility {0}: Failed to {1} for video query rule since no search app proxy can be found. Adding work item to {1} for video query rule at {2} after necessary services are enabled.", loggingPrefix, operationDescription, "<PII web.Url>");
				AddWorkItemToProvisionVideoRule(web, loggingPrefix);
			}
		}
		catch (Exception ex)
		{
			if (IsExceptionRecoverable(ex))
			{
				ULS.SendTraceTag(2433294u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Monitorable, "PremiumSearchVerticalsUtility {0}: Failed to {1} for video query rule due to \n{2}.\nAdding work item to {1} for video query rule at {3} after necessary services are enabled.", loggingPrefix, operationDescription, ex.GetType(), "<PII web.Url>");
				AddWorkItemToProvisionVideoRule(web, loggingPrefix);
			}
			else
			{
				ULS.SendExceptionTag(2433295u, ULSCat.msoulscat_SEARCH_Featurization, ex, "PremiumSearchVerticalsUtility {0}: Failed to {1} for video query rule due to \n{2}, proceed without blocking spweb upgrade.\n Stacktrace: {3}.", loggingPrefix, operationDescription, ex.GetType(), ex.StackTrace);
			}
		}
	}

	internal static void UpgradeQueryRuleLocalization(SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		string text = "UpgradeQueryRuleLocalization";
		ULS.SendTraceTag(2433296u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "ENTER PremiumSearchVerticalsUtility {0}", text);
		PerformVideoQueryRuleUpdateOperation(web, searchAppProxy, UpgradeQueryRuleLocalizationCore, text, "upgrade keywords for localization");
		ULS.SendTraceTag(2433297u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EXIT PremiumSearchVerticalsUtility {0}", text);
	}

	private static void UpgradeQueryRuleLocalizationCore(QueryRule existingRule, SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		KeywordCondition keywordCondition = (KeywordCondition)existingRule.QueryConditions[0];
		keywordCondition.ResourceStringName = "VideoQueryConditionKeywords";
		existingRule.CreateResultBlockActions[0].ResultTitle.ResourceStringName = "VideoResultTitle";
	}

	internal static void UpgradeQueryRuleConditionType(SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		string text = "UpgradeQueryRuleConditionType";
		ULS.SendTraceTag(2433298u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "ENTER PremiumSearchVerticalsUtility {0}", text);
		PerformVideoQueryRuleUpdateOperation(web, searchAppProxy, UpgradeQueryRuleConditionTypeCore, text, "upgrade from generic context condition to source context condition");
		ULS.SendTraceTag(2433299u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EXIT PremiumSearchVerticalsUtility {0}", text);
	}

	private static void UpgradeQueryRuleConditionTypeCore(QueryRule existingRule, SPWeb web, SearchServiceApplicationProxy searchAppProxy)
	{
		Source sharePointSource = GetSharePointSource(searchAppProxy, web);
		if (sharePointSource != null)
		{
			bool isSystem = existingRule.IsSystem;
			if (isSystem)
			{
				existingRule.IsSystem = false;
			}
			existingRule.ContextConditions.Clear();
			existingRule.CreateSourceContextCondition(sharePointSource);
			if (isSystem)
			{
				existingRule.IsSystem = true;
			}
		}
		else
		{
			ULS.SendTraceTag(2433300u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "PremiumSearchVerticalsFeatureReceiver UpgradeQueryRuleConditionTypeCore - Cannot find Local SharePoint Source, so not changing the condition.");
		}
	}
}
