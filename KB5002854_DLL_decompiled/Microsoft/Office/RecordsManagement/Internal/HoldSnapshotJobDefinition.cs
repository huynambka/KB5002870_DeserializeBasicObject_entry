using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("906EE9BA-6B6F-4919-A126-568368F79539")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class HoldSnapshotJobDefinition : EdiscoverySiteProcessingJobDefinition
{
	private enum ContainerType
	{
		CaseSource = 1,
		HoldSource,
		PolicyHoldSource
	}

	internal const string JobName = "HoldSnapshotJob";

	private static Guid UpdateExemptedHoldKillSwitch = new Guid("3DD3B8C0-79D0-4DA6-833F-4A6E56D77474");

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.HoldSnapshotTimerJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.HoldSnapshotTimerJobDescription);

	public HoldSnapshotJobDefinition()
	{
	}

	public HoldSnapshotJobDefinition(SPWebApplication webApp)
		: base("HoldSnapshotJob", webApp)
	{
	}

	protected override bool ShouldProcessSite(SPSite site)
	{
		if (site.IsReadLocked)
		{
			ULS.SendTraceTag(19206354u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Site {0} is read locked while the action requires read/write. This site is skipped.", site.ID);
			return false;
		}
		return true;
	}

	protected override void FixUpUCCHolds(SPContentDatabase contentDatabase)
	{
		IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(contentDatabase);
		SPComplianceUtility.ProcessPolicySites(policySites, "Fixing up UCC hold", FixUCCHold);
	}

	protected override void UploadPolicyDataToCosmos(SPContentDatabase contentDatabase)
	{
		IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(contentDatabase);
		SPComplianceUtility.ProcessPolicySites(policySites, "Uploading Policy Information from SPO to Cosmos", UploadPolicyDataFromCPC);
	}

	internal void UploadPolicyDataFromCPC(SPSite policySite)
	{
		//IL_0259: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(22298901u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Start uploading CPC Policy data from site {0}.", policySite.Url);
			Guid farmId = Guid.Empty;
			if ((SPPersistedObject)(object)policySite.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)policySite.WebApplication).Farm != (SPPersistedObject)null)
			{
				farmId = ((SPPersistedObject)((SPPersistedObject)policySite.WebApplication).Farm).Id;
			}
			else
			{
				ULS.SendTraceTag(22298902u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData] Farm Id for site {0} could not be found.", policySite.Url);
			}
			Guid subscriptionId = Guid.Empty;
			if (policySite.SiteSubscription != null && policySite.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				subscriptionId = policySite.SiteSubscription.Id.Id;
			}
			else
			{
				ULS.SendTraceTag(22298903u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData] Tenant Id for site {0} could not be found.", policySite.Url);
			}
			SPPolicyStore policyStore = new SPPolicyStore(policySite.Url);
			ContentIterator contentIterator = new ContentIterator();
			ULS.SendTraceTag(22298904u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Start uploading Policy Data.");
			contentIterator.ProcessListItems(policyStore.PolicyDefinitionsList, delegate(SPListItem item)
			{
				Guid policyDefinitionId = new Guid(((SPItem)item)["PolicyDefinitionId"].ToString());
				SPPolicyDefinition sPPolicyDefinition = policyStore.GetSPPolicyDefinition(policyDefinitionId);
				LogPolicyDefinition(sPPolicyDefinition, farmId, subscriptionId);
			}, delegate(SPListItem item, Exception e)
			{
				string text = "Policy Id could not be found";
				if (item != null && ((SPItem)item)["PolicyDefinitionId"] != null)
				{
					text = ((SPItem)item)["PolicyDefinitionId"].ToString();
				}
				ULS.SendTraceTag(22298905u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData] Failed to upload policy definition. Policy ID: {0}, Exception message: {1}", text, e.Message);
				return false;
			});
			ULS.SendTraceTag(22298906u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Complete uploading Policy Data.");
			ULS.SendTraceTag(22298907u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Start uploading Rule Data.");
			contentIterator.ProcessListItems(policyStore.PolicyRulesList, delegate(SPListItem item)
			{
				Guid policyRuleId = new Guid(((SPItem)item)["PolicyRuleId"].ToString());
				SPPolicyRule policyRule = policyStore.GetPolicyRule(policyRuleId, throwIfNull: false);
				LogRuleDefinition(policyRule, farmId, subscriptionId);
			}, delegate(SPListItem item, Exception e)
			{
				string text = "Rule Id could not be found";
				if (item != null && ((SPItem)item)["PolicyRuleId"] != null)
				{
					text = ((SPItem)item)["PolicyRuleId"].ToString();
				}
				ULS.SendTraceTag(22298908u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData] Failed to upload rule definition. Rule Id: {0}, Exception message: {1}", text, e.Message);
				return false;
			});
			ULS.SendTraceTag(22298909u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Complete uploading Rule Data.");
			ULS.SendTraceTag(22298910u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Start uploading Binding(Scope) Data.");
			contentIterator.ProcessListItems(policyStore.PolicyBindingsList, delegate(SPListItem item)
			{
				Guid policyBindingId = new Guid(((SPItem)item)["PolicyBindingId"].ToString());
				SPPolicyBinding sPPolicyBinding = policyStore.GetSPPolicyBinding(policyBindingId);
				LogBindingDefinition(sPPolicyBinding, farmId, subscriptionId);
			}, delegate(SPListItem item, Exception e)
			{
				string text = "Binding Id could not be found";
				if (item != null && ((SPItem)item)["PolicyBindingId"] != null)
				{
					text = ((SPItem)item)["PolicyBindingId"].ToString();
				}
				ULS.SendTraceTag(22298911u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData] Failed to upload binding definition. Binding Id: {0}, Exception message: {1}", text, e.Message);
				return false;
			});
			ULS.SendTraceTag(22298912u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UploadCPCPolicyData] Complete uploading Binding(Scope) Data.");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(22298913u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData][SPException] Fail to upload policy information for policy center {0}. Exception {1}", policySite.Url, ((object)ex2).ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(22298914u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UploadCPCPolicyData][GenericException] Fail to upload policy information for policy center {0}. Exception {1}", policySite.Url, ex3.ToString());
		}
	}

	private static bool ShouldUpdateExemptedHold()
	{
		return !SPKillSwitch.IsActivated(UpdateExemptedHoldKillSwitch, "03/26/2017", "UpdateExemptedHold");
	}

	internal static void FixUCCHold(SPSite policySite)
	{
		//IL_03d5: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(19269665u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[FixingUpUCCHold] Start fixing up UCC hold on site {0}.", policySite.Url);
			SPPolicyStore sPPolicyStore = new SPPolicyStore(policySite.Url);
			if (!SPGlobal.IsSPO)
			{
				return;
			}
			foreach (Workload sPWorkLoad in SPComplianceUtility.SPWorkLoads)
			{
				List<SPPolicyBinding> policyBindings = sPPolicyStore.GetPolicyBindings(sPWorkLoad);
				if (policyBindings == null)
				{
					ULS.SendTraceTag(22573069u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[FixingUpUCCHold] There is no binding in workload {0}.", sPWorkLoad.ToString());
					continue;
				}
				List<SPPolicyBinding> list = policyBindings.Where((SPPolicyBinding b) => !b.IsExempt && b.Mode == Mode.Enforce && (b.Scope.StartsWith("1;Web;") || b.Scope.StartsWith("1;Site;"))).ToList();
				List<SPPolicyBinding> list2 = null;
				if (ShouldUpdateExemptedHold())
				{
					list2 = policyBindings.Where((SPPolicyBinding b) => b.IsExempt && b.Mode == Mode.Enforce && b.Scope.StartsWith("1;Site;")).ToList();
				}
				List<SPPolicyBinding> list3 = policyBindings.Where((SPPolicyBinding b) => !b.IsExempt && b.Mode == Mode.Enforce && b.Scope == "All").ToList();
				Dictionary<Guid, List<string>> dictionary = new Dictionary<Guid, List<string>>();
				Dictionary<Guid, List<string>> dictionary2 = new Dictionary<Guid, List<string>>();
				Dictionary<Guid, List<SPPolicyBinding>> dictionary3 = new Dictionary<Guid, List<SPPolicyBinding>>();
				if (list3 != null)
				{
					foreach (SPPolicyBinding item in list3)
					{
						if (!dictionary3.ContainsKey(item.PolicyDefinitionConfigId))
						{
							dictionary3.Add(item.PolicyDefinitionConfigId, new List<SPPolicyBinding> { item });
						}
						else
						{
							dictionary3[item.PolicyDefinitionConfigId].Add(item);
						}
					}
				}
				if (list != null)
				{
					foreach (SPPolicyBinding item2 in list)
					{
						if (!dictionary.ContainsKey(item2.PolicyDefinitionConfigId))
						{
							dictionary.Add(item2.PolicyDefinitionConfigId, new List<string> { item2.Scope });
						}
						else
						{
							dictionary[item2.PolicyDefinitionConfigId].Add(item2.Scope);
						}
					}
				}
				if (ShouldUpdateExemptedHold() && list2 != null)
				{
					foreach (SPPolicyBinding item3 in list2)
					{
						if (!dictionary2.ContainsKey(item3.PolicyDefinitionConfigId))
						{
							dictionary2.Add(item3.PolicyDefinitionConfigId, new List<string> { item3.Scope });
						}
						else
						{
							dictionary2[item3.PolicyDefinitionConfigId].Add(item3.Scope);
						}
					}
				}
				try
				{
					FixTenantLevelHold(sPPolicyStore, dictionary3);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24786268u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC tenant holds for policy center {0}, workload {1}. Exception {2}", policySite.Url, sPWorkLoad.ToString(), ex.ToString());
				}
				try
				{
					FixSiteLevelUCCHold(sPPolicyStore, dictionary);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(24786269u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC tenant holds for policy center {0}, workload {1}. Exception {2}", policySite.Url, sPWorkLoad.ToString(), ex2.ToString());
				}
				if (ShouldUpdateExemptedHold())
				{
					try
					{
						FixSiteLevelUCCHoldForExempt(sPPolicyStore, dictionary2);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(36741533u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC site exempted holds for policy center {0}, workload {1}. Exception {2}", policySite.Url, sPWorkLoad.ToString(), ex3.ToString());
					}
				}
			}
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(19269702u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC holds for policy center {0}. Exception {1}", policySite.Url, ((object)ex5).ToString());
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(19269703u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][GenericException] Fail to fix UCC holds for policy center {0}. Exception {1}", policySite.Url, ex6.ToString());
		}
	}

	private static void FixSiteLevelUCCHold(SPPolicyStore policyStore, Dictionary<Guid, List<string>> policyBindingDict)
	{
		//IL_00fd: Expected O, but got Unknown
		SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policyStore.PolicyStoreWeb.Site.ContentDatabase);
		Guid id = policyStore.PolicyStoreWeb.Site.SiteSubscription.Id.Id;
		foreach (Guid key in policyBindingDict.Keys)
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)policyStore.GetPolicyDefinition(key);
			if (!sPPolicyDefinition.Enabled || sPPolicyDefinition.Mode != Mode.Enforce || (sPPolicyDefinition.Scenario != PolicyScenario.Hold && sPPolicyDefinition.Scenario != PolicyScenario.CaseHold))
			{
				continue;
			}
			List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(key);
			SPPolicyRule holdRule = GetHoldRule(policyRules);
			if (holdRule == null)
			{
				continue;
			}
			List<string> list = policyBindingDict[key];
			foreach (string item in list)
			{
				ComplianceItemContainer complianceItemContainer = sPComplianceServiceProvider.GetComplianceItemContainer(id.ToString(), item);
				if (complianceItemContainer is SPSiteComplianceItemContainer || complianceItemContainer is SPWebComplianceItemContainer)
				{
					try
					{
						complianceItemContainer.AddPolicy(sPPolicyDefinition, holdRule.Rule);
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(24786270u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC holds for policy center {0}. Exception {1}", policyStore.ComplianceUrl.AbsolutePath, ((object)ex2).ToString());
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(24786271u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][GenericException] Fail to fix UCC holds for policy center {0}. Exception {1}", policyStore.ComplianceUrl.AbsolutePath, ex3.ToString());
					}
				}
			}
		}
	}

	private static void FixSiteLevelUCCHoldForExempt(SPPolicyStore policyStore, Dictionary<Guid, List<string>> policyBindingDict)
	{
		//IL_0105: Expected O, but got Unknown
		SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policyStore.PolicyStoreWeb.Site.ContentDatabase);
		Guid id = policyStore.PolicyStoreWeb.Site.SiteSubscription.Id.Id;
		foreach (Guid key in policyBindingDict.Keys)
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)policyStore.GetPolicyDefinition(key);
			if (!sPPolicyDefinition.Enabled || sPPolicyDefinition.Mode != Mode.Enforce || (sPPolicyDefinition.Scenario != PolicyScenario.Hold && sPPolicyDefinition.Scenario != PolicyScenario.CaseHold))
			{
				continue;
			}
			List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(key);
			SPPolicyRule holdRule = GetHoldRule(policyRules);
			if (holdRule == null)
			{
				continue;
			}
			List<string> list = policyBindingDict[key];
			foreach (string item in list)
			{
				ComplianceItemContainer complianceItemContainer = sPComplianceServiceProvider.GetComplianceItemContainer(id.ToString(), item);
				if (complianceItemContainer is SPSiteComplianceItemContainer || complianceItemContainer is SPWebComplianceItemContainer)
				{
					try
					{
						complianceItemContainer.IsExempt = true;
						complianceItemContainer.AddPolicy(sPPolicyDefinition, holdRule.Rule);
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(36741534u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][SPException] Fail to fix UCC holds for policy center {0}. Exception {1}", policyStore.ComplianceUrl.AbsolutePath, ((object)ex2).ToString());
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(36741535u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[FixingUpUCCHold][GenericException] Fail to fix UCC holds for policy center {0}. Exception {1}", policyStore.ComplianceUrl.AbsolutePath, ex3.ToString());
					}
				}
			}
		}
	}

	private static void FixTenantLevelHold(SPPolicyStore policyStore, Dictionary<Guid, List<SPPolicyBinding>> policyBindingDict)
	{
		SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policyStore.PolicyStoreWeb.Site.ContentDatabase);
		SPSiteSubscription siteSubscription = policyStore.PolicyStoreWeb.Site.SiteSubscription;
		if (siteSubscription == null)
		{
			return;
		}
		string text = siteSubscription.Id.Id.ToString();
		ULS.SendTraceTag(22573070u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[FixingUpTenantLevelHold] Looking for missing hold in tenant {0}", text);
		foreach (Guid policyId in policyBindingDict.Keys)
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)policyStore.GetPolicyDefinition(policyId);
			if (!sPPolicyDefinition.Enabled || sPPolicyDefinition.Mode != Mode.Enforce || sPPolicyDefinition.Scenario != PolicyScenario.Hold)
			{
				continue;
			}
			List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(policyId);
			SPPolicyRule tenantHoldRule = GetTenantHoldRule(policyRules);
			if (tenantHoldRule == null)
			{
				continue;
			}
			foreach (SPPolicyBinding item in policyBindingDict[policyId])
			{
				try
				{
					TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
					HoldInfo holdInfo = tenantHoldSettings.GetWorkLoadHolds(SPTenantComplianceItemContainer.GetHoldWorkLoad(item.Workload)).FirstOrDefault((HoldInfo h) => h.HoldId == policyId);
					if (holdInfo == null)
					{
						ComplianceItemContainer complianceItemContainer = sPComplianceServiceProvider.GetComplianceItemContainer(text, item.Scope, item.Workload, item.IsExempt);
						if (complianceItemContainer != null)
						{
							ULSCat msoulscat_DLC_Policy = ULSCat.msoulscat_DLC_Policy;
							object[] array = new object[3]
							{
								text,
								item.Workload.ToString(),
								null
							};
							Guid guid = policyId;
							array[2] = guid.ToString();
							ULS.SendTraceTag(22573071u, msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[FixingUpTenantLevelHold] Updating hold for tenant {0}, workload {1}, HoldId {2}", array);
							complianceItemContainer.AddPolicy(sPPolicyDefinition, tenantHoldRule.Rule);
						}
					}
				}
				catch (Exception ex)
				{
					ULSCat msoulscat_DLC_Policy2 = ULSCat.msoulscat_DLC_Policy;
					object[] array2 = new object[4]
					{
						text,
						item.Workload.ToString(),
						null,
						null
					};
					Guid guid2 = policyId;
					array2[2] = guid2.ToString();
					array2[3] = ex.ToString();
					ULS.SendTraceTag(22573072u, msoulscat_DLC_Policy2, ULSTraceLevel.Unexpected, "[FixingUpTenantLevelHold] Fail to update hold for tenant {0}, workload {1}, HoldId {2}. Exception: {3}", array2);
				}
			}
		}
	}

	protected override bool ShouldProcessWeb(SPWeb web)
	{
		if (string.IsNullOrWhiteSpace(web.WebTemplate) || !web.WebTemplate.Equals("EDISC", StringComparison.InvariantCultureIgnoreCase) || web.Configuration != 1)
		{
			return false;
		}
		return true;
	}

	protected override void ProcessWeb(SPWeb web, SPJobState jobState)
	{
		//IL_0231: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected I4, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected I4, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		SPSite site = web.Site;
		Guid iD = site.ID;
		Case obj = new Case(web);
		Guid guid = Guid.Empty;
		Guid iD2 = web.ID;
		if (site.SiteSubscription != null && site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			guid = site.SiteSubscription.Id.Id;
		}
		try
		{
			foreach (Source source2 in obj.Sources)
			{
				Guid empty = Guid.Empty;
				int num = 1;
				int sourceTypeCode = GetSourceTypeCode(source2);
				int itemId = source2.ItemId;
				Guid siteId = source2.SiteId;
				Guid webId = source2.WebId;
				string text = (source2.IsMailbox ? source2.ContainerId : string.Empty);
				string text2 = (source2.IsMailbox ? source2.DisplayId : string.Empty);
				int num2 = (int)source2.PreservationStatusTyped;
				Guid empty2 = Guid.Empty;
				EDiscoveryHoldSnapshotLog val = new EDiscoveryHoldSnapshotLog(guid, iD, iD2, num, empty, sourceTypeCode, itemId, siteId, webId, text, num2, text2, empty2);
				SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
			}
			foreach (SourceGroup sourceGroup in obj.SourceGroups)
			{
				foreach (SourceHoldInfo item in Utility.GetSourceHoldInfo(obj, sourceGroup))
				{
					Source source = item.Source;
					Guid holdId = sourceGroup.HoldId;
					int num3 = 2;
					int sourceTypeCode2 = GetSourceTypeCode(source);
					int itemId2 = source.ItemId;
					Guid siteId2 = source.SiteId;
					Guid webId2 = source.WebId;
					string text3 = (source.IsMailbox ? source.ContainerId : string.Empty);
					int num4 = (int)item.HoldPreservationStatus;
					string text4 = (source.IsMailbox ? source.DisplayId : string.Empty);
					Guid empty3 = Guid.Empty;
					EDiscoveryHoldSnapshotLog val2 = new EDiscoveryHoldSnapshotLog(guid, iD, iD2, num3, holdId, sourceTypeCode2, itemId2, siteId2, webId2, text3, num4, text4, empty3);
					SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val2);
				}
			}
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(17970466u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[HoldSnapshotJob] [SPQueryThrottledException] Failed to process web. WebId: {0}. Site Id: {1}. Exception: {2}", web.ID, iD, ex2);
		}
	}

	private List<SPPolicyRule> GetRecycleRules(List<SPPolicyRule> rules)
	{
		List<SPPolicyRule> list = new List<SPPolicyRule>();
		foreach (SPPolicyRule rule in rules)
		{
			IList<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> actions = rule.Rule.Actions;
			if (actions[0] is SPRecycleAction)
			{
				list.Add(rule);
			}
		}
		return list;
	}

	private int RestoreFromAssociationScope(string scope, SPSiteSubscription siteSub, SPSite policySite, bool isFoldersOnly, out int totalScopeItemsFailed)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		string key = "ip_LastProcessedSiteId";
		int num = 500;
		int num2 = 0;
		totalScopeItemsFailed = 0;
		try
		{
			if (scope == "All" || scope.Contains("#"))
			{
				string text = null;
				if (scope == "All")
				{
					text = (((StringDictionary)(object)policySite.RootWeb.Properties).ContainsKey(key) ? ((StringDictionary)(object)policySite.RootWeb.Properties)[key] : null);
				}
				SPSiteQuery val = new SPSiteQuery(policySite.WebApplication);
				val.SiteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(siteSub.Id);
				if (scope == "All")
				{
					val.TemplateId = 21;
				}
				else
				{
					switch (scope)
					{
					case "STS#0":
						val.TemplateId = 1;
						break;
					case "ENTERWIKI#0":
						val.TemplateId = 56;
						break;
					case "BLANKINTERNETCONTAINER#0":
						val.TemplateId = 52;
						break;
					case "COMMUNITY#0":
						val.TemplateId = 62;
						break;
					case "DEV#0":
						val.TemplateId = 95;
						break;
					case "PROJECTSITE#0":
						val.TemplateId = 6115;
						break;
					case "BLOG#0":
						val.TemplateId = 9;
						break;
					}
				}
				if (!val.TemplateId.HasValue)
				{
					return 0;
				}
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(';');
					if (array.Length == 2)
					{
						if (Guid.TryParse(array[0], out var result))
						{
							val.SiteIdStart = result;
						}
						if (Guid.TryParse(array[1], out var result2))
						{
							val.DatabaseIdStart = result2;
						}
					}
				}
				val.PageSize = 1000u;
				SPSiteInfoCollection val2 = val.Execute();
				int num3 = 0;
				foreach (SPSiteInfo item in val2)
				{
					int num4 = 0;
					int totalSiteItemsFailed = 0;
					try
					{
						SPSite val3 = new SPSite(item.SiteId);
						try
						{
							num4 = RestoreFromSite(val3, isFoldersOnly, out totalSiteItemsFailed);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20322180u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fail to restore from site {0}, url {1}. Skip the site. Exception {2}", val3.ID, val3.Url, ex.ToString());
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
						num3++;
						if (num3 == num && scope == "All")
						{
							string value = $"{item.SiteId};{item.DatabaseId}";
							if (((StringDictionary)(object)policySite.RootWeb.Properties).ContainsKey(key))
							{
								((StringDictionary)(object)policySite.RootWeb.Properties)[key] = value;
							}
							else
							{
								((StringDictionary)(object)policySite.RootWeb.Properties).Add(key, value);
							}
							policySite.RootWeb.Properties.Update();
							num3 = 0;
						}
						num2 += num4;
						totalScopeItemsFailed += totalSiteItemsFailed;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20322181u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fail to open site {0}, url {1}. Skip the site. Exception {2}", item.SiteId, item.Path, ex2.ToString());
					}
				}
				if (scope == "All")
				{
					if (((StringDictionary)(object)policySite.RootWeb.Properties).ContainsKey(key))
					{
						((StringDictionary)(object)policySite.RootWeb.Properties)[key] = string.Empty;
					}
					else
					{
						((StringDictionary)(object)policySite.RootWeb.Properties).Add(key, string.Empty);
					}
					policySite.RootWeb.Properties.Update();
				}
			}
			else
			{
				SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policySite.ContentDatabase);
				ComplianceItemContainer complianceItemContainer = sPComplianceServiceProvider.GetComplianceItemContainer(siteSub.Id.Id.ToString(), scope);
				if (complianceItemContainer is SPSiteComplianceItemContainer)
				{
					SPSiteComplianceItemContainer sPSiteComplianceItemContainer = complianceItemContainer as SPSiteComplianceItemContainer;
					SPSite site = sPSiteComplianceItemContainer.Site;
					try
					{
						num2 = RestoreFromSite(site, isFoldersOnly, out totalScopeItemsFailed);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(20322182u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Fail to restore from site {0}, url {1}. Skip the site. Exception {2}", site.ID, site.Url, ex3.ToString());
					}
					sPSiteComplianceItemContainer?.Dispose();
				}
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20322183u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Fail to restore for scope {0}, policy center {1} Skip this scope. Exception {2}", scope, policySite.Url, ex4.ToString());
		}
		return num2;
	}

	private int RestoreFromSite(SPSite site, bool foldersOnly, out int totalSiteItemsFailed)
	{
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		int num = 0;
		totalSiteItemsFailed = 0;
		SPRecycleBinItemCollection recycleBin = site.RecycleBin;
		if (recycleBin == null)
		{
			return 0;
		}
		List<SPRecycleBinItem> list = new List<SPRecycleBinItem>();
		foreach (SPRecycleBinItem item in (SPBaseCollection)recycleBin)
		{
			SPRecycleBinItem val = item;
			if (!(((SPPrincipal)val.DeletedBy).LoginName == "SHAREPOINT\\system") || !(val.DeletedDate > Convert.ToDateTime("2016/09/12")) || !(foldersOnly ? (val.DeletedDate < Convert.ToDateTime("2016/10/10")) : (val.DeletedDate < Convert.ToDateTime("2016/10/01"))))
			{
				continue;
			}
			if (foldersOnly)
			{
				if ((int)val.ItemType != 5)
				{
					continue;
				}
			}
			else if ((int)val.ItemType != 3 && (int)val.ItemType != 1 && (int)val.ItemType != 5)
			{
				continue;
			}
			list.Add(val);
		}
		foreach (SPRecycleBinItem item2 in list)
		{
			try
			{
				ULS.SendTraceTag(17970465u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Restoring item {0}, item type {1}, webId {2}, siteId {3}, site Url {4}", item2.ID, item2.ItemType, item2.WebId, site.ID, site.Url);
				if ((int)item2.ItemType == 5)
				{
					ULS.SendTraceTag(17970498u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Restoring folder {0}, webId {1}, siteId {2}, site Url {3}", item2.ID, item2.WebId, site.ID, site.Url);
					Guid[] array = new Guid[1] { item2.ID };
					site.RecycleBin.Restore(array, false, true, false);
					ULS.SendTraceTag(17970467u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully restoring folder {0}, webId {1}, siteId {2}, site Url {3}", item2.ID, item2.WebId, site.ID, site.Url);
				}
				else
				{
					item2.Restore();
				}
				num++;
			}
			catch (Exception ex)
			{
				totalSiteItemsFailed++;
				ULS.SendTraceTag(17970462u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RestoreFailure]Fail to restore item {0}, item type {1}, webId {2}, siteId {3}, site Url {4}. Exception {5}", item2.ID, item2.ItemType, item2.WebId, site.ID, site.Url, ex.ToString());
			}
		}
		return num;
	}

	private void AnalyzeAssocitation(SPPolicyStore policyStore, SPPolicyAssociation association, out DateTime backDate, out string spFieldName)
	{
		backDate = DateTime.MinValue;
		spFieldName = string.Empty;
		Guid? defaultPolicyDefinitionConfigId = association.DefaultPolicyDefinitionConfigId;
		if (!defaultPolicyDefinitionConfigId.HasValue)
		{
			return;
		}
		SPPolicyDefinition sPPolicyDefinition = policyStore.GetSPPolicyDefinition(defaultPolicyDefinitionConfigId.Value);
		Guid guid = (sPPolicyDefinition.DefaultPolicyRuleConfigId.HasValue ? sPPolicyDefinition.DefaultPolicyRuleConfigId.Value : Guid.Empty);
		if (guid == Guid.Empty)
		{
			return;
		}
		List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(defaultPolicyDefinitionConfigId.Value);
		if (policyRules == null)
		{
			return;
		}
		List<SPPolicyRule> recycleRules = GetRecycleRules(policyRules);
		if (recycleRules == null || recycleRules.Count == 0 || recycleRules.Count > 1 || recycleRules[0].Identity != guid)
		{
			return;
		}
		SPPolicyRule sPPolicyRule = recycleRules[0];
		if (sPPolicyRule.Rule.Condition is QueryPredicate queryPredicate)
		{
			GreaterThanPredicate greaterThanPredicate = queryPredicate.SubCondition as GreaterThanPredicate;
			string propertyName = string.Empty;
			int value = int.MinValue;
			if (greaterThanPredicate != null)
			{
				propertyName = greaterThanPredicate.Property.Name;
				value = (int)greaterThanPredicate.Value.ParsedValue;
			}
			SPSearchComplianceItemPagedReader.GetBackDate(propertyName, value, out backDate, out spFieldName);
		}
	}

	private static SPPolicyRule GetHoldRule(List<SPPolicyRule> rules)
	{
		foreach (SPPolicyRule rule in rules)
		{
			if (rule.Enabled && rule.Mode == Mode.Enforce && SPComplianceUtility.IsHoldRule(rule.Rule))
			{
				return rule;
			}
		}
		return null;
	}

	private static SPPolicyRule GetTenantHoldRule(List<SPPolicyRule> rules)
	{
		foreach (SPPolicyRule rule in rules)
		{
			if (rule.Enabled && rule.Mode == Mode.Enforce && rule.Rule != null && !SPComplianceUtility.IsTagBasedRule(rule.Rule) && !SPComplianceUtility.IsApplyTagRule(rule.Rule))
			{
				bool legacyRule = false;
				RetentionComplianceAction complianceRetentionAction = SPComplianceUtility.GetComplianceRetentionAction(rule.Rule, out legacyRule);
				if (!legacyRule && (complianceRetentionAction == RetentionComplianceAction.Keep || complianceRetentionAction == RetentionComplianceAction.KeepAndDelete))
				{
					return rule;
				}
			}
		}
		return null;
	}

	private void LogPolicyDefinition(SPPolicyDefinition policyDefinition, Guid farmId, Guid subscriptionId)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (policyDefinition != null)
		{
			string text = ((policyDefinition.Name != null) ? policyDefinition.Name : string.Empty);
			string text2 = ((policyDefinition.Comment != null) ? policyDefinition.Comment : string.Empty);
			string text3 = ((policyDefinition.CreatedBy != null) ? policyDefinition.CreatedBy : string.Empty);
			string text4 = ((policyDefinition.LastModifiedBy != null) ? policyDefinition.LastModifiedBy : string.Empty);
			string text5 = ((policyDefinition.CanonicalId != null) ? policyDefinition.CanonicalId : string.Empty);
			PolicyDefinitionLog val = new PolicyDefinitionLog(farmId, subscriptionId, policyDefinition.Identity, text, (int)policyDefinition.Workload, policyDefinition.Mode_Client, policyDefinition.Version_Client, policyDefinition.Enabled, policyDefinition.Scenario_Client, policyDefinition.WhenCreatedUTC_Client, policyDefinition.WhenChangedUTC_Client, text2, text3, text4, policyDefinition.Priority, text5, policyDefinition.DefaultPolicyRuleConfigId_Client, policyDefinition.Source_Client);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private void LogRuleDefinition(SPPolicyRule ruleDefinition, Guid farmId, Guid subscriptionId)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (ruleDefinition != null)
		{
			string text = ((ruleDefinition.Name != null) ? ruleDefinition.Name : string.Empty);
			string text2 = ((ruleDefinition.Comment != null) ? ruleDefinition.Comment : string.Empty);
			string text3 = ((ruleDefinition.CreatedBy != null) ? ruleDefinition.CreatedBy : string.Empty);
			string text4 = ((ruleDefinition.LastModifiedBy != null) ? ruleDefinition.LastModifiedBy : string.Empty);
			string text5 = ((ruleDefinition.RuleBlob != null) ? ruleDefinition.RuleBlob : string.Empty);
			PolicyRuleDefinitionLog val = new PolicyRuleDefinitionLog(farmId, subscriptionId, ruleDefinition.PolicyDefinitionConfigId, ruleDefinition.Identity, text, (int)ruleDefinition.Workload, ruleDefinition.Mode_Client, ruleDefinition.Version_Client, ruleDefinition.Enabled, ruleDefinition.Scenario_Client, ruleDefinition.WhenCreatedUTC_Client, ruleDefinition.WhenChangedUTC_Client, text2, text3, text4, ruleDefinition.Priority, text5, ruleDefinition.Source_Client);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private void LogBindingDefinition(SPPolicyBinding bindingDefinition, Guid farmId, Guid subscriptionId)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (bindingDefinition != null)
		{
			string text = ((bindingDefinition.Name != null) ? bindingDefinition.Name : string.Empty);
			string text2 = ((bindingDefinition.Scope != null) ? bindingDefinition.Scope : string.Empty);
			string text3 = ((bindingDefinition.AlternativeScope != null) ? bindingDefinition.AlternativeScope : string.Empty);
			PolicyBindingDefinitionLog val = new PolicyBindingDefinitionLog(farmId, subscriptionId, bindingDefinition.Identity, bindingDefinition.PolicyDefinitionConfigId, bindingDefinition.PolicyRuleConfigId_Client, bindingDefinition.PolicyAssociationConfigId_Client, text, bindingDefinition.WorkLoad_Client, bindingDefinition.Mode_Client, bindingDefinition.Version_Client, bindingDefinition.Source_Client, bindingDefinition.WhenCreatedUTC_Client, bindingDefinition.WhenChangedUTC_Client, bindingDefinition.IsExempt, text2, text3, bindingDefinition.PolicyApplyStatus_Client, bindingDefinition.BindingType_Client);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private void LogHoldInfo(SPSite PolicySite, Guid SiteId, Guid WebId, HoldInfo holdInfo)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		if (holdInfo != null && PolicySite != null)
		{
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			if (PolicySite.SiteSubscription != null && PolicySite.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				guid = PolicySite.SiteSubscription.Id.Id;
			}
			Guid holdId = holdInfo.HoldId;
			Guid caseId = holdInfo.CaseId;
			int num = 3;
			int num2 = 2;
			int num3 = 5;
			EDiscoveryHoldSnapshotLog val = new EDiscoveryHoldSnapshotLog(guid, empty, caseId, num, holdId, num2, 0, SiteId, WebId, string.Empty, num3, string.Empty, Guid.Empty);
			SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
		}
	}

	private int GetSourceTypeCode(Source source)
	{
		if (!source.IsMailbox)
		{
			return 2;
		}
		return 1;
	}
}
