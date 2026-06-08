using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExpirationTask
{
	private class ExpirationActionData
	{
		public XmlNode customDataAction;

		public string actionID;

		public string actionType;

		public IExpirationAction action;

		public string actionStageID;

		public ExpirationActionData(XmlNode customDataAction, string actionID, string actionType, IExpirationAction action, string actionStageID)
		{
			this.customDataAction = customDataAction;
			this.actionID = actionID;
			this.actionType = actionType;
			this.action = action;
			this.actionStageID = actionStageID;
		}

		internal ExpirationPostActions RunExpirationAction(SPListItem item, DateTime expireDate)
		{
			IExpirationActionWithPostActions expirationActionWithPostActions = action as IExpirationActionWithPostActions;
			ExpirationPostActions result = BaseExpirationAction.GetDefaultExpirationPostActions(item);
			if (expirationActionWithPostActions != null)
			{
				result = expirationActionWithPostActions.OnExpirationWithPostActions(item, customDataAction, expireDate);
			}
			else
			{
				action.OnExpiration(item, customDataAction, expireDate);
			}
			return result;
		}

		internal void AuditExpirationAction(SPList list, string itemUrl)
		{
			if (actionType == "workflow")
			{
				Utility.WriteItemCustomAuditEvent(list, itemUrl, PolicyResourceManager.Ids.AuditEvent_ProcessingExpiredItem, PolicyResourceManager.Ids.AuditSource_ExpirationPolicy, "<Expiration Action><StartWorkflow>" + actionID + "</StartWorkflow></Expiration Action>");
			}
			else
			{
				Utility.WriteItemCustomAuditEvent(list, itemUrl, PolicyResourceManager.Ids.AuditEvent_ProcessingExpiredItem, PolicyResourceManager.Ids.AuditSource_ExpirationPolicy, "<Expiration Action>" + actionID + "</Expiration Action>");
			}
		}
	}

	private const string ExpirationActionStartIdName = "ExpirationActionStartId";

	private const int maxLoopSize = 200;

	private static readonly Guid RefreshItemBeforeAplyingExpirationActionKillSwitch = new Guid("4e79dd5c-4c2f-4c64-8aad-6b2d806e07eb");

	private static Guid DisableLegacyRetentionKillSwitch = new Guid("FA83EE36-87A4-462C-AC1C-6968DD5376E8");

	internal static bool ShouldDisableLegacyRetentionKillSwitch()
	{
		return !SPKillSwitch.IsActivated(DisableLegacyRetentionKillSwitch, "05/19/2017", "UseDisableLegacyRetentionKillSwitch");
	}

	private ExpirationTask()
	{
	}

	public static void Run()
	{
		ContentIterator ci = new ContentIterator();
		ci.ExecuteSitesProcessingDirect(delegate(SPSiteCollection sites)
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			SPWebApplication val = null;
			try
			{
				val = sites.WebApplication;
				int instanceHandle = ExpirationJobDefinition.PerfmonManager.PerfmonInstanceCreate(((SPPersistedObject)val).Name, ((SPPersistedObject)val).Id);
				ULS.PerfmonInstanceSet(instanceHandle, PCID.DlcRecordsExpired_Total, 0L);
				ULS.PerfmonInstanceSet(instanceHandle, PCID.DlcRecordsExpiredRate_RawFraction, 0L);
				SPMonitoredScope val2 = new SPMonitoredScope("Expiration job duration");
				try
				{
					ci.ProcessSites(sites, delegate(SPSite site)
					{
						Run(site, ci);
					}, delegate(SPSite site, Exception ex)
					{
						ULS.SendTraceTag(8214230u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Expiration catches an exception on site {0}, siteId {1}. The details on the exception: {2}", site.Url, site.ID, ex.ToString());
						ULSEvent.eventDlcPolExpTimerJobFailedSite_ss.Send(site.Url, ex.ToString());
						return false;
					});
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					ExpirationJobDefinition.PerfmonManager.PerfmonInstanceClose(((SPPersistedObject)val).Id);
				}
			}
		});
	}

	internal static void RunInUnlockMode(SPSite site, ContentIterator ci)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPSite val = site;
		bool flag = false;
		string url = site.Url;
		try
		{
			if (site.Archived)
			{
				site.Archived = false;
				flag = true;
				val = new SPSite(site.ID);
				ULS.SendTraceTag(2486662u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "The site {0} is in archived mode. Temporarily unlock it for the Expiration timer job.", url);
			}
			Run(val, ci);
		}
		finally
		{
			if (flag && val != null)
			{
				try
				{
					val.Archived = true;
					val.Close();
					ULS.SendTraceTag(2486663u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "The Expiration timer job for site {0} is done. Lock the site back.", url);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(2486664u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Expiration catches a FileNotFoundException on site {0}. The site might be deleted. The details on the exception: {1}", url, ex.ToString());
				}
			}
		}
	}

	internal static void Run(SPSite site, ContentIterator ci)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Guid siteSubscriptionId = GetSiteSubscriptionId(site);
		ULS.SendTraceTag(8214231u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Running retention policy on siteId: {0}, url: {1}.", site.ID, site.Url);
		HoldSettings holdSettings = new HoldSettings(site);
		List<HoldInfo> allHolds = holdSettings.GetAllHolds();
		bool flag = allHolds.Count > 0;
		if (flag)
		{
			bool queryBasedPreservationEnabled = holdSettings.QueryBasedPreservationEnabled;
			ULS.SendTraceTag(4338696u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; QBE={2} : There are {3} holds in the site.", siteSubscriptionId, site.ID, queryBasedPreservationEnabled, allHolds.Count);
		}
		if (!Expiration.HasExpirationPolicy(site))
		{
			ULS.SendTraceTag(8214232u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Site {0}, Url {1} doesn't have any expiration policy.", site.ID, site.Url);
			if (flag)
			{
				ULS.SendTraceTag(4338697u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}: Site is on hold but there is no preservation list.", siteSubscriptionId, site.ID);
			}
			return;
		}
		SPPolicyRule unifiedRetentionRule = null;
		if (ShouldDisableLegacyRetentionKillSwitch())
		{
			ULS.SendTraceTag(23117836u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; SiteUrl={2}: Check if there is any applicable rule.", siteSubscriptionId, site.ID, site.Url);
			unifiedRetentionRule = GetUnifiedRetentionRuleForSite(site);
		}
		Hashtable globalPolicies = GetGlobalPolicies(site);
		ULS.SendTraceTag(8214233u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Checking expiration policy feature in siteId {0}, url {1}.", site.ID, site.Url);
		PolicyFeature feature = null;
		IPolicyFeature policyFeatureImplementation = PolicyFeature.GetPolicyFeatureImplementation(Expiration.PolicyId, out feature);
		if (feature == null || policyFeatureImplementation == null)
		{
			ULS.SendTraceTag(8214234u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "There is no expiration or policy feature in siteId {0}, url {1}.", site.ID, site.Url);
			return;
		}
		PolicyResourceCollection resourceList = feature.ResourceList;
		Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts = GetOfficialFileHosts(site);
		SPList projectPolicyItemList = GetProjectPolicyItems(site);
		int pmh = ExpirationJobDefinition.PerfmonManager.PerfmonGetInstance(((SPPersistedObject)site.WebApplication).Id);
		SPExecutionTimeCounter executionTimeCounter = GetExecutionTimeCounter();
		if (ci == null)
		{
			ci = new ContentIterator();
		}
		ULS.SendTraceTag(8214235u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing expiration for webs in siteId {0}, url {1}.", site.ID, site.Url);
		ci.ProcessSite(site, delegate(SPWeb web)
		{
			ProcessWeb(site, ci, web, projectPolicyItemList, holdSettings, globalPolicies, resourceList, OfficialFileHosts, pmh, executionTimeCounter, unifiedRetentionRule);
		}, delegate(SPWeb web, Exception e)
		{
			if (e is FileNotFoundException)
			{
				ULS.SendTraceTag(2450450u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Expiration catches a FileNotFoundException on process web {0}. The web might be deleted. The details on the exception: {1}", web.Url, e.ToString());
			}
			else
			{
				ULS.SendTraceTag(8214236u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "There is an exception when processing webId {0}, webUrl {1} on siteId {2}, siteUrl {3}. Exception {4}", web.ID, web.Url, site.ID, site.Url, e.ToString());
				ULSEvent.eventDlcPolExpTimerJobFailedWeb_ss.Send(web.Url, e.ToString());
			}
			return false;
		});
	}

	private static SPExecutionTimeCounter GetExecutionTimeCounter()
	{
		SPMonitoredScope current = SPMonitoredScope.Current;
		SPExecutionTimeCounter result = null;
		if (current != null)
		{
			result = current.GetMonitor<SPExecutionTimeCounter>();
		}
		return result;
	}

	private static SPList GetProjectPolicyItems(SPSite site)
	{
		SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(site);
		if (projectPolicyItemList != null)
		{
			ProjectPolicyItemListUtility.CloseProjectItems(site, projectPolicyItemList);
		}
		return projectPolicyItemList;
	}

	private static Dictionary<Guid, SPOfficialFileHost> GetOfficialFileHosts(SPSite site)
	{
		ICollection<SPOfficialFileHost> officialFileHosts = site.WebApplication.OfficialFileHosts;
		Dictionary<Guid, SPOfficialFileHost> dictionary = new Dictionary<Guid, SPOfficialFileHost>(officialFileHosts.Count);
		foreach (SPOfficialFileHost item in officialFileHosts)
		{
			dictionary.Add(item.UniqueId, item);
		}
		return dictionary;
	}

	private static Hashtable GetGlobalPolicies(SPSite site)
	{
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		PolicyCollection policyList = policyCatalog.PolicyList;
		Hashtable hashtable = new Hashtable();
		if (policyList != null)
		{
			foreach (Policy item in policyList)
			{
				hashtable.Add(item.Id, item);
			}
		}
		return hashtable;
	}

	private static void ProcessWeb(SPSite site, ContentIterator ci, SPWeb web, SPList projectPolicyItemList, HoldSettings holdSettings, Hashtable globalPolicies, PolicyResourceCollection resourceList, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, int pmh, SPExecutionTimeCounter executionTimeCounter, SPPolicyRule unifiedRetentionRule)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		if (!Expiration.HasExpirationPolicy(web))
		{
			return;
		}
		ULS.SendTraceTag(8214237u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing expiration for webId {0}, webUrl {1}, siteId {2}, siteUrl {3}", web.ID, web.Url, site.ID, site.Url);
		if (projectPolicyItemList != null && ((StringDictionary)(object)web.Properties).ContainsKey("ProjectPolicyId"))
		{
			SPListItem projectPolicyItemWithProjectWebGuid = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, web.ID);
			if (projectPolicyItemWithProjectWebGuid == null)
			{
				string text = ((StringDictionary)(object)web.Properties)["ProjectPolicyId"];
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(text);
				SPContentType val2 = site.RootWeb.ContentTypes[val];
				if (val2 != null)
				{
					projectPolicyItemWithProjectWebGuid = ProjectPolicyItemListUtility.AddProjectPolicyItem(projectPolicyItemList, web, val2);
				}
			}
		}
		holdSettings.IsOnHold(web.ServerRelativeUrl, out var applicableHolds, out var bWebUsesQBE, out var _);
		Guid siteSubscriptionId = GetSiteSubscriptionId(site);
		bool queryBasedPreservationEnabled = holdSettings.QueryBasedPreservationEnabled;
		foreach (HoldInfo item in applicableHolds)
		{
			bool flag = !string.IsNullOrEmpty(item.Query);
			if (item.IsHoldInitiatedWeb(web.ServerRelativeUrl))
			{
				if (item.ItemHoldPeriod == 0)
				{
					ULS.SendTraceTag(4338698u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; HoldId={3}; QBE={4}; HasQuery={5} : This is an in-place hold.", siteSubscriptionId, site.ID, web.ID, item.HoldId, queryBasedPreservationEnabled, flag);
				}
				else
				{
					ULS.SendTraceTag(4338699u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; HoldId={3}; QBE={4}; HasQuery={5} : This is a time-based hold.", siteSubscriptionId, site.ID, web.ID, item.HoldId, queryBasedPreservationEnabled, flag);
				}
			}
		}
		web.Lists.IncludeRootFolder = true;
		string webServerRelativeUrl = web.ServerRelativeUrl;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			ProcessWebWithAllowUnsafeUpdates(site, ci, web, globalPolicies, resourceList, OfficialFileHosts, pmh, executionTimeCounter, webServerRelativeUrl, bWebUsesQBE, unifiedRetentionRule);
		});
	}

	private static void ProcessWebWithAllowUnsafeUpdates(SPSite site, ContentIterator ci, SPWeb web, Hashtable globalPolicies, PolicyResourceCollection resourceList, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, int pmh, SPExecutionTimeCounter executionTimeCounter, string webServerRelativeUrl, bool bWebUsesQBE, SPPolicyRule unifiedRetentionRule)
	{
		web.AllowUnsafeUpdates = true;
		ci.ProcessLists(web.Lists, delegate(SPList list)
		{
			ProcessList(site, ci, web, globalPolicies, resourceList, OfficialFileHosts, pmh, executionTimeCounter, list, webServerRelativeUrl, bWebUsesQBE, unifiedRetentionRule);
		}, delegate(SPList list, Exception e)
		{
			ULS.SendTraceTag(8214238u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "There is an exception when processing list {0} in web {1}, webId {2}, site {3}, siteId {4}. Exception: {5}.", list.Title, web.Url, web.ID, site.Url, site.ID, e);
			ULSEvent.eventDlcPolExpTimerJobFailedList_sss.Send(list.Title, web.Url, e.ToString());
			return false;
		});
	}

	private static void ProcessList(SPSite site, ContentIterator ci, SPWeb web, Hashtable globalPolicies, PolicyResourceCollection resourceList, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, int pmh, SPExecutionTimeCounter executionTimeCounter, SPList list, string webServerRelativeUrl, bool bWebUsesQBE, SPPolicyRule unifiedRetentionRule)
	{
		bool flag = PreservationUtility.IsPreservationList(list);
		bool flag2 = ProjectPolicyItemListUtility.IsProjectPolicyItemList(list);
		Dictionary<SPContentTypeId, Policy> dictionary = new Dictionary<SPContentTypeId, Policy>(((SPBaseCollection)list.ContentTypes).Count);
		ListPolicySettings listPolicySettings = new ListPolicySettings(list);
		bool flag3 = ListPolicySettings.IsListPolicyFeatureEnabled(site);
		bool flag4 = (flag3 || flag) && listPolicySettings.UseListPolicy;
		bool prepareListForRecords = false;
		bool prepareListForSendTo = false;
		if (ShouldDisableLegacyRetentionKillSwitch())
		{
			if (unifiedRetentionRule != null && !flag && !flag2)
			{
				ULS.SendTraceTag(23117837u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip processing expiration policy in site {0}, siteId {1}, web {2}, webId {3}, list {4}:{5}. PolicyId:{6}, RuleId:{7} There is an unified retention policy applied to it and it's not preservation or project list.", web.Site.Url, web.Site.ID, web.Url, web.ID, list.Title, list.ID, unifiedRetentionRule.PolicyDefinitionConfigId, unifiedRetentionRule.Identity);
				return;
			}
		}
		else if ((SPComplianceUtility.IsSiteLevelPolicyFlightEnabled(site) || SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(site)) && SPListComplianceItemContainer.HasMarkedPolicy(list))
		{
			return;
		}
		if (flag4)
		{
			if (listPolicySettings.ListPolicyCount <= 0)
			{
				return;
			}
			prepareListForRecords = listPolicySettings.PrepareListForRetentionAction("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record");
			prepareListForSendTo = listPolicySettings.PrepareListForRetentionAction("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink");
		}
		else
		{
			ProcessListContentTypes(globalPolicies, list, ref prepareListForRecords, dictionary, ref prepareListForSendTo);
			if (dictionary.Count == 0)
			{
				return;
			}
		}
		if (prepareListForSendTo || prepareListForRecords)
		{
			Records.ConfigureListFieldsForIPRAndOverlay(list, prepareListForRecords);
		}
		Expiration.EnsureExpirationDateFieldIndexed(list);
		ProcessListItems(ci, web, resourceList, OfficialFileHosts, pmh, executionTimeCounter, list, webServerRelativeUrl, bWebUsesQBE, flag4, listPolicySettings, dictionary, flag, flag3);
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPPolicyClearNextExpiration, new KeyValuePair<string, string>[0]);
		if (expFeature != null && expFeature.Enabled)
		{
			listPolicySettings.ClearNextExpirationDate();
		}
		foreach (Policy value in dictionary.Values)
		{
			value.Dispose();
		}
	}

	private static void ProcessListItems(ContentIterator ci, SPWeb web, PolicyResourceCollection resourceList, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, int pmh, SPExecutionTimeCounter executionTimeCounter, SPList list, string webServerRelativeUrl, bool bWebUsesQBE, bool usesListPolicy, ListPolicySettings listPolicy, Dictionary<SPContentTypeId, Policy> ctPolicies, bool bIsPreservationList, bool isListPolicyFeatureEnabled)
	{
		uint uLoggedExceptions = 0u;
		bool bHoldsEnabledList = Hold.IsHoldEnabled(list);
		int capacity = (usesListPolicy ? listPolicy.ListPolicyCount : ctPolicies.Count);
		Dictionary<string, ExpirationActionData> actionCache = new Dictionary<string, ExpirationActionData>(capacity);
		if (SPComplianceUtility.IsCleanUpExpiredItemsFlightEnabled(list.ParentWeb.Site))
		{
			ProcessItemsByPaging(ci, list, bIsPreservationList, bHoldsEnabledList, isListPolicyFeatureEnabled, usesListPolicy, webServerRelativeUrl, listPolicy, resourceList, ctPolicies, OfficialFileHosts, actionCache, bWebUsesQBE, 10u, uLoggedExceptions, pmh, executionTimeCounter);
			return;
		}
		string strFoldersQuery = GetStrFoldersQuery(list);
		ULS.SendTraceTag(8214239u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing expiration policy in site {0}, siteId {1}, web {2}, webId {3}, list {4}, query {5}.", web.Site.Url, web.Site.ID, web.Url, web.ID, list.Title, strFoldersQuery);
		ci.ProcessListItems(list, strFoldersQuery, fRecursive: true, delegate(SPListItemCollection items)
		{
			ProcessExpiredItems(ci, items, list, fIncludeFolderItems: true, bIsPreservationList, bHoldsEnabledList, isListPolicyFeatureEnabled, usesListPolicy, webServerRelativeUrl, listPolicy, resourceList, ctPolicies, OfficialFileHosts, actionCache, bWebUsesQBE, 10u, uLoggedExceptions, pmh, executionTimeCounter);
		}, delegate(SPListItemCollection items, Exception e)
		{
			ULSEvent.eventDlcPolExpTimerJobFailedList_sss.Send(list.Title, web.Url, e.ToString());
			return false;
		});
		string text = string.Format(CultureInfo.InvariantCulture, "<Where><Leq><FieldRef Name='{0}'/><Value Type='DateTime'><Today/></Value></Leq></Where>{1}", new object[2]
		{
			Expiration.ExpirationDateFieldInternalName,
			ContentIterator.ItemEnumerationOrderByNVPField
		});
		ULS.SendTraceTag(8214240u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing expiration policy in site {0}, siteId {1} web {2}, webId {3}, list {4}, query {5}.", web.Site.Url, web.Site.ID, web.Url, web.ID, list.Title, text);
		ci.ProcessListItems(list, text, fRecursive: true, delegate(SPListItemCollection items)
		{
			ProcessExpiredItems(ci, items, list, fIncludeFolderItems: false, bIsPreservationList, bHoldsEnabledList, isListPolicyFeatureEnabled, usesListPolicy, webServerRelativeUrl, listPolicy, resourceList, ctPolicies, OfficialFileHosts, actionCache, bWebUsesQBE, 10u, uLoggedExceptions, pmh, executionTimeCounter);
		}, delegate(SPListItemCollection items, Exception e)
		{
			ULSEvent.eventDlcPolExpTimerJobFailedList_sss.Send(list.Title, web.Url, e.ToString());
			return false;
		});
	}

	private static void ProcessItemsByPaging(ContentIterator ci, SPList list, bool bIsPreservationList, bool bHoldsEnabledList, bool isListPolicyFeatureEnabled, bool usesListPolicy, string webServerRelativeUrl, ListPolicySettings listPolicy, PolicyResourceCollection resourceList, Dictionary<SPContentTypeId, Policy> ctPolicies, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, Dictionary<string, ExpirationActionData> actionCache, bool bWebUsesQBE, uint uMaxLoggedExceptions, uint uLoggedExceptions, int pmh, SPExecutionTimeCounter executionTimeCounter)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		string listRootFolderProperty = SPComplianceUtility.GetListRootFolderProperty(list, "ExpirationActionStartId");
		int result = 0;
		if (listRootFolderProperty != null && int.TryParse(listRootFolderProperty, out result))
		{
			ULS.SendTraceTag(25449798u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing Expiration process starting from ID {0} on list {1} on web {2}.", result, list.Title, list.ParentWeb.Url);
		}
		else
		{
			ULS.SendTraceTag(25449799u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update starting from beginning on list {0} on web {1}.", list.Title, list.ParentWeb.Url);
			result = 0;
		}
		string query = "<Where><Geq><FieldRef Name='ID' /><Value Type='Integer'>" + result + "</Value></Geq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
		SPQuery val = new SPQuery();
		val.Query = query;
		val.RowLimit = 5000u;
		val.ViewAttributes = "Scope=\"Recursive\"";
		int num = 0;
		uint num2 = 0u;
		string text = "Whole list is not done yet. Will keep processing in next run";
		do
		{
			SPListItemCollection items = list.GetItems(val);
			ProcessExpiredItems(ci, items, list, fIncludeFolderItems: false, bIsPreservationList, bHoldsEnabledList, isListPolicyFeatureEnabled, usesListPolicy, webServerRelativeUrl, listPolicy, resourceList, ctPolicies, OfficialFileHosts, actionCache, bWebUsesQBE, uMaxLoggedExceptions, uLoggedExceptions, pmh, executionTimeCounter);
			val.ListItemCollectionPosition = items.ListItemCollectionPosition;
			num++;
			num2 += Convert.ToUInt32(((SPBaseCollection)items).Count);
			int iD = ((SPItem)items[((SPBaseCollection)items).Count - 1]).ID;
			try
			{
				if (val.ListItemCollectionPosition == null)
				{
					text = "Whole list is finished!";
					SPComplianceUtility.SetListRootFolderProperty(list, "ExpirationActionStartId", "0");
				}
				else
				{
					SPComplianceUtility.SetListRootFolderProperty(list, "ExpirationActionStartId", (iD + 1).ToString());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25449800u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to update ExpirationActionStartId, will not throw exception here. Exception: {0}", ex.Message);
			}
		}
		while (val.ListItemCollectionPosition != null && num < 200);
		ULS.SendTraceTag(25449801u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing expiration action by paging on web {0}. Total items processed: {1}. {2}", list.ParentWeb.Url, num2, text);
	}

	private static string GetStrFoldersQuery(SPList list)
	{
		if (ContentIterator.UseLargeListQuerySemantics(list))
		{
			return string.Format(CultureInfo.InvariantCulture, "<Where><Leq><FieldRef Name='{0}'/><Value Type='DateTime'><Today/></Value></Leq></Where>{1}", new object[2]
			{
				Expiration.ExpirationDateFieldInternalName,
				ContentIterator.ItemEnumerationOrderByNVPField
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "<Where><And><Eq><FieldRef Name='FSObjType'/><Value Type='Integer'>1</Value></Eq><Leq><FieldRef Name='{0}'/><Value Type='DateTime'><Today/></Value></Leq></And></Where>{1}", new object[2]
		{
			Expiration.ExpirationDateFieldInternalName,
			ContentIterator.ItemEnumerationOrderByID
		});
	}

	private static void ProcessListContentTypes(Hashtable globalPolicies, SPList list, ref bool prepareListForRecords, Dictionary<SPContentTypeId, Policy> ctPolicies, ref bool prepareListForSendTo)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			Policy policy = Policy.GetPolicy(val, overwriteStaleSiteCollectionPolicy: false);
			if (policy == null)
			{
				continue;
			}
			if (!policy.IsLocal)
			{
				string id = policy.Id;
				if (!globalPolicies.ContainsKey(id))
				{
					continue;
				}
				Policy policy2 = (Policy)globalPolicies[id];
				PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(policy2);
				if (policyDirtyItemCollection.Init(bCreateIfEmpty: false) && policyDirtyItemCollection.Count > 0)
				{
					continue;
				}
			}
			PolicyItem policyItem = policy.Items[Expiration.PolicyId];
			if (policyItem == null || string.IsNullOrEmpty(policyItem.CustomData))
			{
				policy.Dispose();
				continue;
			}
			prepareListForRecords |= Expiration.PrepareListForRetentionAction(policyItem.CustomData, "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record");
			prepareListForSendTo |= Expiration.PrepareListForRetentionAction(policyItem.CustomData, "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink");
			ctPolicies[val.Id] = policy;
		}
	}

	private static void ProcessExpiredItems(ContentIterator ci, SPListItemCollection items, SPList list, bool fIncludeFolderItems, bool bIsPreservationList, bool bHoldsEnabledList, bool bIsListPolicyFeatureEnabled, bool bUsesListPolicy, string webServerRelativeUrl, ListPolicySettings listPolicy, PolicyResourceCollection resourceList, Dictionary<SPContentTypeId, Policy> ctPolicies, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, Dictionary<string, ExpirationActionData> actionCache, bool bWebUsesQBE, uint uMaxLoggedExceptions, uint uLoggedExceptions, int pmh, SPExecutionTimeCounter executionTimeCounter)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		bool bIsDocLib = (int)list.BaseType == 1;
		SPWeb web = list.ParentWeb;
		string webUrl = web.Url;
		SPSite site = web.Site;
		Guid siteSubscriptionId = GetSiteSubscriptionId(site);
		string contentDatabaseName = ((SPPersistedObject)site.ContentDatabase).Name;
		string siteId = site.ID.ToString();
		string webId = web.ID.ToString();
		SPList preservationList = null;
		ULS.SendTraceTag(8214241u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Process expriation {0} items in list {1}, web {2}, webId {3}, site {4}, siteId {5}.", ((SPBaseCollection)items).Count, list.Title, webUrl, web.ID, site.Url, site.ID);
		bool bUpdateItemExpirationDate = bIsListPolicyFeatureEnabled == ListPolicySettings.GetSavedListPolicyFeatureStatus(site) && listPolicy.ListPolicySystemSetting == listPolicy.UseListPolicy;
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper(fIncludeFolderItems ? "RetentionTask.ProcessExpiredItems(item)" : "RetentionTask.ProcessExpiredItems(item)", 100);
		ci.ProcessItems(items, fIncludeFolderItems, fIterateInReverseOrder: false, monitoredScopeWrapper, delegate(SPListItem item)
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Invalid comparison between Unknown and I4
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_081d: Unknown result type (might be due to invalid IL or missing references)
			//IL_083b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0841: Invalid comparison between Unknown and I4
			//IL_0902: Unknown result type (might be due to invalid IL or missing references)
			//IL_0908: Invalid comparison between Unknown and I4
			if (!SPComplianceUtility.IsCleanUpExpiredItemsFlightEnabled(list.ParentWeb.Site) || (((SPItem)item).Fields.ContainsField(Expiration.ExpirationDateFieldInternalName) && ((SPItem)item)[Expiration.ExpirationDateFieldInternalName] != null && !((DateTime)((SPItem)item)[Expiration.ExpirationDateFieldInternalName] > DateTime.UtcNow)))
			{
				string text = SPUrlUtility.CombineUrl(webServerRelativeUrl, SPResourcePath.GetDecodedUrlOrDefault(item.Path));
				if (fIncludeFolderItems == ((int)item.FileSystemObjectType == 1))
				{
					bool flag = Policy.IsItemExempt(item);
					if (!flag && bHoldsEnabledList)
					{
						flag = Hold.IsItemOnHold(item) || (fIncludeFolderItems && Hold.CheckForItemsOnHold(list, item.Folder));
					}
					if (flag)
					{
						ULS.SendTraceTag(1633775924u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1} because it is exempt from policy or on hold.", text, webUrl);
					}
					else
					{
						if (bWebUsesQBE && !bIsPreservationList)
						{
							if (!PreservationUtility.IsItemEligibleForPreservation(item))
							{
								ULS.SendTraceTag(124888u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1} because it is not eligble to particpate in query based preservation.", text, webUrl);
								return;
							}
							ULS.SendTraceTag(124889u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Preserving a copy of item {4} before retention processing.", siteSubscriptionId, siteId, webId, contentDatabaseName, text);
							if (preservationList == null)
							{
								preservationList = PreservationUtility.EnsurePreservationList(web);
							}
							PreservationUtility.CopyToPreservationList(text, item, preservationList);
						}
						string retentionPolicy = string.Empty;
						ScheduleType scheduleForItem = Expiration.GetScheduleForItem(item);
						object obj = item.Properties["_dlc_policyId"];
						if (bUsesListPolicy)
						{
							string uniquePolicyParentUrl = listPolicy.GetUniquePolicyParentUrl(text, out retentionPolicy);
							if (Expiration.RetentionSourceChanged(item, uniquePolicyParentUrl))
							{
								ULS.SendTraceTag(8214242u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1}, webId {2} because its policy is not updated.", text, webUrl, web.ID);
								return;
							}
							if (string.IsNullOrEmpty(uniquePolicyParentUrl) || string.IsNullOrEmpty(retentionPolicy) || ListPolicySettings.ExemptFromPolicy(retentionPolicy, scheduleForItem))
							{
								ULS.SendTraceTag(1633775925u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1}, webId {2} because its location is exempt from policy.", text, webUrl, web.ID);
								return;
							}
						}
						else
						{
							SPContentType contentType = item.ContentType;
							if (!ctPolicies.TryGetValue(contentType.Id, out var value))
							{
								ULS.SendTraceTag(1633775926u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1} because its content type {2} does not have a policy.", text, webUrl, contentType.Name);
								return;
							}
							PolicyItem policyItem = value?.Items[Expiration.PolicyId];
							if (policyItem != null && Expiration.RetentionSourceChanged(item, policyItem.StaticId))
							{
								ULS.SendTraceTag(8214243u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1}, webId {2} because its policy is not updated.", text, webUrl, web.ID);
								return;
							}
							retentionPolicy = ((policyItem == null) ? string.Empty : policyItem.CustomData);
						}
						using (EventReceiverUtility.GetDisabledEventFiringScope("Retention processing for: " + text))
						{
							XmlNode customDataFormula = null;
							string itemStageXml = string.Empty;
							DateTime? expirationDateForItem = Expiration.GetExpirationDateForItem(item, retentionPolicy, bCachedFormula: false, out itemStageXml, out customDataFormula);
							if (!expirationDateForItem.HasValue || expirationDateForItem > DateTime.Now || string.IsNullOrEmpty(itemStageXml))
							{
								ULS.SendTraceTag(1633775927u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping retention processing for item {0} on web {1} because there is an unprocessed schedule update.", text, webUrl);
								if (bUpdateItemExpirationDate)
								{
									item.Properties[Expiration.ItemRetentionFormulaProperty] = ((customDataFormula != null) ? customDataFormula.OuterXml : string.Empty);
									Expiration.SetExpirationDateForItem(item, expirationDateForItem, bUpdate: true, bUpdateCanFail: true);
								}
								return;
							}
							ExpirationActionData value2 = null;
							if (!actionCache.TryGetValue(itemStageXml, out value2))
							{
								value2 = ParseExpirationAction(itemStageXml, resourceList, OfficialFileHosts, bIsDocLib);
								actionCache[itemStageXml] = value2;
							}
							if (value2 == null)
							{
								ULS.SendTraceTag(1633775928u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Skipping retention processing for item {0} on web {1} because the expiration action could not be retrieved for schedule: {2}", text, webUrl, itemStageXml);
								return;
							}
							ULS.SendTraceTag(1633775929u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Processing retention for item {4}: {5}", siteSubscriptionId, siteId, webId, contentDatabaseName, text, itemStageXml);
							int iD = ((SPItem)item).ID;
							if (!SPKillSwitch.IsActivated(RefreshItemBeforeAplyingExpirationActionKillSwitch, "12/22/2016", "ICM:25700804 Refresh item before aplying expiration action"))
							{
								item = list.GetItemById(iD);
							}
							ExpirationPostActions expirationPostActions = value2.RunExpirationAction(item, expirationDateForItem.Value);
							if ((expirationPostActions & ExpirationPostActions.RefreshItem) == ExpirationPostActions.RefreshItem)
							{
								try
								{
									item = list.GetItemById(iD);
									text = SPUrlUtility.CombineUrl(webServerRelativeUrl, SPResourcePath.GetDecodedUrlOrDefault(item.Path));
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(858863977u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "File {0} could not be retrieved. Exception: {1}", text, ex.Message);
									expirationPostActions = ExpirationPostActions.None;
								}
							}
							ULS.SendTraceTag(1633776176u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Processing retention post actions for item {4}:{5}", siteSubscriptionId, siteId, webId, contentDatabaseName, text, expirationPostActions.ToString());
							if (expirationPostActions != ExpirationPostActions.None && item != null)
							{
								if ((expirationPostActions & ExpirationPostActions.SkipSite) == ExpirationPostActions.SkipSite)
								{
									ci.Cancel = true;
									return;
								}
								SPFile val = null;
								bool flag2 = false;
								if ((expirationPostActions & ExpirationPostActions.UndoCheckOutBeforeUpdate) == ExpirationPostActions.UndoCheckOutBeforeUpdate)
								{
									val = item.File;
									if (Utility.IsFileCheckedOutByUser(val, web.CurrentUser.Sid))
									{
										val.UndoCheckOut();
										flag2 = true;
									}
								}
								DateTime? dateTime = null;
								item.Properties["_dlc_LastRun"] = DateTime.Now.ToString(DateTimeFormatInfo.InvariantInfo);
								if (obj != null)
								{
									item.Properties["_dlc_policyId"] = obj.ToString();
								}
								if ((expirationPostActions & ExpirationPostActions.RecalcExpirationDate) == ExpirationPostActions.RecalcExpirationDate)
								{
									((SPItem)item)[Expiration.ExpirationDateFieldInternalName] = null;
									if (!string.IsNullOrEmpty(value2.actionStageID))
									{
										item.Properties["_dlc_ItemStageId"] = value2.actionStageID;
										dateTime = Expiration.GetExpirationDateForItem(item, retentionPolicy, bCachedFormula: false, out itemStageXml, out customDataFormula);
										item.Properties[Expiration.ItemRetentionFormulaProperty] = ((customDataFormula != null) ? customDataFormula.OuterXml : string.Empty);
										if (dateTime.HasValue)
										{
											((SPItem)item)[Expiration.ExpirationDateFieldInternalName] = dateTime.Value;
										}
									}
								}
								if ((expirationPostActions & ExpirationPostActions.ExemptFromPolicy) == ExpirationPostActions.ExemptFromPolicy)
								{
									((SPItem)item)[Policy.ExemptFieldInternalName] = true;
								}
								if ((expirationPostActions & ExpirationPostActions.Update) == ExpirationPostActions.Update)
								{
									item.SystemUpdate();
								}
								if ((expirationPostActions & ExpirationPostActions.Audit) == ExpirationPostActions.Audit)
								{
									value2.AuditExpirationAction(list, text);
								}
								if ((expirationPostActions & ExpirationPostActions.Recycle) == ExpirationPostActions.Recycle || (expirationPostActions & ExpirationPostActions.Delete) == ExpirationPostActions.Delete)
								{
									ULS.SendTraceTag(4338700u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Processing delete/recycle action for item {4}", siteSubscriptionId, siteId, webId, contentDatabaseName, text);
									val = web.GetFile(SPResourcePath.FromDecodedUrl(text));
									if ((int)item.FileSystemObjectType != 0)
									{
										item = list.GetItemById(iD);
									}
									else if (val != null && (int)val.CheckOutType != 2)
									{
										val.UndoCheckOut();
										item = val.Item;
									}
									if ((expirationPostActions & ExpirationPostActions.Recycle) == ExpirationPostActions.Recycle)
									{
										if (val != null)
										{
											val.Recycle();
										}
										else
										{
											item.Recycle();
										}
									}
									else if ((expirationPostActions & ExpirationPostActions.Delete) == ExpirationPostActions.Delete)
									{
										if (val != null)
										{
											val.Delete();
										}
										else
										{
											((SPItem)item).Delete();
										}
									}
									ULS.SendTraceTag(4338701u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Successfully processed delete/recycle action for item {4}", siteSubscriptionId, siteId, webId, contentDatabaseName, text);
								}
								else if (flag2 && (expirationPostActions & ExpirationPostActions.KeepCheckedOutToSystem) == ExpirationPostActions.KeepCheckedOutToSystem && val != null && (int)val.CheckOutType == 2)
								{
									val.CheckOut();
								}
							}
							ULS.SendTraceTag(4035521u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SiteSubscriptionId={0}; SiteId={1}; WebId={2}; ContentDB={3}: Successfully processed expiration for item {4}:{5}", siteSubscriptionId, siteId, webId, contentDatabaseName, text, expirationPostActions.ToString());
						}
						if (executionTimeCounter != null)
						{
							ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsExpired_Total, 1L);
							ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsExpiredRate_RawFraction, 1L);
							ULS.PerfmonInstanceSet(pmh, PCID.DlcRecordsExpiredRate_RawFractionBase, (long)(executionTimeCounter.ElapsedTime.TotalSeconds * 100.0));
						}
					}
				}
			}
		}, delegate(SPListItem item, Exception e)
		{
			ULS.SendTraceTag(8214272u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to process item {0}, list {1}, web {2}, webId {3}, site {4}, siteId {5}. Exception: {6}.", item.Url, list.Title, web.Url, web.ID, site.Url, site.ID, e);
			if (uLoggedExceptions < uMaxLoggedExceptions)
			{
				ULSEvent.eventDlcPolExpActFailedItem_ss.Send(web.Url + "/" + item.Url, e.ToString());
				uLoggedExceptions++;
			}
			return false;
		});
	}

	internal static Guid GetSiteSubscriptionId(SPSite site)
	{
		Guid result = Guid.Empty;
		if (site.SiteSubscription != null && site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			result = site.SiteSubscription.Id.Id;
		}
		return result;
	}

	private static ExpirationActionData ParseExpirationAction(string retentionXml, PolicyResourceCollection resourceList, Dictionary<Guid, SPOfficialFileHost> OfficialFileHosts, bool bIsDocLib)
	{
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		if (string.IsNullOrEmpty(retentionXml))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(retentionXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("data");
		XmlAttribute xmlAttribute = xmlNode.Attributes["stageId"];
		string actionStageID = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
		XmlNode xmlNode2 = xmlDocument.SelectSingleNode("data" + "/" + "action");
		string value = xmlNode2.Attributes["id"].Value;
		string value2 = xmlNode2.Attributes["type"].Value;
		IExpirationAction expirationAction = null;
		if (value2 == "workflow")
		{
			expirationAction = new WorkflowExpirationAction(value);
		}
		else
		{
			switch (value)
			{
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete":
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin":
				expirationAction = new DeleteItemExpirationAction(value == "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin");
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy":
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove":
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink":
			{
				if (!bIsDocLib)
				{
					break;
				}
				XmlAttribute xmlAttribute2 = xmlNode2.Attributes["destnId"];
				XmlAttribute xmlAttribute3 = xmlNode2.Attributes["destnName"];
				XmlAttribute xmlAttribute4 = xmlNode2.Attributes["destnUrl"];
				string text = ((xmlAttribute2 == null) ? string.Empty : xmlAttribute2.Value);
				Guid key = (string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text));
				SPOfficialFileHost value3 = null;
				if (!OfficialFileHosts.TryGetValue(key, out value3))
				{
					value3 = new SPOfficialFileHost();
					value3.OfficialFileName = xmlAttribute3.Value;
					value3.OfficialFileUrl = new Uri(xmlAttribute4.Value);
				}
				if (value3 != null)
				{
					XmlAttribute xmlAttribute5 = xmlNode2.Attributes["destnExplanation"];
					string text2 = ((xmlAttribute5 == null) ? string.Empty : xmlAttribute5.Value);
					SPOfficialFileHost val = new SPOfficialFileHost(false);
					val.CopyFrom(value3);
					if (!string.IsNullOrEmpty(text2))
					{
						val.Explanation = text2;
					}
					val.Action = (SPOfficialFileAction)((!value.Equals("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy")) ? (value.Equals("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove") ? 1 : 2) : 0);
					expirationAction = new SubmitFileExpirationAction(val);
				}
				break;
			}
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeleteProject":
				expirationAction = new DeleteProjectExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion":
				expirationAction = new EmailNotificationOnProjectDeletionExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip":
				expirationAction = new SkipStageExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record":
				expirationAction = new MakeRecordExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousDrafts":
				expirationAction = new DeletePreviousDraftsExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousVersions":
				expirationAction = new DeletePreviousVersionsExpirationAction();
				break;
			case "Microsoft.Office.RecordsManagement.RecordsRepository.RecordsRepositoryExpirationAction":
				expirationAction = new RecordsRepositoryExpirationAction();
				break;
			default:
			{
				PolicyResource policyResource = resourceList[value];
				if (policyResource == null)
				{
					ULSEvent.eventDlcPolExpActCustomNA_s.Send(value);
					break;
				}
				try
				{
					expirationAction = Utility.CreateInstanceOfType<IExpirationAction>(policyResource.AssemblyName, policyResource.ClassName, fThrowOnError: true, fCacheInstances: false);
				}
				catch (Exception ex)
				{
					ULSEvent.eventDlcPolExpActCustomLoadFailed_ss.Send(policyResource.Id, ex.ToString());
				}
				break;
			}
			}
		}
		if (expirationAction != null)
		{
			return new ExpirationActionData(xmlNode2, value, value2, expirationAction, actionStageID);
		}
		return null;
	}

	private static SPPolicyRule GetUnifiedRetentionRuleForSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(site.RootWeb);
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			return null;
		}
		try
		{
			new Uri(policyCenterUrl);
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(23117838u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy center have ill formatted url {0}. Exception: {1}", policyCenterUrl, ex.ToString());
			return null;
		}
		try
		{
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(policyCenterUrl);
			SPSiteComplianceItemContainer sPSiteComplianceItemContainer = new SPSiteComplianceItemContainer(site);
			Dictionary<int, IEnumerable<PolicyBindingConfig>> dictionary = sPPolicyStore.FindPolicyBindingConfigsByContainer(sPSiteComplianceItemContainer);
			SPPolicyRule sPPolicyRule = null;
			foreach (IEnumerable<PolicyBindingConfig> value in dictionary.Values)
			{
				if (value == null)
				{
					continue;
				}
				foreach (PolicyBindingConfig item in value)
				{
					if (item == null || item.IsExempt || item.Mode != Mode.Enforce)
					{
						continue;
					}
					if (item.PolicyRuleConfigId.HasValue)
					{
						SPPolicyRule sPPolicyRule2 = sPPolicyStore.FindByIdentity<PolicyRuleConfig>(item.PolicyRuleConfigId.Value) as SPPolicyRule;
						if (SPComplianceUtility.IsActiveRetentionRule(sPPolicyRule2))
						{
							sPPolicyRule = sPPolicyRule2;
							break;
						}
						continue;
					}
					SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)sPPolicyStore.GetPolicyDefinition(item.PolicyDefinitionConfigId);
					if (sPPolicyDefinition == null || sPPolicyDefinition.Scenario != PolicyScenario.Hold || sPPolicyDefinition.Mode != Mode.Enforce || !sPPolicyDefinition.Enabled)
					{
						continue;
					}
					if (sPPolicyDefinition.DefaultPolicyRuleConfigId.HasValue)
					{
						SPPolicyRule policyRule = sPPolicyStore.GetPolicyRule(sPPolicyDefinition.DefaultPolicyRuleConfigId.Value);
						if (SPComplianceUtility.IsActiveRetentionRule(policyRule))
						{
							sPPolicyRule = policyRule;
							break;
						}
						continue;
					}
					List<SPPolicyRule> policyRules = sPPolicyStore.GetPolicyRules(item.PolicyDefinitionConfigId);
					foreach (SPPolicyRule item2 in policyRules)
					{
						if (SPComplianceUtility.IsActiveRetentionRule(item2))
						{
							sPPolicyRule = item2;
							break;
						}
					}
				}
			}
			if (sPPolicyRule == null && sPSiteComplianceItemContainer.SupportsAssociation)
			{
				PolicyAssociationConfig policyAssociationConfig = sPPolicyStore.FindPolicyAssociationConfigByContainer(sPSiteComplianceItemContainer);
				if (policyAssociationConfig != null && policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue)
				{
					PolicyDefinitionConfig policyDefinitionConfig = sPPolicyStore.FindByIdentity<PolicyDefinitionConfig>(policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value);
					if (policyDefinitionConfig != null && policyDefinitionConfig.DefaultPolicyRuleConfigId.HasValue && sPPolicyStore.FindByIdentity<PolicyRuleConfig>(policyDefinitionConfig.DefaultPolicyRuleConfigId.Value) is SPPolicyRule sPPolicyRule3 && SPComplianceUtility.IsRetentionRule(sPPolicyRule3))
					{
						sPPolicyRule = sPPolicyRule3;
					}
				}
			}
			return sPPolicyRule;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23117839u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fail to retrieve retention rule for site: {0}, site Id: {1}. Exception: {2}", site.Url, site.ID, ex2.ToString());
			return null;
		}
	}
}
