using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using Microsoft.Azure.Storage.RetryPolicies;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.Substrate;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

public class RetentionService
{
	private const uint defaultrunningTimeThresHoldinMinutes = 300u;

	private const uint defaultSearchFreshnessInHours = 24u;

	private const int maxTagDuration = 36500;

	private string substrateAzureConnection = string.Empty;

	private string substrateAzureTable = string.Empty;

	private List<AzureConnectionAndTables> azureConnections;

	private string policyCenterUrl;

	private SPPolicyStore policyStore;

	private SPSite policySite;

	private SPWeb policyWeb;

	private SPSite currentSite;

	private SPWeb currentWeb;

	private Guid tenantId = Guid.Empty;

	private Guid msoTenantGuid = Guid.Empty;

	private SPSiteSubscription siteSubscription;

	private TenantHoldSettings tenantHoldSettings;

	private uint DeleteRententionItemCount;

	private uint DeleteByTagRententionItemCount;

	private uint DelayedDeletionItemsCount;

	private uint ApplyTagItemCount;

	private uint ResetTagItemCount;

	private uint EventTagApplyItemCount;

	private uint EventTagFailToApplyItemCount;

	private uint FixedWorkloadCount;

	private uint StartDepositItemCount;

	private uint CompletedDepositItemCount;

	private uint DaysBetweenRuns;

	private DateTime dateTimeStartProcess;

	private DateTime dateTimeFinishProcess;

	private DateTime dateTimeStartProcessV1;

	private DateTime dateTimeFinishProcessV1;

	private DateTime dateTimeStartProcessV2;

	private DateTime dateTimeFinishProcessV2;

	private Guid TagPolicyId = Guid.Empty;

	private string TagPolicyName = string.Empty;

	private Dictionary<string, SPComplianceTag> tagDictForTenant;

	private Dictionary<Guid, SPComplianceTag> tagsDict;

	private Dictionary<Guid, List<SPPolicyRule>> retentionDictPolicyRules;

	private Dictionary<Guid, List<string>> retentionDictPolicyExemptUrls;

	private Dictionary<Guid, List<string>> webRetentionDictPolicyExemptUrls;

	private Dictionary<Guid, ComplianceRuleInfo> ruleInfoDictionary;

	private Dictionary<Guid, int> startReviewDict;

	private Dictionary<Guid, int> completeReviewDict;

	private Dictionary<Guid, SPPolicyEvent> eventDict;

	private Dictionary<RetentionActionType, List<int>> processActionDict;

	private string reviewCenterUrl;

	private SPSite reviewCenterSite;

	private SPWeb reviewCenterWeb;

	private bool bTriedToCreateReviewCenter;

	private ICredentials credentials;

	private bool bShouldExculeRootSite;

	private bool bShouldExculeRootWeb;

	private static string s_ProtectionCenterUrl = "https://protection.office.com/";

	private static string s_HashStringForReview = "?hash=disposition%3Ftagname=";

	private static string s_HashStringForPendingReview = "%26view=0";

	private static string s_HashStringForCompleteReview = "%26view=1";

	private static Guid ValidateUseModifiedKillSwitch = new Guid("3DD3B8C0-79D0-4DA6-833F-4A6E56D77474");

	private static Guid HandleExemptForWebBindingKillSwitch = new Guid("D650D6E0-96E5-4FA6-ABBA-7D5E1DAE627F");

	private static Guid HandleWebBindingExecutionKillSwitch = new Guid("967018CC-3F61-4A3F-9DED-EB458DD6E05B");

	private static Guid HandleExcludedRetentionKillSwitch = new Guid("E95D20D3-DEEA-437D-8BC9-8B456656487B");

	private static Guid HandleOneNoteDeleteKillSwitch = new Guid("94B978DB-E47D-43F1-89CE-26DA162FDF3E");

	private static Guid UseLabelEventDateKillSwitch = new Guid("84DDEFEC-1FFB-4560-B308-B463896A4F5D");

	private static Guid UseDecodedUrlToExclude = new Guid("8CD17B27-F8B7-409C-B39A-0B8CF0F1743B");

	internal string ProtectionCenterUrl
	{
		get
		{
			return s_ProtectionCenterUrl;
		}
		set
		{
			s_ProtectionCenterUrl = value;
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return credentials;
		}
		set
		{
			credentials = value;
		}
	}

	public uint RunningTimeThresHoldinMinutes
	{
		get
		{
			uint result = 300u;
			if (policySite == null || policySite.RootWeb == null || !((StringDictionary)(object)policySite.RootWeb.Properties).ContainsKey(SPComplianceConstants.RetentionServiceMaxRunningTimeInMinutes) || !uint.TryParse(((StringDictionary)(object)policySite.RootWeb.Properties)[SPComplianceConstants.RetentionServiceMaxRunningTimeInMinutes], out result))
			{
				result = 300u;
			}
			return result;
		}
		set
		{
			SetMaxRunningTimeInMinutes(policySite, value);
		}
	}

	private static bool ShouldValidateUseModified()
	{
		return !SPKillSwitch.IsActivated(ValidateUseModifiedKillSwitch, "8/02/2017", "ValidateUseModified");
	}

	private static bool ShouldHandleExemptForWebBinding()
	{
		return !SPKillSwitch.IsActivated(HandleExemptForWebBindingKillSwitch, "7/25/2017", "HandleExemptForWebBindings");
	}

	private static bool ShouldHandleWebBindingExecution()
	{
		return !SPKillSwitch.IsActivated(HandleWebBindingExecutionKillSwitch, "8/4/2017", "HandleWebBindingExecution");
	}

	private static bool ShouldHandleExcludedRetentionKillSwitch()
	{
		return !SPKillSwitch.IsActivated(HandleExcludedRetentionKillSwitch, "3/17/2017", "HandleExcludedRetention");
	}

	private static bool ShouldHandleOneNoteDelete()
	{
		return !SPKillSwitch.IsActivated(HandleOneNoteDeleteKillSwitch, "6/1/2017", "HandleOneNoteDeleteKillSwitch");
	}

	internal static bool ShouldUseLabelEventDate()
	{
		return !SPKillSwitch.IsActivated(UseLabelEventDateKillSwitch, "8/1/2017", "UseLabelEventDateKillSwitch");
	}

	internal static bool ShouldUseDecodedUrlToExclude()
	{
		return !SPKillSwitch.IsActivated(UseDecodedUrlToExclude, "04/23/2018", "UseDecodedUrlToExcludeKillSwitch");
	}

	private static string getProtectionCenterUrl()
	{
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			string value = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
			if (value != null && value.Equals("Edog", StringComparison.OrdinalIgnoreCase))
			{
				return "https://protection.officeppe.com/";
			}
		}
		return "https://protection.office.com/";
	}

	public RetentionService(string policyCenterUrl)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		this.policyCenterUrl = policyCenterUrl;
		policySite = new SPSite(policyCenterUrl);
		policyWeb = policySite.RootWeb;
		policyStore = new SPPolicyStore(policyCenterUrl);
		siteSubscription = policySite.SiteSubscription;
		if (siteSubscription != null)
		{
			tenantId = SPSiteSubscriptionIdentifier.op_Implicit(siteSubscription.Id);
			if (SPComplianceUtility.IsGlobalHoldFlightEnabled(policySite))
			{
				tenantHoldSettings = new TenantHoldSettings(siteSubscription);
			}
		}
		tagsDict = policyStore.GetComplianceTagsForRetention(out TagPolicyId, out TagPolicyName);
		if (tagsDict != null && tagsDict.Count > 0)
		{
			tagDictForTenant = tagsDict.ToDictionary((KeyValuePair<Guid, SPComplianceTag> entry) => entry.Value.TagName, (KeyValuePair<Guid, SPComplianceTag> entry) => entry.Value);
		}
		else
		{
			tagDictForTenant = new Dictionary<string, SPComplianceTag>();
		}
		retentionDictPolicyRules = new Dictionary<Guid, List<SPPolicyRule>>();
		retentionDictPolicyExemptUrls = new Dictionary<Guid, List<string>>();
		webRetentionDictPolicyExemptUrls = new Dictionary<Guid, List<string>>();
		ruleInfoDictionary = new Dictionary<Guid, ComplianceRuleInfo>();
		startReviewDict = new Dictionary<Guid, int>();
		completeReviewDict = new Dictionary<Guid, int>();
		eventDict = new Dictionary<Guid, SPPolicyEvent>();
		processActionDict = new Dictionary<RetentionActionType, List<int>>();
	}

	private void LogRetentionService()
	{
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected O, but got Unknown
		try
		{
			string text = Environment.MachineName + ";" + ULS.CorrelationGetVisibleID().ToString() + ";" + dateTimeStartProcess.ToString(CultureInfo.InvariantCulture) + ';' + dateTimeFinishProcess.ToString(CultureInfo.InvariantCulture) + ';' + DeleteRententionItemCount.ToString(CultureInfo.InvariantCulture) + ";" + DeleteByTagRententionItemCount.ToString(CultureInfo.InvariantCulture) + ";" + ApplyTagItemCount.ToString(CultureInfo.InvariantCulture) + ";" + ResetTagItemCount.ToString(CultureInfo.InvariantCulture) + ";" + StartDepositItemCount.ToString(CultureInfo.InvariantCulture) + ";" + CompletedDepositItemCount.ToString(CultureInfo.InvariantCulture) + ";" + DelayedDeletionItemsCount.ToString(CultureInfo.InvariantCulture) + ";" + DaysBetweenRuns.ToString(CultureInfo.InvariantCulture) + ";";
			ULS.SendTraceTag(19731275u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Finish ProcessData for  Tenant={0}; Policycenter={1}. Info {2} ", tenantId, policyCenterUrl, text);
			if (siteSubscription != null)
			{
				SPComplianceUtility.SetTenantProperty(siteSubscription, SPComplianceConstants.TenantRetentionServiceRunningInfo, text);
				RetentionSnapshotLog val = new RetentionSnapshotLog(tenantId, dateTimeStartProcess, dateTimeFinishProcess, (int)DeleteRententionItemCount, (int)DeleteByTagRententionItemCount, (int)ApplyTagItemCount, (int)ResetTagItemCount, (int)DelayedDeletionItemsCount, (int)DaysBetweenRuns, (int)StartDepositItemCount, (int)CompletedDepositItemCount);
				SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19731276u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed log  data for the tenant. Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
	}

	private void RepairAssociationWorkload(SPComplianceServiceProvider provider)
	{
		try
		{
			List<SPPolicyAssociation> list = null;
			try
			{
				list = policyStore.GetPolicyAssociations(Workload.SharePoint);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22062081u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to open  association  policy for tenant={0}, Error : {1}", tenantId, ex.ToString());
				list = null;
			}
			if (list == null || list.Count == 0)
			{
				return;
			}
			foreach (SPPolicyAssociation item in list)
			{
				if (item.Scope.Contains("#") || item.Scope == "All")
				{
					continue;
				}
				ComplianceItemContainer complianceItemContainer = null;
				try
				{
					complianceItemContainer = provider.GetComplianceItemContainer(tenantId.ToString(), item.Scope);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(21537814u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to find the container  the individual Level retention policy for tenant={0}, Binding Scope {1}, Error : {2}", tenantId, item.Scope, ex2.ToString());
					complianceItemContainer = null;
				}
				if (complianceItemContainer == null)
				{
					continue;
				}
				try
				{
					if (complianceItemContainer is SPSiteComplianceItemContainer)
					{
						SPSiteComplianceItemContainer sPSiteComplianceItemContainer = complianceItemContainer as SPSiteComplianceItemContainer;
						bool flag = false;
						if (sPSiteComplianceItemContainer.Site.RootWeb.WebTemplateId == 21)
						{
							item.Workload = Workload.OneDriveForBusiness;
							flag = true;
						}
						else if (sPSiteComplianceItemContainer.Site.RootWeb.WebTemplateId == 64)
						{
							item.Workload = Workload.ModernGroup;
							flag = true;
						}
						if (flag)
						{
							ULS.SendTraceTag(20740255u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}.Updated Policy Association with Id: {2}, scope {3}", tenantId, policyCenterUrl, item.Identity, item.Scope);
							policyStore.UpdatePolicyAssociation(item);
							FixedWorkloadCount++;
						}
					}
				}
				finally
				{
					complianceItemContainer?.Dispose();
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(20740256u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed repair association  data for the tenant. Error: {2}", tenantId, policyCenterUrl, ex3.ToString());
			throw ex3;
		}
	}

	private void RepairBindingWorkload(SPComplianceServiceProvider provider)
	{
		try
		{
			List<SPPolicyDefinition> policyDefinitions = policyStore.GetPolicyDefinitions(PolicyScenario.Hold);
			if (policyDefinitions == null)
			{
				return;
			}
			int num = 0;
			foreach (SPPolicyDefinition item in policyDefinitions)
			{
				IEnumerable<PolicyBindingConfig> bindingsForPolicyDefinition = policyStore.GetBindingsForPolicyDefinition(item.Identity);
				if (bindingsForPolicyDefinition == null)
				{
					continue;
				}
				foreach (PolicyBindingConfig item2 in bindingsForPolicyDefinition)
				{
					if (!(item2 is SPPolicyBinding { Scope: not null } sPPolicyBinding) || sPPolicyBinding.Scope.Contains("#") || sPPolicyBinding.Scope == "All" || sPPolicyBinding.Scope == string.Format("{0}{1}", "[SharePoint]", "All"))
					{
						continue;
					}
					bool flag = false;
					if (sPPolicyBinding.Scope.StartsWith("[SharePoint]") && sPPolicyBinding.Workload != Workload.ModernGroup)
					{
						sPPolicyBinding.Workload = Workload.ModernGroup;
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(23671759u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}.Checking binding : {2}, workload {3}.", tenantId, policyCenterUrl, sPPolicyBinding.Scope, sPPolicyBinding.Workload);
						ComplianceItemContainer complianceItemContainer = null;
						try
						{
							complianceItemContainer = provider.GetComplianceItemContainer(tenantId.ToString(), sPPolicyBinding.Scope);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(23671760u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to find the container  the individual Level retention policy for tenant={0}, Binding Scope {1}, Error : {2}", tenantId, sPPolicyBinding.Scope, ex.ToString());
							complianceItemContainer = null;
						}
						if (complianceItemContainer != null)
						{
							try
							{
								if (complianceItemContainer is SPSiteComplianceItemContainer)
								{
									SPSiteComplianceItemContainer sPSiteComplianceItemContainer = complianceItemContainer as SPSiteComplianceItemContainer;
									if (sPSiteComplianceItemContainer.Site.RootWeb.WebTemplateId == 21 && sPPolicyBinding.Workload != Workload.OneDriveForBusiness)
									{
										sPPolicyBinding.Workload = Workload.OneDriveForBusiness;
										flag = true;
									}
									else if (sPSiteComplianceItemContainer.Site.RootWeb.WebTemplateId == 64 && sPPolicyBinding.Workload != Workload.ModernGroup)
									{
										sPPolicyBinding.Workload = Workload.ModernGroup;
										flag = true;
									}
								}
							}
							finally
							{
								complianceItemContainer?.Dispose();
							}
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(23671761u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}.Updated Policy Binding with Id: {2}, scope {3}", tenantId, policyCenterUrl, sPPolicyBinding.Identity, sPPolicyBinding.Scope);
						policyStore.UpdatePolicyBinding(sPPolicyBinding);
						num++;
					}
				}
			}
			ULS.SendTraceTag(23671762u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}.Number of policy bindings updated : {2}", tenantId, policyCenterUrl, num);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23671763u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed repair association  data for the tenant. Error: {2}", tenantId, policyCenterUrl, ex2.ToString());
			throw ex2;
		}
	}

	public void Execute()
	{
		try
		{
			int retentionExpirationPeriod = GetRetentionExpirationPeriod();
			if (ShouldProcessPeriodicPolicies(policyWeb, retentionExpirationPeriod))
			{
				dateTimeStartProcess = DateTime.UtcNow;
				ProcessData();
				if (SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(policySite))
				{
					SendTagReviewNotification();
					LogSubstrateRetention();
				}
				dateTimeFinishProcess = DateTime.UtcNow;
				LogRetentionService();
				SetLastProcessedTime(policySite, DateTime.UtcNow);
			}
			else
			{
				ULS.SendTraceTag(18715331u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}.  Skip this tenant since it was processed in the last {3} days", tenantId, policyCenterUrl, 5);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35973056u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}.  Fail to execute retention service for tenant. Exception: {2}.", tenantId, policyCenterUrl, ex.ToString());
		}
		finally
		{
			if (policySite != null)
			{
				policySite.Dispose();
			}
			if (reviewCenterSite != null)
			{
				reviewCenterSite.Dispose();
			}
		}
	}

	public void ProcessData()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "RunRetentionService - siteSubscriptionId {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(19968099u), TaggingUtilities.ReserveTag(19968128u), TaggingUtilities.ReserveTag(19968129u), string.Empty, tenantId, null, null, (SPLogType)1);
		dateTimeStartProcessV1 = DateTime.UtcNow;
		bool flag = false;
		string message = string.Empty;
		try
		{
			SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policySite.ContentDatabase);
			reviewCenterUrl = SPComplianceUtility.GetReviewCenterUrl(policyWeb);
			if (!string.IsNullOrEmpty(reviewCenterUrl))
			{
				reviewCenterSite = new SPSite(reviewCenterUrl);
				reviewCenterWeb = reviewCenterSite.RootWeb;
			}
			if (ShouldRepairAssociation(policyWeb))
			{
				RepairAssociationWorkload(sPComplianceServiceProvider);
				SetShouldRepairAssociation(policyWeb);
			}
			if (ShouldRepairBindings(policyWeb))
			{
				RepairBindingWorkload(sPComplianceServiceProvider);
				SetShouldRepairBindings(policyWeb);
			}
			if (tagDictForTenant != null && tagDictForTenant.Count > 0 && policySite != null && policySite.SiteSubscription != null)
			{
				SPComplianceUtility.EnsureTenantTagBasedPolicy(policySite.SiteSubscription);
			}
			foreach (Workload sPWorkLoad in SPComplianceUtility.SPWorkLoads)
			{
				if (sPWorkLoad != Workload.OneDriveForBusiness || !SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(policySite))
				{
					ULS.SendTraceTag(18715297u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; WorkLoad={2}. Start expiring data ...", tenantId, policyCenterUrl, sPWorkLoad.ToString());
					ULS.SendTraceTag(18715298u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; WorkLoad={2}. Loading bindings and rules ...", tenantId, policyCenterUrl, sPWorkLoad.ToString());
					Dictionary<Guid, string> retentionPolicys = new Dictionary<Guid, string>();
					List<Tuple<BindingScopeInfo, Guid>> list = null;
					list = GetRetentionBindingInfo(sPWorkLoad, retentionPolicys);
					ULS.SendTraceTag(18715299u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; WorkLoad={2}. Querying for data to expire ...", tenantId, policyCenterUrl, sPWorkLoad.ToString());
					ExpireDataInContainers(sPComplianceServiceProvider, retentionPolicys, list, sPWorkLoad);
					ULS.SendTraceTag(18715328u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1};WorkLoad={2}. Finish expiring data.", tenantId, policyCenterUrl, sPWorkLoad.ToString());
				}
			}
			ProcessTenantScopeContainersForTags(sPComplianceServiceProvider);
			ULS.SendTraceTag(19772107u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; Finish expiring tagged data.", tenantId, policyCenterUrl);
			StampEventTags(sPComplianceServiceProvider);
			ULS.SendTraceTag(18715329u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Successfully expiring data for the tenant.", tenantId, policyCenterUrl);
		}
		catch (Exception ex)
		{
			flag = true;
			message = ex.ToString();
			ULS.SendTraceTag(18715330u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed expiring data for the tenant. Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
		dateTimeFinishProcessV1 = DateTime.UtcNow;
		TimeSpan timeSpan = dateTimeFinishProcessV1 - dateTimeStartProcessV1;
		if (timeSpan.TotalMinutes >= (double)RunningTimeThresHoldinMinutes)
		{
			ULS.SendTraceTag(20013448u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Time out when  ProcessData for  Tenant={0}; Policycenter={1}. ", tenantId, policyCenterUrl);
			message = "The task yielded because it runs for " + timeSpan.ToString("c", CultureInfo.InvariantCulture);
			flag = true;
		}
		if (flag)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	public void ProcessDataV2()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "RunRetentionServiceV2 - siteSubscriptionId {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(35399296u), TaggingUtilities.ReserveTag(35399297u), TaggingUtilities.ReserveTag(35399298u), string.Empty, tenantId, null, null, (SPLogType)1);
		dateTimeStartProcessV2 = DateTime.UtcNow;
		bool flag = false;
		string message = string.Empty;
		try
		{
			Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(policySite);
			msoTenantGuid = ((!msoTenantId.HasValue) ? Guid.Empty : msoTenantId.Value);
			if (!msoTenantId.HasValue)
			{
				ULS.SendTraceTag(35973057u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed to get Microsoft tenant id for site subscription {1}, skip running retention V2", tenantId, policyCenterUrl);
				return;
			}
			azureConnections = GetAzureConnection(AzureConnectionAppName.OneDriveForBusiness);
			if (azureConnections != null)
			{
				ExpireDataV2();
			}
			ULS.SendTraceTag(35399299u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Successfully expiring data for the tenant.", tenantId, policyCenterUrl);
		}
		catch (Exception ex)
		{
			flag = true;
			message = ex.ToString();
			ULS.SendTraceTag(35399300u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed expiring data for the tenant. Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
		dateTimeFinishProcessV2 = DateTime.UtcNow;
		TimeSpan timeSpan = dateTimeFinishProcessV2 - dateTimeStartProcessV2;
		if (timeSpan.TotalMinutes >= (double)RunningTimeThresHoldinMinutes)
		{
			ULS.SendTraceTag(35399301u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Time out when  ProcessDataV2 for  Tenant={0}; Policycenter={1}. ", tenantId, policyCenterUrl);
			message = "The task yielded because it runs for " + timeSpan.ToString("c", CultureInfo.InvariantCulture);
			flag = true;
		}
		if (flag)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception(message));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	internal void ExpireDataV2()
	{
		foreach (AzureConnectionAndTables azureConnection in azureConnections)
		{
			string azureTableStorageSASKey = azureConnection.AzureTableStorageSASKey;
			List<string> appTableNames = azureConnection.AppTableNames;
			foreach (string item in appTableNames)
			{
				ExpireDataInAzureTable(azureTableStorageSASKey, item);
			}
		}
	}

	private void ExpireDataInAzureTable(string sasKeyConnection, string azureTable)
	{
		ULS.SendTraceTag(36771267u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Processing data in table {2}", tenantId, policyCenterUrl, azureTable);
		SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "ExpireDataInAzure - sitesubscription {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(36771268u), TaggingUtilities.ReserveTag(36771269u), TaggingUtilities.ReserveTag(36771270u), SPComponentId.Compliance, SPFeatureId.Compliance_SubstrateRetention, SPOperationId.Compliance_SubstrateRetention_ExpireData, (SPLogType)0);
		sPReliabilityMonitor.SiteSubscriptionId = tenantId;
		using (SPReliabilityMonitor sPReliabilityMonitor2 = sPReliabilityMonitor)
		{
			try
			{
				AzureTableEntityAccess<SPODataRetentionTableEntity> azureTableEntityAccess = new AzureTableEntityAccess<SPODataRetentionTableEntity>(sasKeyConnection, azureTable, 200, (LocationMode)0);
				List<string> allPartitionKeys = SPODataRetentionTableEntity.GetAllPartitionKeys(msoTenantGuid);
				while (allPartitionKeys.Count > 0)
				{
					List<string> list = allPartitionKeys.Take(100).ToList();
					ULS.SendTraceTag(35973058u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Processing partition key batch {2}", tenantId, policyCenterUrl, list[0]);
					string pageContext = string.Empty;
					while (pageContext != null)
					{
						List<SPODataRetentionTableEntity> list2 = azureTableEntityAccess.FindPageInPartitions(list, ref pageContext);
						if (list2 == null || list2.Count <= 0)
						{
							continue;
						}
						ULS.SendTraceTag(36274652u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Processing {2} rows in partition key batch {3}", tenantId, policyCenterUrl, list2.Count, list[0]);
						List<SPODataRetentionTableEntity> list3 = ProcessAzurePage(list2);
						try
						{
							if ((list3 != null) & (list3.Count > 0))
							{
								ULS.SendTraceTag(36508371u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Finish processing {2} rows in partition key batch {3}, deleting them from Azure ...", tenantId, policyCenterUrl, list3.Count, list[0]);
								List<AzureTableAccessInfo<SPODataRetentionTableEntity>> list4 = azureTableEntityAccess.EntityBatchDelete(list3, ignoreEtag: true);
								ULS.SendTraceTag(36274653u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Fail to delete {2} rows out of {3} in partition key batch {4}", tenantId, policyCenterUrl, list4.Count, list3.Count, list[0]);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(36274654u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Fail to detete {2} rows in partition key batch {3}. Exception: {4}", tenantId, policyCenterUrl, list2.Count, list[0], ex.ToString());
						}
					}
					allPartitionKeys.RemoveRange(0, (allPartitionKeys.Count >= 100) ? 100 : allPartitionKeys.Count);
				}
				sPReliabilityMonitor2.Success();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36771271u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Fail to process Azure table {2}. Exception: {3}", tenantId, policyCenterUrl, azureTable, ex2.ToString());
				sPReliabilityMonitor2.UnexpectedFailure(new Exception(ex2.ToString()));
			}
		}
		if (currentWeb != null)
		{
			currentWeb.Dispose();
		}
		if (currentSite != null)
		{
			currentSite.Dispose();
		}
	}

	internal List<SPODataRetentionTableEntity> ProcessAzurePage(List<SPODataRetentionTableEntity> retentionRows)
	{
		List<SPODataRetentionTableEntity> list = new List<SPODataRetentionTableEntity>();
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		Dictionary<Guid, List<Guid>> dictionary2 = new Dictionary<Guid, List<Guid>>();
		foreach (SPODataRetentionTableEntity retentionRow in retentionRows)
		{
			try
			{
				if (!dictionary.TryGetValue(retentionRow.UnifiedRuleId, out var _))
				{
					dictionary.Add(retentionRow.UnifiedRuleId, new List<Guid>());
				}
				dictionary[retentionRow.UnifiedRuleId].Add(retentionRow.ItemUniqueId);
				ComplianceRuleInfo value2 = null;
				if (!(retentionRow.EventId == Guid.Empty) || ruleInfoDictionary.TryGetValue(retentionRow.UnifiedRuleId, out value2))
				{
					goto IL_01b2;
				}
				SPPolicyRule sPPolicyRule = LoadPolicyRule(retentionRow.UnifiedRuleId);
				if (sPPolicyRule != null)
				{
					SPComplianceTag tagtoapply;
					SPComplianceTag spTag;
					RetentionActionType retentionActionType = GetActionType(sPPolicyRule.Rule, out tagtoapply, out spTag);
					string retentionBasedOnField = string.Empty;
					DateTime retentionBasedOnDateUTC = DateTime.MaxValue;
					if (retentionActionType != RetentionActionType.ApplyTag && retentionActionType != RetentionActionType.TagSelfApply)
					{
						SPComplianceUtility.GetRetentionProperties(sPPolicyRule.Rule, spTag, out retentionBasedOnField, out retentionBasedOnDateUTC);
						if (spTag != null)
						{
							retentionActionType = ((!spTag.AutoDelete) ? RetentionActionType.ResetTag : (string.IsNullOrEmpty(spTag.ReviewerEmail) ? RetentionActionType.TagDelete : RetentionActionType.TagReview));
						}
					}
					ComplianceRuleInfo complianceRuleInfo = new ComplianceRuleInfo();
					complianceRuleInfo.RuleId = sPPolicyRule.Identity;
					complianceRuleInfo.TagToApply = tagtoapply;
					complianceRuleInfo.Tag = spTag;
					complianceRuleInfo.RetentionBasedOnField = retentionBasedOnField;
					complianceRuleInfo.RetentionBasedOnDateUtc = retentionBasedOnDateUTC;
					complianceRuleInfo.ActionType = retentionActionType;
					value2 = complianceRuleInfo;
					ruleInfoDictionary.Add(retentionRow.UnifiedRuleId, value2);
					goto IL_01b2;
				}
				ULS.SendTraceTag(35973059u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Rule {2} doesn't exist in the tenant", tenantId, policyCenterUrl, retentionRow.UnifiedRuleId);
				goto end_IL_0027;
				IL_04fe:
				list.Add(retentionRow);
				goto end_IL_0027;
				IL_024f:
				if (currentWeb != null && !(currentWeb.ID != retentionRow.WebId))
				{
					goto IL_02f4;
				}
				if (currentWeb != null)
				{
					currentWeb.Dispose();
					currentWeb = null;
				}
				if (TryOpenSPWeb(currentSite, retentionRow.WebId, out currentWeb))
				{
					goto IL_02f4;
				}
				list.Add(retentionRow);
				ULS.SendTraceTag(36964481u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Fail to process row {2} because the web either doesn't exist or fail to open", tenantId, policyCenterUrl, ((object)retentionRow).ToString());
				goto end_IL_0027;
				IL_02f4:
				SPListItem val = null;
				SPList listById = currentWeb.Lists.GetListById(retentionRow.ListId, false);
				if (listById == null)
				{
					list.Add(retentionRow);
					ULS.SendTraceTag(36964482u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Failed to load listId {2} from item {3}", tenantId, policyCenterUrl, retentionRow.ListId, ((object)retentionRow).ToString());
					continue;
				}
				val = listById.GetItemByUniqueId(retentionRow.ItemUniqueId);
				if (val == null)
				{
					list.Add(retentionRow);
					ULS.SendTraceTag(35973060u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Failed to load item {2}", tenantId, policyCenterUrl, ((object)retentionRow).ToString());
					continue;
				}
				if (retentionRow.EventId != Guid.Empty)
				{
					if (!dictionary2.TryGetValue(retentionRow.EventId, out var _))
					{
						dictionary2.Add(retentionRow.EventId, new List<Guid>());
					}
					dictionary2[retentionRow.EventId].Add(retentionRow.ItemUniqueId);
					ProcessEvents(retentionRow, val);
					goto IL_04fe;
				}
				if (string.Compare(value2.ActionType.ToString(), retentionRow.ComplianceAction, StringComparison.InvariantCultureIgnoreCase) != 0)
				{
					ULS.SendTraceTag(35973064u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; Rule {2}. Given action {3} is different actual action {4}, skip executing action on {5}.", tenantId, policyCenterUrl, retentionRow.UnifiedRuleId, retentionRow.ComplianceAction, value2.ActionType, ((object)val).ToString());
					continue;
				}
				ApplyActionOnItemCore(value2.RuleId, val, value2.ActionType, value2.TagToApply, value2.RetentionBasedOnField, value2.RetentionBasedOnDateUtc, null, value2.Tag);
				goto IL_04fe;
				IL_01b2:
				if (currentSite != null && !(currentSite.ID != retentionRow.SiteId))
				{
					goto IL_024f;
				}
				if (currentSite != null)
				{
					currentSite.Dispose();
					currentSite = null;
				}
				if (TryOpenSPSite(retentionRow.SiteId, openSiteAsSystemAccount: true, out currentSite))
				{
					goto IL_024f;
				}
				list.Add(retentionRow);
				ULS.SendTraceTag(36964480u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Fail to process row {2} because the site either doesn't exist or fail to open", tenantId, policyCenterUrl, ((object)retentionRow).ToString());
				end_IL_0027:;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(36274655u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Fail to process item {2} on list {3}, web {4}, site {5}, action {6}. Item/List doesn't exist. Exception {7}", tenantId, policyCenterUrl, retentionRow.ItemUniqueId, retentionRow.ListId, retentionRow.WebId, retentionRow.SiteId, retentionRow.ComplianceAction, ex.ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(35973065u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Fail to process item {2} on list {3}, web {4}, site {5}, action {6}. Exception {7}", tenantId, policyCenterUrl, retentionRow.ItemUniqueId, retentionRow.ListId, retentionRow.WebId, retentionRow.SiteId, retentionRow.ComplianceAction, ex2.ToString());
			}
		}
		LogProcessedAzureItems(dictionary);
		LogProcessedAzureItems(dictionary2, IsEvent: true);
		return list;
	}

	internal void ApplyActionOnItemCore(Guid ruleId, SPListItem listItem, RetentionActionType actionType, SPComplianceTag tagToApply, string RetentionBasedOnField = null, DateTime? RetentionBasedOnDateUtc = null, DateTime? eventTime = null, SPComplianceTag tagToRetent = null)
	{
		//IL_0232: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Invalid comparison between Unknown and I4
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Expected O, but got Unknown
		if (!processActionDict.TryGetValue(actionType, out var _))
		{
			processActionDict.Add(actionType, new List<int> { 0, 0 });
		}
		processActionDict[actionType][0]++;
		if ((actionType == RetentionActionType.Delete || actionType == RetentionActionType.Recycle) && IsBlockedDelete(listItem))
		{
			ULS.SendTraceTag(35973066u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0} Skip expiring item {1} for action {2}  since it either has TagPolicyHold or is on legacy hold or is a record.", tenantId, ((object)listItem).ToString(), actionType);
			return;
		}
		if ((actionType == RetentionActionType.Delete || actionType == RetentionActionType.Recycle) && IsBlockedDelete(listItem))
		{
			ULS.SendTraceTag(35973067u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}: Skip expiring item {1} for action {2}  since it either has TagPolicyHold or is on legacy hold or is a record.", tenantId, ((object)listItem).ToString(), actionType);
			return;
		}
		bool flag = false;
		if (PreservationUtility.IsPreservationList(listItem.ParentList))
		{
			switch (actionType)
			{
			case RetentionActionType.TagDelete:
				break;
			case RetentionActionType.DumpsterDelete:
				try
				{
					using (EventReceiverUtility.GetDisabledEventFiringScope("Cleaning up dumpster"))
					{
						if (listItem != null)
						{
							if (listItem.File != null)
							{
								listItem.File.Delete();
							}
							else
							{
								((SPItem)listItem).Delete();
							}
						}
					}
					processActionDict[actionType][1]++;
					return;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(35973070u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, Fail to remove item {1} from preservation library. Exception {2}", tenantId, ((object)listItem).ToString(), ((object)ex2).ToString());
					return;
				}
			default:
				ULS.SendTraceTag(35973071u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}: Skip expiring item {1} for action {2} since it is the preservation library", tenantId, ((object)listItem).ToString(), actionType);
				return;
			}
			if (!listItem.ComplianceInfo.TagPolicyHold)
			{
				ULS.SendTraceTag(35973069u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0} Skip expiring tagged item {1} for action {2} since it is the preservation library", tenantId, ((object)listItem).ToString(), actionType);
				return;
			}
			ULS.SendTraceTag(35973068u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0} Reset the blockDelete bit for tagged item {1} for action {2} since it is the preservation library", tenantId, ((object)listItem).ToString(), actionType);
			flag = true;
			processActionDict[actionType][1]++;
		}
		try
		{
			SPFolder folder = listItem.Folder;
			if (folder != null && (!ShouldHandleOneNoteDelete() || !PreservationUtility.IsOneNoteItem(listItem) || (actionType != RetentionActionType.Recycle && actionType != RetentionActionType.Delete)))
			{
				ULS.SendTraceTag(35973072u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}: Skip expiring item {1} for action {2} since it is a folder.", tenantId, ((object)listItem).ToString(), actionType);
				return;
			}
			SPFile file = listItem.File;
			if (file != null && (int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
			switch (actionType)
			{
			case RetentionActionType.ApplyTag:
			{
				string complianceTag4 = listItem.ComplianceInfo.ComplianceTag;
				bool flag2 = listItem.ComplianceInfo.IsComplianceFlagsBitOn((ComplianceFlags)2);
				if (!flag2 && tagToApply != null && tagToApply.TagName != complianceTag4)
				{
					AuditOverwriteUserScope val5 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
					try
					{
						listItem.ComplianceInfo.ComplianceTag = tagToApply.TagName;
						listItem.ComplianceInfo.TagPolicyHold = tagToApply.BlockDelete;
						listItem.ComplianceInfo.TagPolicyRecord = tagToApply.BlockEdit;
						listItem.ComplianceInfo.Update();
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
					ApplyTagItemCount++;
					processActionDict[actionType][1]++;
				}
				else if (flag2 && tagToApply != null && tagToApply.TagName != complianceTag4)
				{
					ULS.SendTraceTag(21313745u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip apply tag since tag has being explictily applied before  Tenant={0}: Item {1}; existing Tag {2}, tag to apply {3} ", tenantId, ((object)listItem).ToString(), complianceTag4, tagToApply.TagName);
				}
				return;
			}
			case RetentionActionType.ResetTag:
			{
				if (!ValidateItemForRetention(RetentionBasedOnField, RetentionBasedOnDateUtc.Value, listItem, file))
				{
					return;
				}
				string complianceTag2 = listItem.ComplianceInfo.ComplianceTag;
				bool tagPolicyHold = listItem.ComplianceInfo.TagPolicyHold;
				if (!string.IsNullOrEmpty(complianceTag2) && tagPolicyHold && tagToRetent.TagName == complianceTag2)
				{
					AuditOverwriteUserScope val3 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
					try
					{
						listItem.ComplianceInfo.TagPolicyHold = false;
						listItem.ComplianceInfo.Update();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					ResetTagItemCount++;
					processActionDict[actionType][1]++;
				}
				return;
			}
			case RetentionActionType.TagReview:
			{
				if (string.IsNullOrEmpty(ProtectionCenterUrl))
				{
					ProtectionCenterUrl = getProtectionCenterUrl();
				}
				if (string.IsNullOrEmpty(reviewCenterUrl))
				{
					reviewCenterUrl = SPComplianceUtility.GetReviewCenterUrl(policyWeb);
				}
				if (!string.IsNullOrEmpty(reviewCenterUrl))
				{
					reviewCenterSite = new SPSite(reviewCenterUrl);
					reviewCenterWeb = reviewCenterSite.RootWeb;
				}
				if (!ValidateItemForRetention(RetentionBasedOnField, RetentionBasedOnDateUtc.Value, listItem, file))
				{
					return;
				}
				string complianceTag3 = listItem.ComplianceInfo.ComplianceTag;
				if (!string.IsNullOrEmpty(complianceTag3) && tagToRetent.TagName == complianceTag3)
				{
					AuditOverwriteUserScope val4 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
					try
					{
						ReviewTaggedItem(listItem, tagToRetent);
						processActionDict[actionType][1]++;
						return;
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				return;
			}
			case RetentionActionType.TagDelete:
			{
				string complianceTag = listItem.ComplianceInfo.ComplianceTag;
				bool tagPolicyRecord = listItem.ComplianceInfo.TagPolicyRecord;
				SPWeb web = listItem.Web;
				if (!flag)
				{
					if (ValidateItemForRetention(RetentionBasedOnField, RetentionBasedOnDateUtc.Value, listItem, file) && !string.IsNullOrEmpty(complianceTag) && tagToRetent.TagName == complianceTag)
					{
						AuditOverwriteUserScope val2 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
						try
						{
							Guid empty = Guid.Empty;
							empty = ((file != null) ? file.RecyclebyRetention() : listItem.RecycleByRetention());
							if (tagPolicyRecord)
							{
								Guid[] array = new Guid[1] { empty };
								web.RecycleBin.MoveToSecondStage(array);
							}
							DeleteByTagRententionItemCount++;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
				else
				{
					listItem.ComplianceInfo.TagPolicyHold = false;
					listItem.ComplianceInfo.Update();
					ResetTagItemCount++;
				}
				processActionDict[actionType][1]++;
				return;
			}
			case RetentionActionType.TagUntagging:
			case RetentionActionType.TagReStamp:
			{
				if (!ValidateItemForRetention(RetentionBasedOnField, RetentionBasedOnDateUtc.Value, listItem, file))
				{
					return;
				}
				AuditOverwriteUserScope val = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
				try
				{
					if (actionType == RetentionActionType.TagReStamp)
					{
						if (tagToApply != null)
						{
							listItem.ComplianceInfo.TagPolicyHold = tagToApply.BlockDelete;
							listItem.ComplianceInfo.TagPolicyRecord = tagToApply.BlockEdit;
							listItem.ComplianceInfo.Update();
						}
					}
					else
					{
						listItem.ComplianceInfo.ComplianceTag = null;
						listItem.ComplianceInfo.TagPolicyHold = false;
					}
					listItem.ComplianceInfo.Update();
					processActionDict[actionType][1]++;
					return;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			}
			if (tenantHoldSettings == null || (tenantHoldSettings != null && !tenantHoldSettings.IsOnHold(listItem, PreservationUtility.GetCreatedDate(listItem), PreservationUtility.GetModifiedDate(listItem))))
			{
				if (!CheckItemBeforeDelete(RetentionBasedOnField, RetentionBasedOnDateUtc.Value, listItem, file))
				{
					return;
				}
				AuditOverwriteUserScope val6 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(ruleId.ToString(), ruleId.ToString(), (UserType)7, tenantId.ToString());
				try
				{
					if (actionType == RetentionActionType.Recycle)
					{
						if (file != null)
						{
							file.Recycle();
						}
						else
						{
							listItem.Recycle();
						}
					}
					else if (file != null)
					{
						file.Delete();
					}
					else
					{
						((SPItem)listItem).Delete();
					}
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
				DeleteRententionItemCount++;
				processActionDict[actionType][1]++;
			}
			else
			{
				ULS.SendTraceTag(35973077u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}: Skip expiring item {1} for action {2} since Tenant is on hold.", tenantId, ((object)listItem).ToString(), actionType);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(35973078u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant:{0}: Failed to apply action {1} on item {2}. Exception: {3}.", tenantId, ((object)listItem).ToString(), actionType, ex3.ToString());
		}
	}

	internal void ProcessEvents(SPODataRetentionTableEntity row, SPListItem listItem)
	{
		//IL_022f: Expected O, but got Unknown
		processActionDict[RetentionActionType.TagEvent][0]++;
		if (!eventDict.TryGetValue(row.EventId, out var value))
		{
			value = policyStore.GetPolicyEvent(row.EventId);
			eventDict.Add(value.Id, value);
		}
		if (value == null)
		{
			ULS.SendTraceTag(35973061u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. There is no policy event with Id {2}", tenantId, policyCenterUrl, row.EventId);
			return;
		}
		string[] eventTags = value.EventTags;
		string complianceTag = listItem.ComplianceInfo.ComplianceTag;
		if (!eventTags.Contains(complianceTag))
		{
			ULS.SendTraceTag(35973062u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Tag {2} on item {3} doesn't exist in the tag list of event {4}", tenantId, policyCenterUrl, complianceTag, ((object)listItem).ToString(), value.Id);
			return;
		}
		if (tagDictForTenant.TryGetValue(complianceTag, out var _))
		{
			SPList parentList = listItem.ParentList;
			if (!parentList.Fields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
			{
				ULS.SendTraceTag(35973063u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site={1};Web={2};List={3}. Adding event date column to list", tenantId, listItem.Web.Site.ID, listItem.Web.ID, parentList.ID);
				EnsureTagEventDateField(parentList);
			}
			try
			{
				if (PreservationUtility.IsPreservationList(parentList))
				{
					using (EventReceiverUtility.GetDisabledEventFiringScope())
					{
						SetEventTime(listItem, value.EventDateTime);
					}
				}
				else
				{
					SetEventTime(listItem, value.EventDateTime);
				}
				processActionDict[RetentionActionType.TagEvent][1]++;
				EventTagApplyItemCount++;
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				EventTagFailToApplyItemCount++;
				ULS.SendTraceTag(36443864u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant {0}: Fail to set event time on item {1}.Exception {2}", tenantId, ((object)listItem).ToString(), ((object)ex2).ToString());
				return;
			}
		}
		ULS.SendTraceTag(36443865u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant {0}: Tag {1} on item {2} is not available in the tenant", tenantId, complianceTag, ((object)listItem).ToString());
	}

	private static bool TryOpenSPSite(Guid siteId, bool openSiteAsSystemAccount, out SPSite site)
	{
		//IL_00b7: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		bool flag = false;
		site = null;
		try
		{
			if (openSiteAsSystemAccount)
			{
				site = new SPSite(siteId, SPUserToken.SystemAccount);
			}
			else
			{
				site = new SPSite(siteId);
			}
			flag = true;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(35973079u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Invalid site identity: {0}.", siteId);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(35973080u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPSite {0} does not exist. Skip this site.", siteId);
		}
		catch (DirectoryNotFoundException)
		{
			ULS.SendTraceTag(35973081u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPSite {0} does not exist. Skip this site.", siteId);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(35973082u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ((object)ex5).ToString());
		}
		catch (COMException ex6)
		{
			ULS.SendTraceTag(35973083u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ex6.ToString());
		}
		catch (Win32Exception ex7)
		{
			ULS.SendTraceTag(35973084u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPSite {0}. Error: {1}", siteId, ex7.ToString());
		}
		finally
		{
			if (!flag && site != null)
			{
				site.Dispose();
				site = null;
			}
		}
		return flag;
	}

	private static bool TryOpenSPWeb(SPSite site, Guid webId, out SPWeb web)
	{
		//IL_0051: Expected O, but got Unknown
		bool flag = false;
		web = null;
		try
		{
			web = site.OpenWeb(webId);
			flag = true;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(35973085u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPWeb {0} under SPSite {1} does not exist. Skip this web.", webId, site.SiteId);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(35973086u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPWeb {0} under SPSite {1}. Error: {2}.", webId, site.SiteId, ex3);
		}
		catch (COMException ex4)
		{
			ULS.SendTraceTag(35973087u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to open SPWeb {0} under SPSite {1}. Error: {2}.", webId, site.SiteId, ex4);
		}
		finally
		{
			if (!flag && web != null)
			{
				web.Dispose();
				web = null;
			}
		}
		return flag;
	}

	private List<Tuple<BindingScopeInfo, Guid>> GetRetentionBindingInfo(Workload workLoad, Dictionary<Guid, string> retentionPolicys)
	{
		List<SPPolicyBinding> bindings = GetBindings(workLoad);
		List<Tuple<BindingScopeInfo, Guid>> list = new List<Tuple<BindingScopeInfo, Guid>>();
		if (bindings != null)
		{
			foreach (SPPolicyBinding item2 in bindings)
			{
				if (item2 == null || item2.Mode != Mode.Enforce || (workLoad == Workload.ModernGroup && string.Compare(item2.Scope, string.Format("{0}{1}", "[SharePoint]", "All"), StringComparison.InvariantCultureIgnoreCase) == 0))
				{
					continue;
				}
				BindingScopeInfo bindingScopeInfo = ((workLoad != Workload.ModernGroup || string.IsNullOrEmpty(item2.AlternativeScope)) ? new BindingScopeInfo(item2.Scope, item2.Workload, item2.IsExempt) : new BindingScopeInfo(item2.AlternativeScope, item2.Workload, item2.IsExempt));
				if (item2.PolicyRuleConfigId.HasValue && item2.PolicyRuleConfigId.HasValue)
				{
					bindingScopeInfo.RuleId = item2.PolicyRuleConfigId.Value;
				}
				if (item2.PolicyAssociationConfigId.HasValue && item2.PolicyAssociationConfigId.HasValue)
				{
					bindingScopeInfo.AssociationId = item2.PolicyAssociationConfigId.Value;
					if (item2.PolicyDefinitionConfigId == Guid.Empty)
					{
						PolicyAssociationConfig policyAssociation = policyStore.GetPolicyAssociation(item2.PolicyAssociationConfigId.Value, throwIfNull: false);
						if (policyAssociation != null && policyAssociation.DefaultPolicyDefinitionConfigId.HasValue && policyAssociation.DefaultPolicyDefinitionConfigId.HasValue)
						{
							item2.PolicyDefinitionConfigId = policyAssociation.DefaultPolicyDefinitionConfigId.Value;
						}
					}
				}
				if (item2.PolicyDefinitionConfigId != Guid.Empty)
				{
					list.Add(new Tuple<BindingScopeInfo, Guid>(bindingScopeInfo, item2.PolicyDefinitionConfigId));
				}
			}
		}
		List<SPPolicyAssociation> association = GetAssociation(workLoad);
		List<Tuple<BindingScopeInfo, Guid>> list2 = new List<Tuple<BindingScopeInfo, Guid>>();
		if (association != null)
		{
			foreach (SPPolicyAssociation item3 in association)
			{
				if (item3.DefaultPolicyDefinitionConfigId.HasValue)
				{
					BindingScopeInfo item = new BindingScopeInfo(item3.Scope, item3.Workload, isExempt: false);
					list2.Add(new Tuple<BindingScopeInfo, Guid>(item, item3.DefaultPolicyDefinitionConfigId.Value));
				}
			}
		}
		HashSet<Guid> allPolicyIds = new HashSet<Guid>();
		list.ForEach(delegate(Tuple<BindingScopeInfo, Guid> r)
		{
			allPolicyIds.Add(r.Item2);
		});
		list2.ForEach(delegate(Tuple<BindingScopeInfo, Guid> r)
		{
			allPolicyIds.Add(r.Item2);
		});
		foreach (Guid item4 in allPolicyIds)
		{
			SPPolicyDefinition sPPolicyDefinition = null;
			try
			{
				sPPolicyDefinition = (SPPolicyDefinition)policyStore.GetPolicyDefinition(item4, throwIfNull: false);
			}
			catch (Exception ex)
			{
				sPPolicyDefinition = null;
				ULS.SendTraceTag(22639843u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the policy  for tenant={0},  Policy {1};.Error: {2}", tenantId, item4, ex.ToString());
			}
			if (sPPolicyDefinition != null && sPPolicyDefinition.Mode == Mode.Enforce && ((sPPolicyDefinition.Scenario == PolicyScenario.Hold && sPPolicyDefinition.Enabled) || sPPolicyDefinition.Scenario == PolicyScenario.Retention))
			{
				retentionPolicys.Add(item4, sPPolicyDefinition.Name);
				if (!retentionDictPolicyRules.ContainsKey(item4))
				{
					List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(item4);
					retentionDictPolicyRules.Add(item4, policyRules);
				}
			}
		}
		list = list.Where((Tuple<BindingScopeInfo, Guid> t) => retentionPolicys.Keys.Contains(t.Item2)).ToList();
		list2 = list2.Where((Tuple<BindingScopeInfo, Guid> t) => retentionPolicys.Keys.Contains(t.Item2)).ToList();
		foreach (Tuple<BindingScopeInfo, Guid> item5 in list2)
		{
			bool flag = true;
			foreach (Tuple<BindingScopeInfo, Guid> item6 in list)
			{
				if (item6.Item1.IsExempt || !item6.Item1.Equals(item5.Item1))
				{
					continue;
				}
				if (item6.Item2 == item5.Item2)
				{
					flag = false;
					break;
				}
				List<SPPolicyRule> list3 = retentionDictPolicyRules[item6.Item2];
				if (list3 != null)
				{
					foreach (SPPolicyRule item7 in list3)
					{
						if (item7.Mode == Mode.Enforce && ((item7.Scenario == PolicyScenario.Hold && item7.Enabled) || item7.Scenario == PolicyScenario.Retention) && SPComplianceUtility.IsRetentionRule(item7))
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					break;
				}
			}
			if (flag)
			{
				list.Add(item5);
			}
		}
		return list;
	}

	private void ExpireDataInContainers(SPComplianceServiceProvider complianceServiceProvider, Dictionary<Guid, string> retentionPolicys, List<Tuple<BindingScopeInfo, Guid>> bindingScopeInfos, Workload workLoad)
	{
		ProcessWebContainers(complianceServiceProvider, retentionPolicys, bindingScopeInfos, out var containerUrls);
		ProcessSiteContainers(complianceServiceProvider, retentionPolicys, bindingScopeInfos, out var containerUrls2);
		List<string> list = new List<string>();
		list.AddRange(containerUrls);
		list.AddRange(containerUrls2);
		ProcessTenantScopeContainers(complianceServiceProvider, retentionPolicys, bindingScopeInfos, list);
	}

	private void ProcessWebContainers(SPComplianceServiceProvider complianceServiceProvider, Dictionary<Guid, string> retentionPolicys, List<Tuple<BindingScopeInfo, Guid>> bindingScopeInfos, out List<string> containerUrls)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		containerUrls = new List<string>();
		foreach (Tuple<BindingScopeInfo, Guid> item2 in bindingScopeInfos.Where((Tuple<BindingScopeInfo, Guid> t) => t.Item1.ScopeType == BindingScopeType.Web))
		{
			ComplianceItemContainer complianceItemContainer = null;
			try
			{
				complianceItemContainer = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, item2.Item1);
				if (complianceItemContainer == null || !(complianceItemContainer is SPWebComplianceItemContainer))
				{
					continue;
				}
				SPWeb web = ((SPWebComplianceItemContainer)complianceItemContainer).Web;
				SPSite site = web.Site;
				string url = site.Url;
				if (site.SiteSubscription != null)
				{
					Guid guid = SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id);
					if (guid != tenantId)
					{
						throw new SPException($"the site {url} does not belong to the tenant {tenantId} ");
					}
				}
				string url2 = web.Url;
				Guid item = item2.Item2;
				if (ShouldUseDecodedUrlToExclude())
				{
					if (web.ServerRelativeUrl != "/")
					{
						containerUrls.Add(url2);
					}
					else
					{
						bShouldExculeRootWeb = true;
					}
				}
				else
				{
					containerUrls.Add(url2);
				}
				if (ShouldHandleWebBindingExecution() && !complianceItemContainer.IsExempt && item2.Item1.RuleId.HasValue && item2.Item1.RuleId.HasValue)
				{
					ProcessContainerForPolicy(complianceServiceProvider, complianceItemContainer, null, item, retentionPolicys[item], item2.Item1.RuleId);
				}
				if (ShouldHandleExemptForWebBinding())
				{
					if (webRetentionDictPolicyExemptUrls.ContainsKey(item))
					{
						List<string> list = webRetentionDictPolicyExemptUrls[item];
						list.Add(url2);
						webRetentionDictPolicyExemptUrls[item] = list;
					}
					else
					{
						List<string> list = new List<string>();
						list.Add(url2);
						webRetentionDictPolicyExemptUrls.Add(item, list);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23951067u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the individual Level retention policy for tenant={0}, Binding Scope {1}, Policy {2};.Error: {3}", tenantId, item2.Item1.Scope, item2.Item2, ex.ToString());
			}
			finally
			{
				complianceItemContainer?.Dispose();
			}
		}
	}

	private void ProcessSiteContainers(SPComplianceServiceProvider complianceServiceProvider, Dictionary<Guid, string> retentionPolicys, List<Tuple<BindingScopeInfo, Guid>> bindingScopeInfos, out List<string> containerUrls)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		containerUrls = new List<string>();
		foreach (Tuple<BindingScopeInfo, Guid> item2 in bindingScopeInfos.Where((Tuple<BindingScopeInfo, Guid> t) => t.Item1.ScopeType == BindingScopeType.Individual))
		{
			ComplianceItemContainer complianceItemContainer = null;
			try
			{
				complianceItemContainer = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, item2.Item1);
				if (complianceItemContainer == null)
				{
					continue;
				}
				if (complianceItemContainer is SPSiteComplianceItemContainer)
				{
					SPSite site = ((SPSiteComplianceItemContainer)complianceItemContainer).Site;
					string url = site.Url;
					ULS.SendTraceTag(36964483u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing site container {0}:{1} tenant={2}", url, site.ID, tenantId);
					if (site.SiteSubscription != null)
					{
						Guid guid = SPSiteSubscriptionIdentifier.op_Implicit(site.SiteSubscription.Id);
						if (guid != tenantId)
						{
							throw new SPException($"the site {url} does not belong to the tenant {tenantId} ");
						}
					}
					Guid item = item2.Item2;
					if (ShouldHandleExcludedRetentionKillSwitch())
					{
						if (IsPolicyHavingRetentionRule(item))
						{
							if (ShouldUseDecodedUrlToExclude())
							{
								if (site.ServerRelativeUrl != "/")
								{
									containerUrls.Add(url);
								}
								else
								{
									bShouldExculeRootSite = true;
								}
							}
							else
							{
								containerUrls.Add(url);
							}
						}
					}
					else
					{
						containerUrls.Add(url);
					}
					webRetentionDictPolicyExemptUrls.TryGetValue(item, out var value);
					ProcessContainerForPolicy(complianceServiceProvider, complianceItemContainer, null, item, retentionPolicys[item], null, value);
					if (complianceItemContainer.IsExempt)
					{
						if (retentionDictPolicyExemptUrls.ContainsKey(item))
						{
							List<string> list = retentionDictPolicyExemptUrls[item];
							list.Add(url);
							retentionDictPolicyExemptUrls[item] = list;
						}
						else
						{
							List<string> list = new List<string>();
							list.Add(url);
							retentionDictPolicyExemptUrls.Add(item, list);
						}
					}
				}
				else
				{
					if (!(complianceItemContainer is SPWebComplianceItemContainer) || !item2.Item1.IsExempt)
					{
						continue;
					}
					SPWeb web = ((SPWebComplianceItemContainer)complianceItemContainer).Web;
					if (ShouldUseDecodedUrlToExclude())
					{
						if (web.ServerRelativeUrl != "/")
						{
							containerUrls.Add(web.Url);
						}
						else
						{
							bShouldExculeRootWeb = true;
						}
					}
					else
					{
						containerUrls.Add(web.Url);
					}
					continue;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19968130u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the individual Level retention policy for tenant={0}, Binding Scope {1}, Policy {2};.Error: {3}", tenantId, item2.Item1.Scope, item2.Item2, ex.ToString());
			}
			finally
			{
				complianceItemContainer?.Dispose();
			}
		}
	}

	private void ProcessTenantScopeContainers(SPComplianceServiceProvider complianceServiceProvider, Dictionary<Guid, string> retentionPolicys, List<Tuple<BindingScopeInfo, Guid>> bindingScopeInfos, List<string> exludedUrls)
	{
		List<ComplianceItemContainer> list = new List<ComplianceItemContainer>();
		List<ComplianceItemContainer> list2 = new List<ComplianceItemContainer>();
		try
		{
			foreach (Tuple<BindingScopeInfo, Guid> item in bindingScopeInfos.Where((Tuple<BindingScopeInfo, Guid> t) => t.Item1.ScopeType == BindingScopeType.Template))
			{
				ComplianceItemContainer complianceItemContainer = null;
				complianceItemContainer = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, item.Item1);
				list.Add(complianceItemContainer);
				ProcessContainerForPolicy(complianceServiceProvider, complianceItemContainer, null, item.Item2, retentionPolicys[item.Item2], null, exludedUrls);
			}
			IEnumerable<Tuple<BindingScopeInfo, Guid>> enumerable = bindingScopeInfos.Where((Tuple<BindingScopeInfo, Guid> t) => t.Item1.ScopeType == BindingScopeType.Tenant);
			if (enumerable == null)
			{
				return;
			}
			foreach (Tuple<BindingScopeInfo, Guid> item2 in enumerable)
			{
				ComplianceItemContainer complianceItemContainer2 = null;
				complianceItemContainer2 = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, item2.Item1) as SPTenantComplianceItemContainer;
				list2.Add(complianceItemContainer2);
				ProcessContainerForPolicy(complianceServiceProvider, complianceItemContainer2, list, item2.Item2, retentionPolicys[item2.Item2], null, exludedUrls);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19968131u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the Tenant Level retention policy for tenant={0};.Error: {1}", tenantId, ex.ToString());
		}
		finally
		{
			foreach (ComplianceItemContainer item3 in list)
			{
				item3.Dispose();
			}
			foreach (ComplianceItemContainer item4 in list2)
			{
				item4?.Dispose();
			}
		}
	}

	private void ProcessTenantScopeContainersForTags(SPComplianceServiceProvider complianceServiceProvider)
	{
		SPTenantComplianceItemContainer sPTenantComplianceItemContainer = null;
		try
		{
			if (tagDictForTenant == null || tagDictForTenant.Count <= 0)
			{
				return;
			}
			_ = Guid.Empty;
			ProtectionCenterUrl = getProtectionCenterUrl();
			_ = string.Empty;
			List<SPComplianceTag> list = tagDictForTenant.Values.ToList();
			BindingScopeInfo scopeInfo = new BindingScopeInfo("All", Workload.SharePoint, isExempt: false);
			sPTenantComplianceItemContainer = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, scopeInfo) as SPTenantComplianceItemContainer;
			foreach (SPComplianceTag item in list)
			{
				ProcessContainerForSingleTag(complianceServiceProvider, sPTenantComplianceItemContainer, item, TagPolicyId, TagPolicyName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19146961u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the Tag based policy for tenant={0};.Error: {1}", tenantId, ex.ToString());
		}
		finally
		{
			sPTenantComplianceItemContainer?.Dispose();
		}
	}

	private void StampEventTags(SPComplianceServiceProvider complianceServiceProvider)
	{
		//IL_0093: Expected O, but got Unknown
		//IL_0503: Expected O, but got Unknown
		//IL_0569: Expected O, but got Unknown
		//IL_07c8: Expected O, but got Unknown
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected O, but got Unknown
		if (!SPComplianceUtility.IsEventBasedRetentionFlightEnabled(policySite))
		{
			ULS.SendTraceTag(22888465u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Event-based retention flight is not enabled on tenant {0}:{1}.", tenantId, policyCenterUrl);
			return;
		}
		ULS.SendTraceTag(22888466u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Start process event event-based retention on tenant {0}:{1}.", tenantId, policyCenterUrl);
		List<SPPolicyEvent> list = null;
		try
		{
			list = policyStore.GetPolicyEvents(Workload.SharePoint, EventStatus.Pending);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(23344463u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Fail to get events. Exception {2}", tenantId, policyCenterUrl, ((object)ex2).ToString());
			return;
		}
		if (list == null || list.Count == 0)
		{
			ULS.SendTraceTag(22836299u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Policy event {0}:{1} doesn't have any events.", tenantId, policyCenterUrl);
			return;
		}
		if (tagDictForTenant == null || tagDictForTenant.Count == 0)
		{
			ULS.SendTraceTag(22836300u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Policy center {0}:{1} doesn't have any tags.", tenantId, policyCenterUrl);
			return;
		}
		try
		{
			Dictionary<Guid, List<BindingScopeInfo>> bindingsForTag = SPComplianceUtility.GetBindingsForTag(policyStore);
			foreach (SPPolicyEvent item in list)
			{
				if (item.EventTags == null || item.EventTags.Length == 0)
				{
					ULS.SendTraceTag(22545112u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0}; Policycenter={1}. Policy event {2}:{3} doesn't have any tags.", tenantId, policyCenterUrl, item.Id, item.Name);
					continue;
				}
				RetentionEventStatus eventStatus = GetEventStatus(item.StatusData);
				int num = eventStatus.NumberOfRetries + 1;
				uint num2 = 0u;
				uint num3 = 0u;
				bool flag = false;
				string[] eventTags = item.EventTags;
				foreach (string text in eventTags)
				{
					SPComplianceTag value;
					if (!Guid.TryParse(text, out var result))
					{
						ULS.SendTraceTag(22888467u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0}; Policycenter={1}. Policy event tag {2}:{3}:{4} is invalid.", tenantId, policyCenterUrl, item.Id, item.Name, text);
					}
					else if (tagsDict.TryGetValue(result, out value))
					{
						if (value == null || !value.IsEventTag)
						{
							continue;
						}
						if (bindingsForTag.TryGetValue(value.TagId, out var value2))
						{
							if (value2 == null)
							{
								continue;
							}
							foreach (BindingScopeInfo item2 in value2)
							{
								using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "EventTagStamping - siteSubscriptionId {0}, tag {1}, binding {2}", new object[3] { tenantId, text, item2.Scope }), TaggingUtilities.ReserveTag(22930250u), TaggingUtilities.ReserveTag(22930251u), TaggingUtilities.ReserveTag(22930252u), string.Empty, tenantId, null, null, (SPLogType)1);
								try
								{
									ULS.SendTraceTag(22951192u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Processing event tag {2} on binding {3}.", tenantId, policyCenterUrl, text, item2.Scope);
									EventTagApplyItemCount = 0u;
									EventTagFailToApplyItemCount = 0u;
									ComplianceItemContainer containerFromScope = GetContainerFromScope(complianceServiceProvider, tenantId, policyCenterUrl, item2);
									SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = (SPSearchComplianceItemPagedReader)complianceServiceProvider.GetPagedReader(containerFromScope);
									sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Hold;
									sPSearchComplianceItemPagedReader.SourceId = SPComplianceConstants.LocalSharePointSourceGuid;
									sPSearchComplianceItemPagedReader.Query = sPSearchComplianceItemPagedReader.GenerateQueryForEventTag(value.TagName, item.AssetIdContentQuery, item.EventDateTime);
									ExpireData(containerFromScope, sPSearchComplianceItemPagedReader, RetentionActionType.TagEvent, value, item.Id, item.Name, delayedDeletionRequired: false, null, item.EventDateTime);
									num2 += EventTagApplyItemCount;
									num3 += EventTagFailToApplyItemCount;
									if (EventTagFailToApplyItemCount != 0)
									{
										flag = true;
										sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException($"There are {EventTagFailToApplyItemCount} items failed to get stamped"));
									}
									else
									{
										sPReliabilityMonitor.Success();
									}
									ULS.SendTraceTag(22930253u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. Stamped items: {2}, Failed items {3}, Tag: {4}, Binding {5}", tenantId, policyCenterUrl, EventTagApplyItemCount, EventTagFailToApplyItemCount, text, item2.Scope);
								}
								catch (QueryMalformedException ex3)
								{
									QueryMalformedException ex4 = ex3;
									flag = true;
									eventStatus.LastException = ((Exception)(object)ex4).Message;
									ULS.SendTraceTag(22930254u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[QueryMalformedException] Tenant={0}; Policycenter={1}. The query is not understable by Search. Exception {2}", tenantId, policyCenterUrl, ((object)ex4).ToString());
									sPReliabilityMonitor.UnexpectedFailure((Exception)(object)ex4);
								}
								catch (SPException ex5)
								{
									SPException ex6 = ex5;
									flag = true;
									eventStatus.LastException = ((Exception)(object)ex6).Message;
									ULS.SendTraceTag(22545113u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[SPException] Tenant={0}; Policycenter={1}. Fail to process tag {2}. Exception {3}", tenantId, policyCenterUrl, text, ((object)ex6).ToString());
									sPReliabilityMonitor.UnexpectedFailure((Exception)(object)ex6);
								}
								catch (Exception ex7)
								{
									flag = true;
									eventStatus.LastException = ex7.Message;
									ULS.SendTraceTag(22836301u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[Generic Exception] Tenant={0}; Policycenter={1}. Fail to process tag {2}. Exception {3}", tenantId, policyCenterUrl, text, ex7.ToString());
									sPReliabilityMonitor.UnexpectedFailure(ex7);
								}
							}
						}
						else
						{
							ULS.SendTraceTag(22951193u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}. There are no bindings for event tag {2}.", tenantId, policyCenterUrl, text);
						}
					}
					else
					{
						ULS.SendTraceTag(22368471u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0}; Policycenter={1}. Tag {2} doesn't exist in the tenant.", tenantId, policyCenterUrl, text);
					}
				}
				if (!flag)
				{
					item.EventStatus = EventStatus.Completed;
					eventStatus.Completed = true;
				}
				else if (num >= 3)
				{
					item.EventStatus = EventStatus.Failed;
					eventStatus.Completed = true;
				}
				else
				{
					item.EventStatus = EventStatus.Pending;
					eventStatus.Completed = false;
				}
				eventStatus.NumberOfRetries = num;
				eventStatus.FailedItems = num3;
				eventStatus.ProcessedItems += num2;
				item.StatusData = eventStatus.ToJson();
				policyStore.UpdatePolicyEvent(item);
			}
			ULS.SendTraceTag(22368472u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}; Finish stamping event tags.", tenantId, policyCenterUrl);
		}
		catch (SPException ex8)
		{
			SPException ex9 = ex8;
			ULS.SendTraceTag(22930255u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[SPException] Tenant={0}; Policycenter={1}; Fail to stamping event tags. Exception {2}", tenantId, policyCenterUrl, ((object)ex9).ToString());
		}
		catch (Exception ex10)
		{
			ULS.SendTraceTag(22930256u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[GenericException] Tenant={0}; Policycenter={1}; Fail to stamping event tags. Exception {2}", tenantId, policyCenterUrl, ex10.ToString());
		}
	}

	private bool ValidateItemForRetention(SPSearchComplianceItemPagedReader reader, SPListItem spListItem, SPFile file)
	{
		if (!string.IsNullOrEmpty(reader.ComplianceTagForQuery))
		{
			string complianceTag = spListItem.ComplianceInfo.ComplianceTag;
			if (string.IsNullOrEmpty(complianceTag) || string.Compare(complianceTag, reader.ComplianceTagForQuery, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(20242499u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4}   since it has different ComplianceTags)", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID);
				return false;
			}
		}
		if (!string.IsNullOrEmpty(reader.RetentionQueryBasedonField))
		{
			DateTime dateTime = DateTime.UtcNow;
			DateTime dateTime2 = DateTime.UtcNow;
			bool flag = false;
			object obj = null;
			try
			{
				switch (reader.RetentionQueryBasedonField)
				{
				case "Created":
					obj = ((SPItem)spListItem)["Created_x0020_Date"];
					if (file != null)
					{
						dateTime2 = file.TimeCreated;
						flag = true;
					}
					break;
				case "LastModifiedTime":
				case "LastModifiedTimeForRetention":
					obj = ((!ShouldValidateUseModified()) ? ((SPItem)spListItem)["Last_x0020_Modified"] : ((SPItem)spListItem)["Modified"]);
					if (file != null)
					{
						dateTime2 = file.TimeLastModified;
						flag = true;
					}
					break;
				case "ComplianceTagWrittenTime":
					obj = ((SPItem)spListItem)["_ComplianceTagWrittenTime"];
					break;
				case "TagEventDate":
					obj = ((SPItem)spListItem)["TagEventDate"];
					break;
				}
				if (obj != null)
				{
					dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(spListItem.ParentList.ParentWeb, (SPDateFormat)0, obj, true);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20242500u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Cannot get the item date Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3}  item {4} ,error {5})", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, ex);
			}
			if (flag && dateTime2 < dateTime)
			{
				dateTime = dateTime2;
			}
			if (dateTime > reader.RetentionQueryBackDateUTC)
			{
				bool flag2 = false;
				if ((DateTime.UtcNow - dateTime).TotalHours < 24.0)
				{
					flag2 = true;
				}
				if (flag2)
				{
					ULS.SendTraceTag(20242501u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring for date time mismatch item {4}, Query DateTime {5}, actual Item DateTime {6} )", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, reader.RetentionQueryBackDateUTC, dateTime);
				}
				else
				{
					ULS.SendTraceTag(22327768u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring for date time mismatch item {4}, Query DateTime {5}, actual Item DateTime {6} )", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, reader.RetentionQueryBackDateUTC, dateTime);
				}
				return false;
			}
		}
		return true;
	}

	private void ExpireItemsCore(SPSearchComplianceItemPagedReader reader, RetentionActionType actiontype, SPComplianceTag tagtoApply, Guid PolicyId, string policyName, bool delayedDeletionRequired, List<string> excludedUrls, DateTime? eventTime = null, SPComplianceTag tagtoRetent = null, bool bIsTenantContainer = false)
	{
		//IL_13fa: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Invalid comparison between Unknown and I4
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		reader.Credentials = credentials;
		IEnumerable<ComplianceItem> nextPage = reader.GetNextPage();
		while (nextPage != null)
		{
			if ((actiontype == RetentionActionType.Recycle || actiontype == RetentionActionType.Delete) && delayedDeletionRequired && SPComplianceUtility.IsIPDelayedDeletionFlightEnabled(policySite))
			{
				num++;
				DelayedDeletionItemsCount += (uint)reader.PageSize;
				nextPage = reader.GetNextPage();
				continue;
			}
			num++;
			int num2 = 0;
			int num3 = 0;
			string text = string.Empty;
			Guid[] array = new Guid[1];
			try
			{
				foreach (ComplianceItem item in nextPage)
				{
					num2++;
					bool flag = false;
					if (!(item is SPListItemComplianceItem sPListItemComplianceItem))
					{
						ULS.SendTraceTag(21514309u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The ComplianceItem {0} selected is not a SPListComplianceItem. Please check search criteria.", item.DisplayName);
						continue;
					}
					SPListItem spListItem = sPListItemComplianceItem.ListItem;
					if (spListItem == null)
					{
						ULS.SendTraceTag(21514310u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The SPListItemComplianceItem {0} selected doest not have a ListItem. Please check search criteria.", sPListItemComplianceItem.DisplayName);
						continue;
					}
					if (spListItem.Web.Site.ReadOnly)
					{
						ULS.SendTraceTag(24417306u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} , since the Site is in readonly state.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
						continue;
					}
					if ((actiontype == RetentionActionType.Delete || actiontype == RetentionActionType.Recycle) && IsBlockedDelete(spListItem))
					{
						ULS.SendTraceTag(19677916u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5}  since it either has TagPolicyHold or is on legacy hold or is a record.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
						continue;
					}
					if (PreservationUtility.IsPreservationList(spListItem.ParentList))
					{
						switch (actiontype)
						{
						case RetentionActionType.Delete:
						case RetentionActionType.Recycle:
							ULS.SendTraceTag(18715333u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} since it is the preservation library", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
							continue;
						case RetentionActionType.TagDelete:
							if (spListItem.ComplianceInfo.TagPolicyHold)
							{
								ULS.SendTraceTag(23094096u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Reset the blockDelete bit for tagged item {4} for action {5} since it is the preservation library", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
								flag = true;
								break;
							}
							ULS.SendTraceTag(23094097u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring tagged item {4} for action {5} since it is the preservation library", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
							continue;
						}
					}
					if (ShouldUseDecodedUrlToExclude())
					{
						string currentWeburl = spListItem.Web.Url + '/';
						if ((actiontype == RetentionActionType.Delete || actiontype == RetentionActionType.Recycle || actiontype == RetentionActionType.ApplyTag) && ((excludedUrls != null && excludedUrls.Any((string t) => currentWeburl.StartsWith(t + '/'))) || (bIsTenantContainer && bShouldExculeRootSite && spListItem.Web.Site.ServerRelativeUrl == "/") || (bIsTenantContainer && bShouldExculeRootWeb && spListItem.Web.ServerRelativeUrl == "/")))
						{
							ULS.SendTraceTag(37003664u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} since its parent site/web has its own retention policy.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
							continue;
						}
					}
					else if ((actiontype == RetentionActionType.Delete || actiontype == RetentionActionType.Recycle || actiontype == RetentionActionType.ApplyTag) && excludedUrls != null && excludedUrls.Any((string t) => ((SPItem)spListItem)["EncodedAbsUrl"].ToString().StartsWith(t)))
					{
						ULS.SendTraceTag(18715334u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} since its parent site/web has its own retention policy.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
						continue;
					}
					try
					{
						SPFolder folder = spListItem.Folder;
						if (folder != null && (!ShouldHandleOneNoteDelete() || !PreservationUtility.IsOneNoteItem(spListItem) || (actiontype != RetentionActionType.Recycle && actiontype != RetentionActionType.Delete)))
						{
							ULS.SendTraceTag(20304857u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} since it is a folder.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
							continue;
						}
						SPFile file = spListItem.File;
						if (file != null && (int)file.CheckOutType != 2)
						{
							file.UndoCheckOut();
						}
						switch (actiontype)
						{
						case RetentionActionType.ApplyTag:
						{
							string complianceTag4 = spListItem.ComplianceInfo.ComplianceTag;
							bool flag3 = spListItem.ComplianceInfo.IsComplianceFlagsBitOn((ComplianceFlags)2);
							if (!flag3 && tagtoApply != null && tagtoApply.TagName != complianceTag4)
							{
								AuditOverwriteUserScope val6 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									spListItem.ComplianceInfo.ComplianceTag = tagtoApply.TagName;
									spListItem.ComplianceInfo.TagPolicyHold = tagtoApply.BlockDelete;
									spListItem.ComplianceInfo.TagPolicyRecord = tagtoApply.BlockEdit;
									spListItem.ComplianceInfo.Update();
								}
								finally
								{
									((IDisposable)val6)?.Dispose();
								}
								ApplyTagItemCount++;
								num3++;
							}
							else if (flag3 && tagtoApply != null && tagtoApply.TagName != complianceTag4)
							{
								ULS.SendTraceTag(35973088u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skip apply tag since tag has being explictily applied before  Tenant={0};Site={1};Web={2};List={3}, item {4}; existing Tag {5}.tag to apply {6} ", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, complianceTag4, tagtoApply.TagName);
							}
							continue;
						}
						case RetentionActionType.ResetTag:
						{
							if (!ValidateItemForRetention(reader, spListItem, file))
							{
								continue;
							}
							string complianceTag2 = spListItem.ComplianceInfo.ComplianceTag;
							bool tagPolicyHold = spListItem.ComplianceInfo.TagPolicyHold;
							if (!string.IsNullOrEmpty(complianceTag2) && tagPolicyHold && reader.ComplianceTagForQuery == complianceTag2)
							{
								AuditOverwriteUserScope val3 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									spListItem.ComplianceInfo.TagPolicyHold = false;
									spListItem.ComplianceInfo.Update();
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
								ResetTagItemCount++;
								num3++;
							}
							continue;
						}
						case RetentionActionType.TagReview:
							_ = spListItem.ComplianceInfo.ComplianceTag;
							if (ValidateItemForRetention(reader, spListItem, file))
							{
								AuditOverwriteUserScope val5 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									ReviewTaggedItem(spListItem, tagtoRetent);
								}
								finally
								{
									((IDisposable)val5)?.Dispose();
								}
							}
							num3++;
							continue;
						case RetentionActionType.TagDelete:
						{
							string complianceTag3 = spListItem.ComplianceInfo.ComplianceTag;
							bool tagPolicyRecord = spListItem.ComplianceInfo.TagPolicyRecord;
							SPWeb web = spListItem.Web;
							if (ValidateItemForRetention(reader, spListItem, file))
							{
								AuditOverwriteUserScope val4 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									if (!flag)
									{
										Guid empty = Guid.Empty;
										if (tagPolicyRecord)
										{
											if (file != null)
											{
												SPFile.WriteFileActivityLogWithLabel(file, (SharePointAuditOperation)179, file.Path, complianceTag3, complianceTag3);
											}
											else
											{
												SPFile.WriteFileActivityLog(spListItem.Web, spListItem.UniqueId, spListItem.ParentList.ID, ((SPItem)spListItem).ID.ToString(CultureInfo.InvariantCulture), spListItem.FileSystemObjectType, (string)null, spListItem.Url, spListItem.Web.WebTemplateId, ((SPPrincipal)spListItem.Web.CurrentUser).LoginName, (string)null, (string)null, (SharePointAuditOperation)179, default(Guid), default(Guid), spListItem.Web.ID, (string)null, complianceTag3, complianceTag3, 0L);
											}
										}
										empty = ((file != null) ? file.RecyclebyRetention() : spListItem.RecycleByRetention());
										if (tagPolicyRecord)
										{
											array[0] = empty;
											web.RecycleBin.MoveToSecondStage(array);
										}
										DeleteByTagRententionItemCount++;
									}
									else
									{
										spListItem.ComplianceInfo.TagPolicyHold = false;
										spListItem.ComplianceInfo.Update();
										ResetTagItemCount++;
									}
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							}
							num3++;
							continue;
						}
						case RetentionActionType.TagUntagging:
						case RetentionActionType.TagReStamp:
							if (ValidateItemForRetention(reader, spListItem, file))
							{
								AuditOverwriteUserScope val2 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									if (actiontype == RetentionActionType.TagReStamp)
									{
										if (tagtoApply != null)
										{
											spListItem.ComplianceInfo.TagPolicyHold = tagtoApply.BlockDelete;
											spListItem.ComplianceInfo.TagPolicyRecord = tagtoApply.BlockEdit;
											spListItem.ComplianceInfo.Update();
										}
									}
									else
									{
										spListItem.ComplianceInfo.ComplianceTag = null;
										spListItem.ComplianceInfo.TagPolicyHold = false;
									}
									spListItem.ComplianceInfo.Update();
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
							num3++;
							continue;
						case RetentionActionType.TagEvent:
						{
							bool flag2 = tagtoApply?.IsEventTag ?? false;
							string complianceTag = spListItem.ComplianceInfo.ComplianceTag;
							if (flag2 && !string.IsNullOrEmpty(complianceTag) && string.Compare(complianceTag, tagtoApply.TagName, StringComparison.OrdinalIgnoreCase) == 0)
							{
								ULS.SendTraceTag(22836302u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing event tags on tenant {0}", tenantId);
								try
								{
									if (ShouldUseLabelEventDate())
									{
										SPList parentList = spListItem.ParentList;
										if (!parentList.Fields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
										{
											ULS.SendTraceTag(24159383u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Site={1};Web={2};List={3}. Adding event date column to list", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, parentList.ID);
											EnsureTagEventDateField(parentList);
										}
										if (PreservationUtility.IsPreservationList(spListItem.ParentList))
										{
											using (EventReceiverUtility.GetDisabledEventFiringScope())
											{
												SetEventTime(spListItem, eventTime);
											}
										}
										else
										{
											SetEventTime(spListItem, eventTime);
										}
									}
									else
									{
										AuditOverwriteUserScope val = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
										try
										{
											spListItem.ComplianceInfo.ComplianceTag = tagtoApply.TagName;
											spListItem.ComplianceInfo.TagPolicyHold = true;
											spListItem.ComplianceInfo.ComplianceTagWrittenTime = (eventTime.HasValue ? eventTime.Value : DateTime.MaxValue);
											spListItem.ComplianceInfo.ComplianceTagUserId = spListItem.ComplianceInfo.ComplianceTagUserId;
											spListItem.ComplianceInfo.Update();
										}
										finally
										{
											((IDisposable)val)?.Dispose();
										}
									}
									EventTagApplyItemCount++;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(22368473u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to stamp event tag on list item. Tenant={0};Site={1};Web={2};List={3}, item {4}. Exception: {5}", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, ex.ToString());
									EventTagFailToApplyItemCount++;
								}
								num3++;
							}
							else
							{
								ULS.SendTraceTag(25179030u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4}  with tag {5} skip stamp event data  since it has different ComplianceTags or tag to apply is not event)", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, complianceTag);
							}
							continue;
						}
						}
						if (tenantHoldSettings == null || (tenantHoldSettings != null && !tenantHoldSettings.IsOnHold(spListItem, PreservationUtility.GetCreatedDate(spListItem), PreservationUtility.GetModifiedDate(spListItem))))
						{
							if (CheckItemBeforeDelete(reader, spListItem, file))
							{
								AuditOverwriteUserScope val7 = AuditOverwriteUserScope.CreateAuditOverwriteUserScope(policyName, PolicyId.ToString(), (UserType)7, tenantId.ToString());
								try
								{
									if (actiontype == RetentionActionType.Recycle)
									{
										if (file != null)
										{
											file.Recycle();
										}
										else
										{
											spListItem.Recycle();
										}
									}
									else if (file != null)
									{
										file.Delete();
									}
									else
									{
										((SPItem)spListItem).Delete();
									}
								}
								finally
								{
									((IDisposable)val7)?.Dispose();
								}
								DeleteRententionItemCount++;
							}
							num3++;
						}
						else
						{
							ULS.SendTraceTag(25170567u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring item {4} for action {5} since Tenant is on hold.", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(18715335u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0};Site={1};Web={2};List={3}: Fail to process item {4} for action {5}.  Error: {6}", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, actiontype, ex2);
					}
				}
			}
			catch (Win32Exception ex3)
			{
				text = ex3.ToString();
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				text = ((object)ex5).ToString();
			}
			catch (DirectoryNotFoundException ex6)
			{
				text = ex6.ToString();
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(22062082u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to process the page. Error: {0}", text);
			}
			ULS.SendTraceTag(18715337u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Page: {0}, ItemsRead: {1}, ItemsProcessed {2}, ActionType {3}", num, num2, num3, actiontype);
			if (reader.InLastPage)
			{
				ULS.SendTraceTag(20063195u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Finishing processing the last page. Total page reads {0}, actionType {1}", num, actiontype);
				break;
			}
			nextPage = reader.GetNextPage();
		}
	}

	private void ExpireData(ComplianceItemContainer container, SPSearchComplianceItemPagedReader reader, RetentionActionType actiontype, SPComplianceTag tagtoApply, Guid policyId, string policyName, bool delayedDeletionRequired, List<string> excludedUrls, DateTime? taggingTime = null, SPComplianceTag tagtoRetent = null)
	{
		//IL_0038: Expected O, but got Unknown
		try
		{
			bool bIsTenantContainer = false;
			if (ShouldUseDecodedUrlToExclude() && (container is SPTemplateComplianceItemContainer || container is SPTenantComplianceItemContainer))
			{
				bIsTenantContainer = true;
			}
			ExpireItemsCore(reader, actiontype, tagtoApply, policyId, policyName, delayedDeletionRequired, excludedUrls, taggingTime, tagtoRetent, bIsTenantContainer);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(18715338u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0};Policycenter={1}. Fail to process data expiration for container {2}. Error {3}", tenantId, policyCenterUrl, container.Id, ((object)ex2).ToString());
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18715339u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant={0};Policycenter={1}. Fail to retrieve data for expiration for container {2}. Error {3}", tenantId, policyCenterUrl, container.Id, ex3.ToString());
			throw;
		}
	}

	private void ProcessContainerForPolicy(SPComplianceServiceProvider complianceServiceProvider, ComplianceItemContainer container, List<ComplianceItemContainer> excludedContainers, Guid policyId, string policyName, Guid? ruleId = null, List<string> excludedUrls = null)
	{
		ULS.SendTraceTag(19768389u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start processing container {0}, policy {1}, tenant {2}.", container.Id, policyId, tenantId);
		try
		{
			SPPolicyDefinition sPPolicyDefinition = policyStore.GetSPPolicyDefinition(policyId);
			if (sPPolicyDefinition == null || ((sPPolicyDefinition.Scenario != PolicyScenario.Hold || !sPPolicyDefinition.Enabled) && sPPolicyDefinition.Scenario != PolicyScenario.Retention))
			{
				return;
			}
			Guid? defaultPolicyRuleConfigId = sPPolicyDefinition.DefaultPolicyRuleConfigId;
			List<SPPolicyRule> list = retentionDictPolicyRules[policyId];
			if (ruleId.HasValue && ruleId.HasValue)
			{
				list = list.Where((SPPolicyRule r) => r.Identity == ruleId.Value).ToList();
			}
			if (list == null)
			{
				return;
			}
			foreach (SPPolicyRule item in list)
			{
				ULS.SendTraceTag(19768390u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start processing rule {0} on container {1}, policy {2}, tenant {3}.", item.Identity, container.Id, policyId, tenantId);
				if (item.Mode != Mode.Enforce || ((item.Scenario != PolicyScenario.Hold || !item.Enabled) && item.Scenario != PolicyScenario.Retention) || (ruleId.HasValue && ruleId.HasValue) || SPComplianceUtility.IsDefaultRetentionRuleOrApplyTagRule(item, defaultPolicyRuleConfigId, tagsDict))
				{
					try
					{
						ULS.SendTraceTag(19768391u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing retention rule rule {0} on container {1}, policy {2}, tenant {3}.", item.Identity, container.Id, policyId, tenantId);
						item.Rule.WhenChangedUtc = ((!item.WhenChangedUTC.HasValue) ? item.WhenCreatedUTC : item.WhenChangedUTC);
						ProcessContainerForRule(complianceServiceProvider, container, excludedContainers, policyId, policyName, item.Rule, excludedUrls);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19720348u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the rule  tenant={0}. rule {1};.Error: {2}", tenantId, item.Identity, ex.ToString());
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19784347u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to process the policy  tenant={0}. Policy Id {1}, Policy Name {2};.Error: {3}", tenantId, policyId, policyName, ex2.ToString());
		}
	}

	private void ProcessContainerForRule(SPComplianceServiceProvider complianceServiceProvider, ComplianceItemContainer container, List<ComplianceItemContainer> excludedContainers, Guid policyId, string policyName, PolicyRule rule, List<string> excludedUrls = null)
	{
		//IL_0407: Expected O, but got Unknown
		ExceptionDispatchInfo exceptionDispatchInfo = null;
		string text = null;
		SPComplianceTag tagtoapply = null;
		SPComplianceTag spTag = null;
		RetentionActionType retentionActionType = RetentionActionType.NoAction;
		try
		{
			retentionActionType = GetActionType(rule, out tagtoapply, out spTag);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36791304u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}, Policycenter={1}, Container={2}, Rule={3}. Failed to process container for rule. Error: {4}", tenantId, policyCenterUrl, container.Id, rule.Name, ex.ToString());
		}
		uint startTag;
		uint successTag;
		uint unexpectedFailureTag;
		if ((retentionActionType == RetentionActionType.ApplyTag || retentionActionType == RetentionActionType.TagSelfApply) && container != null && !container.IsExempt)
		{
			startTag = TaggingUtilities.ReserveTag(36791305u);
			successTag = TaggingUtilities.ReserveTag(36791306u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(36791307u);
			text = string.Format(CultureInfo.InvariantCulture, "ProcessContainerForApplyTagRule - siteSubscriptionId {0} - rule {1}", new object[2] { tenantId, rule.Name });
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(21514311u);
			successTag = TaggingUtilities.ReserveTag(21514312u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(21514313u);
			text = string.Format(CultureInfo.InvariantCulture, "ProcessContainerForRule - siteSubscriptionId {0} - rule {1}", new object[2] { tenantId, rule.Name });
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(text, startTag, successTag, unexpectedFailureTag, string.Empty, tenantId, null, null, (SPLogType)1))
		{
			bool flag = true;
			bool flag2 = false;
			try
			{
				if ((retentionActionType == RetentionActionType.Delete || retentionActionType == RetentionActionType.Recycle || retentionActionType == RetentionActionType.ApplyTag || retentionActionType == RetentionActionType.TagSelfApply) && container != null && !container.IsExempt)
				{
					if (retentionActionType == RetentionActionType.ApplyTag || retentionActionType == RetentionActionType.TagSelfApply)
					{
						flag = false;
						excludedContainers = null;
						excludedUrls = ((!(container is SPTenantComplianceItemContainer) || !retentionDictPolicyExemptUrls.ContainsKey(policyId)) ? null : retentionDictPolicyExemptUrls[policyId]);
					}
					Condition condition = rule.Condition;
					SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = ((excludedContainers != null) ? ((SPSearchComplianceItemPagedReader)complianceServiceProvider.GetPagedReader(container, excludedContainers, filterResults: false)) : ((SPSearchComplianceItemPagedReader)complianceServiceProvider.GetPagedReader(container)));
					sPSearchComplianceItemPagedReader.SourceId = SPComplianceConstants.LocalSharePointSourceGuid;
					ULS.SendTraceTag(19768392u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start applying action {0} on container {1}, policy {2}, tenant {3}.", retentionActionType, container.Id, policyId, tenantId);
					switch (retentionActionType)
					{
					case RetentionActionType.ApplyTag:
						if (condition is QueryPredicate queryPredicate)
						{
							condition = queryPredicate.SubCondition;
						}
						sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Dlp;
						sPSearchComplianceItemPagedReader.ExclusiveComplianceTag = tagtoapply.TagName;
						sPSearchComplianceItemPagedReader.IncludeListItem = true;
						sPSearchComplianceItemPagedReader.CustomizedCondition = condition;
						break;
					case RetentionActionType.TagSelfApply:
						sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Dlp;
						sPSearchComplianceItemPagedReader.ExclusiveComplianceTag = tagtoapply.TagName;
						sPSearchComplianceItemPagedReader.IncludeListItem = true;
						sPSearchComplianceItemPagedReader.CustomizedCondition = ConditionFromTagApplyCondition(tagtoapply.ApplyTagCondition);
						break;
					default:
					{
						sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Hold;
						string text2 = condition.ToString();
						try
						{
							sPSearchComplianceItemPagedReader.Condition = condition;
						}
						catch (ArgumentOutOfRangeException ex2)
						{
							flag2 = true;
							ULS.SendTraceTag(22156062u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}, Policycenter={1}, Container={2}, Rule={3}. Condition {4} . Retention duration is too long, skip  process container for rule. Error: {5}", tenantId, policyCenterUrl, container.Id, rule.Name, text2, ex2.ToString());
						}
						catch (NotSupportedException ex3)
						{
							flag2 = true;
							ULS.SendTraceTag(22156240u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}, Policycenter={1}, Container={2}, Rule={3}. Condition {4} . Retention condition contain unsupport element, skip  process container for rule. Error: {5}", tenantId, policyCenterUrl, container.Id, rule.Name, text2, ex3.ToString());
						}
						break;
					}
					}
					if (!flag2)
					{
						ExpireData(container, sPSearchComplianceItemPagedReader, retentionActionType, tagtoapply, policyId, policyName, DelayedDeletionRequired(rule), excludedUrls);
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (QueryMalformedException ex4)
			{
				QueryMalformedException ex5 = ex4;
				ULS.SendTraceTag(21606415u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}, Policycenter={1}, Container={2}, Rule={3}. The query is not understandable by the search engine. Error: {4}", tenantId, policyCenterUrl, container.Id, rule.Name, ((object)ex5).ToString());
				if (flag)
				{
					exceptionDispatchInfo = ExceptionDispatchInfo.Capture((Exception)(object)ex5);
					sPReliabilityMonitor.UnexpectedFailure((Exception)(object)ex5);
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex6)
			{
				exceptionDispatchInfo = ExceptionDispatchInfo.Capture(ex6);
				ULS.SendTraceTag(21514314u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}, Policycenter={1}, Container={2}, Rule={3}. Failed to process container for rule. Error: {4}", tenantId, policyCenterUrl, container.Id, rule.Name, ex6.ToString());
				sPReliabilityMonitor.UnexpectedFailure(ex6);
			}
		}
		exceptionDispatchInfo?.Throw();
	}

	private void ProcessContainerForSingleTag(SPComplianceServiceProvider complianceServiceProvider, ComplianceItemContainer container, SPComplianceTag complianceTag, Guid PolicyId, string PolicyName)
	{
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		if (complianceTag == null)
		{
			return;
		}
		if (complianceTag.TagDuration == 0 || !complianceTag.HasRetentionAction || complianceTag.TagDuration > 36500)
		{
			ULS.SendTraceTag(19662786u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Policycenter={1}. skip retrieve data for expiration for container {2}. Tag {3}, Duration {4} because it is keep for ever or it is record. or the TagDruation is too long", tenantId, policyCenterUrl, container.Id, complianceTag.TagName, complianceTag.TagDuration);
			return;
		}
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "ProcessContainerForTag - siteSubscriptionId {0} - Tag {1}", new object[2] { tenantId, complianceTag.TagName });
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(21782739u), TaggingUtilities.ReserveTag(21782740u), TaggingUtilities.ReserveTag(21782741u), string.Empty, tenantId, null, null, (SPLogType)1);
		try
		{
			Condition condition = complianceTag.Condition;
			ULS.SendTraceTag(19146962u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Policycenter={1}. start  to retrieve data for expiration for container {2}. Tag {3}.", tenantId, policyCenterUrl, container.Id, complianceTag.TagName);
			SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = (SPSearchComplianceItemPagedReader)complianceServiceProvider.GetPagedReader(container);
			sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Hold;
			sPSearchComplianceItemPagedReader.IncludeAllWorkloads = true;
			sPSearchComplianceItemPagedReader.IncludeListItem = true;
			sPSearchComplianceItemPagedReader.Condition = new QueryPredicate(condition);
			sPSearchComplianceItemPagedReader.SourceId = SPComplianceConstants.LocalSharePointSourceGuid;
			RetentionActionType actiontype = RetentionActionType.TagDelete;
			uint num = 0u;
			uint num2 = 0u;
			if (!string.IsNullOrEmpty(complianceTag.ReviewerEmail))
			{
				if (reviewCenterWeb == null)
				{
					if (!bTriedToCreateReviewCenter)
					{
						SPComplianceUtility.EnsureReviewCenter(policySite, complianceTag.TagName, complianceTag.ReviewerEmail);
						bTriedToCreateReviewCenter = true;
						reviewCenterUrl = SPComplianceUtility.GetReviewCenterUrl(policyWeb);
						if (!string.IsNullOrEmpty(reviewCenterUrl))
						{
							reviewCenterSite = new SPSite(reviewCenterUrl);
							reviewCenterWeb = reviewCenterSite.RootWeb;
						}
					}
					if (reviewCenterWeb == null)
					{
						Exception ex = (Exception)new SPException("No Review Center for tag " + complianceTag.TagName);
						ULS.SendTraceTag(21782742u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0};Policycenter={1}. Has Review tag, but no review center", tenantId, policyCenterUrl, container.Id, complianceTag.TagName, ex.ToString());
						throw ex;
					}
				}
				actiontype = RetentionActionType.TagReview;
				num = StartDepositItemCount;
				num2 = CompletedDepositItemCount;
			}
			else if (!complianceTag.AutoDelete)
			{
				actiontype = RetentionActionType.ResetTag;
			}
			ExpireData(container, sPSearchComplianceItemPagedReader, actiontype, null, PolicyId, PolicyName, delayedDeletionRequired: false, null, null, complianceTag);
			if (!string.IsNullOrEmpty(complianceTag.ReviewerEmail))
			{
				int num3 = (int)(StartDepositItemCount - num);
				if (num3 > 0 && !SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(policySite))
				{
					SendReviewNotification(complianceTag, num3, bPendingReview: true);
				}
				int num4 = (int)(CompletedDepositItemCount - num2);
				if (num4 > 0 && !SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(policySite))
				{
					SendReviewNotification(complianceTag, num4, bPendingReview: false);
				}
				SPComplianceUtility.EnsureReviewItemsTagFolderPermissions(reviewCenterWeb, complianceTag.TagName, complianceTag.ReviewerEmail);
			}
			else
			{
				RemoveReviewItemsTagFolder(complianceTag.TagName);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19146963u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0};Policycenter={1}. Fail to retrieve data for expiration for container {2}. Tag {3}. Error {4}", tenantId, policyCenterUrl, container.Id, complianceTag.TagName, ex2.ToString());
			sPReliabilityMonitor.UnexpectedFailure(ex2);
		}
	}

	private AndCondition GetUnTaggingCondition(SPComplianceTag complianceTag, DateTime TaggedDateUTC)
	{
		AndCondition andCondition = new AndCondition();
		andCondition.SubConditions.Add(new EqualPredicate(new Property("Item.ComplianceTag", typeof(string)), new List<string>(1) { complianceTag.TagName }));
		return andCondition;
	}

	private void RemoveReviewItemsTagFolder(string tagName)
	{
		try
		{
			if (reviewCenterWeb == null || string.IsNullOrEmpty(tagName))
			{
				return;
			}
			SPList list = EcmCommonUrls.GetList(reviewCenterWeb, EcmCommonUrls.Id.ReviewItemsList);
			if (list != null)
			{
				string text = SPComplianceUtility.EncodeForSubFolder(tagName);
				SPResourcePath rootFolderPath = list.RootFolderPath;
				SPResourcePath val = SPUrlUtility.CombineUrl(rootFolderPath, SPResourcePath.FromDecodedUrl(text));
				SPFolder folder = reviewCenterWeb.GetFolder(val);
				if (folder != null && folder.Exists)
				{
					folder.Delete();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23625928u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "RemoveReviewItemsTagFolder failed for Tag {0}. Exception: {1}", tagName, ex.ToString());
		}
	}

	public void ProcessForSingleTagReTag(string siteUrl, string tagName, DateTime TaggedDateUTC)
	{
		ProcessForSingleTagUntagOrRetag(siteUrl, tagName, TaggedDateUTC, bRetag: true);
	}

	public void ProcessForSingleTagUntag(string siteUrl, string tagName, DateTime TaggedDateUTC)
	{
		ProcessForSingleTagUntagOrRetag(siteUrl, tagName, TaggedDateUTC);
	}

	private void ProcessForSingleTagUntagOrRetag(string siteUrl, string tagName, DateTime TaggedDateUTC, bool bRetag = false)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		ComplianceItemContainer container = null;
		SPComplianceServiceProvider sPComplianceServiceProvider = new SPComplianceServiceProvider(policySite.ContentDatabase);
		SPComplianceTag sPComplianceTag = tagDictForTenant[tagName];
		if (sPComplianceTag == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(siteUrl))
		{
			BindingScopeInfo scopeInfo = new BindingScopeInfo("All", Workload.SharePoint, isExempt: false);
			container = GetContainerFromScope(sPComplianceServiceProvider, tenantId, policyCenterUrl, scopeInfo) as SPTenantComplianceItemContainer;
		}
		else
		{
			SPSite val = new SPSite(siteUrl);
			try
			{
				if (val.SiteSubscription != null)
				{
					Guid guid = SPSiteSubscriptionIdentifier.op_Implicit(val.SiteSubscription.Id);
					if (guid != tenantId)
					{
						throw new SPException($"the site {siteUrl} does not belong to the tenant {tenantId} ");
					}
				}
				SPContainerId sPContainerId = SPContainerId.CreateFromSite(val);
				container = sPComplianceServiceProvider.GetComplianceItemContainer(tenantId.ToString(), sPContainerId.ToString());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ProcessContainerForSingleTagUntagOrRetag(sPComplianceServiceProvider, container, sPComplianceTag, TaggedDateUTC, sPComplianceTag.TagId, sPComplianceTag.TagName, bRetag);
	}

	private void ProcessContainerForSingleTagUntagOrRetag(SPComplianceServiceProvider complianceServiceProvider, ComplianceItemContainer container, SPComplianceTag complianceTag, DateTime TaggedDateUTC, Guid PolicyId, string PolicyName, bool bRetag)
	{
		if (complianceTag == null)
		{
			return;
		}
		SPComplianceTag tagtoApply = null;
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "ProcessContainerForSingleTagUntag - siteSubscriptionId {0} - Tag {1}", new object[2] { tenantId, complianceTag.TagName });
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, TaggingUtilities.ReserveTag(21845077u), TaggingUtilities.ReserveTag(21845078u), TaggingUtilities.ReserveTag(21845079u), string.Empty, tenantId, null, null, (SPLogType)1);
		try
		{
			Condition unTaggingCondition = GetUnTaggingCondition(complianceTag, TaggedDateUTC);
			ULS.SendTraceTag(21845080u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0};Policycenter={1}. start  to retrieve data for expiration for container {2}. Tag {3}.", tenantId, policyCenterUrl, container.Id, complianceTag.TagName);
			SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = (SPSearchComplianceItemPagedReader)complianceServiceProvider.GetPagedReader(container);
			sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Hold;
			sPSearchComplianceItemPagedReader.IncludeAllWorkloads = true;
			sPSearchComplianceItemPagedReader.UnTaggingQuery = true;
			sPSearchComplianceItemPagedReader.RetentionQueryBackDateUTC = TaggedDateUTC;
			sPSearchComplianceItemPagedReader.RetentionQueryBasedonField = SPSearchComplianceItemPagedReader.TaggedManagedProperty;
			sPSearchComplianceItemPagedReader.IncludeListItem = true;
			sPSearchComplianceItemPagedReader.Condition = new QueryPredicate(unTaggingCondition);
			sPSearchComplianceItemPagedReader.SourceId = SPComplianceConstants.LocalSharePointSourceGuid;
			RetentionActionType actiontype = RetentionActionType.TagUntagging;
			if (bRetag)
			{
				actiontype = RetentionActionType.TagReStamp;
				tagtoApply = complianceTag;
			}
			ExpireData(container, sPSearchComplianceItemPagedReader, actiontype, tagtoApply, PolicyId, PolicyName, delayedDeletionRequired: false, null);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21845081u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0};Policycenter={1}. Fail to retrieve data for expiration for container {2}. Tag {3}. Error {4}", tenantId, policyCenterUrl, container.Id, complianceTag.TagName, ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(ex);
		}
	}

	private ComplianceItemContainer GetContainerFromScope(SPComplianceServiceProvider complianceServiceProvider, Guid tenantId, string policyCenterUrl, BindingScopeInfo scopeInfo)
	{
		if (scopeInfo.Scope == "All")
		{
			return new SPTenantComplianceItemContainer(tenantId, policyCenterUrl, scopeInfo);
		}
		return complianceServiceProvider.GetComplianceItemContainer(this.tenantId.ToString(), scopeInfo.Scope, scopeInfo.Workload, scopeInfo.IsExempt);
	}

	private RetentionActionType GetActionType(PolicyRule rule, out SPComplianceTag tagtoapply, out SPComplianceTag spTag)
	{
		RetentionActionType result = RetentionActionType.NoAction;
		tagtoapply = null;
		spTag = null;
		int propertyValue = 0;
		string propertyName = string.Empty;
		if (SPComplianceUtility.IsTagBasedRule(rule))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				spTag = SPComplianceUtility.ConvertComplianceTagRuleToSPTag(rule);
				if (spTag != null)
				{
					flag2 = true;
					flag = spTag.AutoDelete;
				}
				else
				{
					flag2 = false;
					Guid tagIdFromRule = SPComplianceUtility.GetTagIdFromRule(rule);
					if (tagIdFromRule != Guid.Empty && tagsDict.TryGetValue(tagIdFromRule, out spTag) && spTag.ApplyTagCondition != null)
					{
						tagtoapply = spTag;
						flag3 = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20193546u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the actionType  from  the rule  tenant={0}. rule {1}, exception {2}", tenantId, rule.Name, ex.ToString());
				flag2 = false;
			}
			if (flag2)
			{
				if (flag)
				{
					return RetentionActionType.TagDelete;
				}
				return RetentionActionType.ResetTag;
			}
			if (flag3)
			{
				return RetentionActionType.TagSelfApply;
			}
			return RetentionActionType.NoAction;
		}
		if (rule.Actions.Count != 0)
		{
			Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action = rule.Actions[0];
			if (action is SPDeleteAction || action is SPRecycleAction)
			{
				if (rule.Condition is QueryPredicate queryPredicate)
				{
					GreaterThanPredicate greaterThanPredicate = null;
					if (queryPredicate.SubCondition is GreaterThanPredicate greaterThanPredicate2)
					{
						propertyValue = (int)greaterThanPredicate2.Value.ParsedValue;
						propertyName = greaterThanPredicate2.Name;
					}
				}
				if (propertyName == string.Empty || propertyValue == 0)
				{
					return RetentionActionType.NoAction;
				}
				if (action is SPDeleteAction)
				{
					return RetentionActionType.Delete;
				}
				return RetentionActionType.Recycle;
			}
			if (action is SPApplyTagAction)
			{
				SPApplyTagAction sPApplyTagAction = action as SPApplyTagAction;
				string tagName = sPApplyTagAction.TagName;
				if (tagDictForTenant != null && tagDictForTenant.Count > 0 && !string.IsNullOrEmpty(tagName))
				{
					if (tagDictForTenant.TryGetValue(tagName, out tagtoapply) && tagtoapply != null)
					{
						return RetentionActionType.ApplyTag;
					}
					tagtoapply = null;
					return RetentionActionType.NoAction;
				}
				return RetentionActionType.NoAction;
			}
		}
		try
		{
			RetentionComplianceAction complianceRetentionAction = SPComplianceUtility.GetComplianceRetentionAction(rule);
			if (complianceRetentionAction == RetentionComplianceAction.KeepAndDelete || complianceRetentionAction == RetentionComplianceAction.Delete)
			{
				SPComplianceUtility.GetUnifiedRetentionProperty(rule, out propertyName, out propertyValue);
				if (propertyName == string.Empty || propertyValue == 0)
				{
					return RetentionActionType.NoAction;
				}
				return RetentionActionType.Recycle;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19720349u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the ComplianceRetentionAction  from  the rule  tenant={0}. rule {1};.Error: {2}", tenantId, rule.Name, ex2.ToString());
		}
		ULS.SendTraceTag(19720350u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the actionType  from  the rule  tenant={0}. rule {1}", tenantId, rule.Name);
		return result;
	}

	private List<SPPolicyBinding> GetBindings(Workload workload)
	{
		List<SPPolicyBinding> list = null;
		try
		{
			list = policyStore.GetPolicyBindings(workload);
		}
		catch (Exception ex)
		{
			list = null;
			ULS.SendTraceTag(21586266u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the PolicyBinding list from tenant={0}. this policy center  {1}.;.Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
		return list;
	}

	private List<SPPolicyAssociation> GetAssociation(Workload workload)
	{
		List<SPPolicyAssociation> list = null;
		try
		{
			list = policyStore.GetPolicyAssociations(workload);
		}
		catch (Exception ex)
		{
			list = null;
			ULS.SendTraceTag(21586267u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the PolicyAssociation list from tenant={0}. this policy center  {1}.;.Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
		return list;
	}

	private void ReviewTaggedItem(SPListItem splistItem, SPComplianceTag tagToRetent)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (reviewCenterWeb == null)
		{
			throw new SPException("No Review Center");
		}
		if (tagToRetent == null)
		{
			throw new SPException("No input Label");
		}
		string complianceTag = splistItem.ComplianceInfo.ComplianceTag;
		if (string.IsNullOrEmpty(complianceTag) || tagToRetent.TagName != complianceTag)
		{
			throw new SPException("Label mismatch " + complianceTag + ' ' + tagToRetent.TagName);
		}
		Guid tagId = tagToRetent.TagId;
		if (splistItem.ComplianceInfo.TagPolicyReviewed)
		{
			ULS.SendTraceTag(21537815u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Item has being approved to retent {0}. this policy center  {1}. tagName {2}", splistItem.Url, policyCenterUrl, complianceTag);
			SPComplianceUtility.CompleteReviewProcess(reviewCenterWeb, splistItem, complianceTag);
			CompletedDepositItemCount++;
			CalculateReviewItems(completeReviewDict, tagId);
		}
		else if (splistItem.ComplianceInfo.TagPolicyReviewing)
		{
			ULS.SendTraceTag(21537816u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The item is already in review process {0}. this policy center  {1}.", splistItem.Url, policyCenterUrl);
			if (SPComplianceUtility.StartReviewProcess(reviewCenterWeb, splistItem, complianceTag, bSetPendingReview: false, tagId.ToString()))
			{
				StartDepositItemCount++;
				CalculateReviewItems(startReviewDict, tagId);
			}
		}
		else
		{
			ULS.SendTraceTag(21537817u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start the review process for  item {0}. this policy center  {1}.", splistItem.Url, policyCenterUrl);
			if (SPComplianceUtility.StartReviewProcess(reviewCenterWeb, splistItem, complianceTag, bSetPendingReview: true, tagId.ToString()))
			{
				StartDepositItemCount++;
				CalculateReviewItems(startReviewDict, tagId);
			}
		}
	}

	private void CalculateReviewItems(Dictionary<Guid, int> reviewDict, Guid tagId)
	{
		if (reviewDict.TryGetValue(tagId, out var _))
		{
			reviewDict[tagId]++;
		}
		else
		{
			reviewDict.Add(tagId, 1);
		}
	}

	private void SendReviewNotification(SPComplianceTag TagToReview, int ItemProcessed, bool bPendingReview)
	{
		ULS.SendTraceTag(21537818u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Start the review process for  Tag  {0}. this policy center  {1}. Have {2} items need review", TagToReview.TagName, policyCenterUrl, ItemProcessed);
		string reviewerEmail = TagToReview.ReviewerEmail;
		string tagName = TagToReview.TagName;
		if (string.IsNullOrEmpty(reviewerEmail))
		{
			ULS.SendTraceTag(21782743u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Email address is empty for tenant {0}  tag name ={1}.", tenantId, tagName);
			return;
		}
		if (reviewCenterWeb == null)
		{
			ULS.SendTraceTag(21782744u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "reviewCenterWeb  is empty for tenant {0}  tag name ={1}.", tenantId, tagName);
			return;
		}
		if (ProtectionCenterUrl == null)
		{
			ULS.SendTraceTag(21782745u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "ProtectionCenterUrl  is empty for tenant {0}  tag name ={1}.", tenantId, tagName);
			return;
		}
		CultureInfo uICulture = reviewCenterWeb.UICulture;
		string protectionCenterUrl = ProtectionCenterUrl;
		protectionCenterUrl += s_HashStringForReview;
		protectionCenterUrl += HttpUtility.UrlEncode(HttpUtility.UrlEncode(tagName));
		protectionCenterUrl = ((!bPendingReview) ? (protectionCenterUrl + s_HashStringForCompleteReview) : (protectionCenterUrl + s_HashStringForPendingReview));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<HTML>");
		stringBuilder.Append("<BODY>");
		if (bPendingReview)
		{
			stringBuilder.Append(string.Format(uICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.TagReviewEmailBody, uICulture), new object[2]
			{
				SPHttpUtility.HtmlEncode(tagName),
				protectionCenterUrl
			}));
		}
		else
		{
			stringBuilder.Append(string.Format(uICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.TagReviewCompleteEmailBody, uICulture), new object[2]
			{
				SPHttpUtility.HtmlEncode(tagName),
				protectionCenterUrl
			}));
		}
		stringBuilder.Append("<br>");
		stringBuilder.Append("</BODY>");
		stringBuilder.Append("</HTML>");
		try
		{
			SPWebApplication webApplication = reviewCenterWeb.Site.WebApplication;
			if (!((SPPersistedObject)(object)webApplication.OutboundMailServiceInstance != (SPPersistedObject)null))
			{
				return;
			}
			string text = PolicyResourceManager.GetString(PolicyResourceManager.Ids.TagReviewEmailFrom, uICulture) + " <" + webApplication.OutboundMailSenderAddress + ">";
			string text2 = null;
			text2 = ((!bPendingReview) ? string.Format(uICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.TagReviewCompleteEmailSubject, uICulture), new object[1] { tagName }) : string.Format(uICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.TagReviewEmailSubject, uICulture), new object[1] { tagName }));
			ULS.SendTraceTag(21782746u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Send the notification from {0}. to  {1}. Policy  {2}", text, reviewerEmail, tagName);
			string[] array = reviewerEmail.Split(';');
			foreach (string text3 in array)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					try
					{
						Utility.SendEmail(webApplication, text3, text, text2, stringBuilder.ToString(), bIsBodyHtml: true);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22327769u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Error sending email to {4} about pending review document for tenant {0} site {1}.\n{2}\n{3}", tenantId, reviewCenterWeb.Url, ex.Message, ex.StackTrace, text3);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21782747u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Error sending email to {4} about pending review document for tenant {0} site {1}.\n{2}\n{3}", tenantId, reviewCenterWeb.Url, ex2.Message, ex2.StackTrace, reviewerEmail);
		}
	}

	private bool ShouldRepairAssociation(SPWeb spWeb)
	{
		if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyAssociationWorkloadFixed))
		{
			return false;
		}
		return true;
	}

	private void SetShouldRepairAssociation(SPWeb spWeb)
	{
		if (spWeb.Properties != null)
		{
			if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyAssociationWorkloadFixed))
			{
				((StringDictionary)(object)spWeb.Properties)[SPComplianceConstants.TenantPolicyAssociationWorkloadFixed] = "1";
			}
			else
			{
				((StringDictionary)(object)spWeb.Properties).Add(SPComplianceConstants.TenantPolicyAssociationWorkloadFixed, "1");
			}
			spWeb.Properties.Update();
		}
	}

	private bool ShouldRepairBindings(SPWeb spWeb)
	{
		return true;
	}

	private void SetShouldRepairBindings(SPWeb spWeb)
	{
		if (spWeb.Properties != null)
		{
			if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.TenantPolicyBindingWorkloadFixed))
			{
				((StringDictionary)(object)spWeb.Properties)[SPComplianceConstants.TenantPolicyBindingWorkloadFixed] = "1";
			}
			else
			{
				((StringDictionary)(object)spWeb.Properties).Add(SPComplianceConstants.TenantPolicyBindingWorkloadFixed, "1");
			}
			spWeb.Properties.Update();
		}
	}

	private bool ShouldProcessPeriodicPolicies(SPWeb spWeb, int periodicProcessingDays)
	{
		string text = SPComplianceUtility.GetPolicyCenterUrl(spWeb);
		bool flag = false;
		Uri uri = new Uri(policyCenterUrl);
		bool flag2 = false;
		bool flag3 = false;
		if (string.IsNullOrEmpty(text))
		{
			bool provisioned = spWeb.Provisioned;
			ULS.SendTraceTag(23183959u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "This Policy Center mismatch with the Tenant's policy center, trying to set the tenant setting,  tenant {0}   this policy center  {1}, provisoned {2}.", tenantId, policyCenterUrl, provisioned);
			if (!provisioned)
			{
				return false;
			}
			flag = true;
		}
		else if (Uri.Compare(new Uri(text), uri, UriComponents.AbsoluteUri, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(21537819u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "This Policy Center mismatch with the Tenant's policy center from  the rule  tenant {0} policy center={1}. this policy center  {2}.", tenantId, text, policyCenterUrl);
			return false;
		}
		try
		{
			List<SPPolicyDefinition> policyDefinitions = policyStore.GetPolicyDefinitions(PolicyScenario.Hold, PolicyScenario.Retention);
			if (policyDefinitions != null && policyDefinitions.Count != 0)
			{
				foreach (SPPolicyDefinition item in policyDefinitions)
				{
					if (item.Mode == Mode.Enforce && ((item.Scenario == PolicyScenario.Hold && item.Enabled) || item.Scenario == PolicyScenario.Retention))
					{
						flag2 = true;
						if (item.Source == PolicySource.Central)
						{
							flag3 = true;
							break;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23183960u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the retention policy for  Tenant {0} Policy Center Url {1}, , Exception: {2}", tenantId, policyCenterUrl, ex.ToString());
			return false;
		}
		if (flag)
		{
			if (!flag3)
			{
				try
				{
					ULS.SendTraceTag(23386116u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "This Policy Center mismatch with the Tenant's policy center, trying to autofix  the tenant setting,  tenant {0}   this policy center  {1}.", tenantId, policyCenterUrl);
					SPComplianceUtility.SetPolicyCenterUrl(spWeb.Site, uri);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(23183961u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to get the retention policy for  Tenant {0} Policy Center Url {1}, , Exception: {2}", tenantId, policyCenterUrl, ex2.ToString());
					return false;
				}
			}
			else
			{
				ULS.SendTraceTag(23183962u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant has no policy center url, but we have a  policy center site with retention policy,   Tenant {0} Policy Center Url {1}.", tenantId, policyCenterUrl);
			}
			return false;
		}
		if (!flag2)
		{
			return false;
		}
		if (periodicProcessingDays <= 0)
		{
			return true;
		}
		DateTime result = DateTime.MinValue;
		int num = periodicProcessingDays + 7;
		if (((StringDictionary)(object)spWeb.Properties).ContainsKey(SPComplianceConstants.LastPolicyProcessTimeTag))
		{
			if (!DateTime.TryParse(((StringDictionary)(object)spWeb.Properties)[SPComplianceConstants.LastPolicyProcessTimeTag], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out result))
			{
				result = DateTime.MinValue;
			}
			else
			{
				DaysBetweenRuns = (uint)DateTime.UtcNow.Subtract(result).TotalDays;
				if (DaysBetweenRuns > num)
				{
					ULS.SendTraceTag(21628805u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "This retention service has not run for this tenant {0} for {1} days", tenantId, DaysBetweenRuns);
				}
			}
		}
		if (!(result == DateTime.MinValue))
		{
			return DaysBetweenRuns >= periodicProcessingDays;
		}
		return true;
	}

	private void SetLastProcessedTime(SPSite site, DateTime processTime)
	{
		try
		{
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb.Properties != null)
			{
				if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(SPComplianceConstants.LastPolicyProcessTimeTag))
				{
					((StringDictionary)(object)rootWeb.Properties)[SPComplianceConstants.LastPolicyProcessTimeTag] = processTime.ToString();
				}
				else
				{
					((StringDictionary)(object)rootWeb.Properties).Add(SPComplianceConstants.LastPolicyProcessTimeTag, processTime.ToString());
				}
				rootWeb.Properties.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23392653u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to set the last processed time for the Tenant {0} Policy Center Url {1}, , Exception: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
	}

	private void SetMaxRunningTimeInMinutes(SPSite site, uint maxRunningTimeInMinutes)
	{
		if (site == null || maxRunningTimeInMinutes == 0)
		{
			return;
		}
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb.Properties != null)
		{
			if (((StringDictionary)(object)rootWeb.Properties).ContainsKey(SPComplianceConstants.RetentionServiceMaxRunningTimeInMinutes))
			{
				((StringDictionary)(object)rootWeb.Properties)[SPComplianceConstants.RetentionServiceMaxRunningTimeInMinutes] = maxRunningTimeInMinutes.ToString();
			}
			else
			{
				((StringDictionary)(object)rootWeb.Properties).Add(SPComplianceConstants.RetentionServiceMaxRunningTimeInMinutes, maxRunningTimeInMinutes.ToString());
			}
			rootWeb.Properties.Update();
		}
	}

	private bool TryGetGracePeriod(out TimeSpan? gracePeriod)
	{
		gracePeriod = null;
		if (siteSubscription == null)
		{
			return false;
		}
		string tenantProperty = SPComplianceUtility.GetTenantProperty(siteSubscription, SPComplianceConstants.TenantGracePeriodInDays);
		if (string.IsNullOrWhiteSpace(tenantProperty))
		{
			return false;
		}
		int num = int.Parse(tenantProperty, CultureInfo.InvariantCulture);
		if (num < 0 || num > 100)
		{
			throw new NotSupportedException("The grace period should be a number between 0-100");
		}
		gracePeriod = TimeSpan.FromDays(num);
		return true;
	}

	private bool DelayedDeletionRequired(PolicyRule rule)
	{
		if (TryGetGracePeriod(out var gracePeriod))
		{
			if (rule.WhenChangedUtc.HasValue)
			{
				return rule.WhenChangedUtc.Value >= DateTime.UtcNow - gracePeriod.Value;
			}
			return false;
		}
		return false;
	}

	private bool IsPolicyHavingRetentionRule(Guid policyId)
	{
		SPPolicyDefinition sPPolicyDefinition = policyStore.GetSPPolicyDefinition(policyId);
		if (sPPolicyDefinition == null || ((sPPolicyDefinition.Scenario != PolicyScenario.Hold || !sPPolicyDefinition.Enabled) && sPPolicyDefinition.Scenario != PolicyScenario.Retention))
		{
			return false;
		}
		Guid? defaultPolicyRuleConfigId = sPPolicyDefinition.DefaultPolicyRuleConfigId;
		List<SPPolicyRule> value = null;
		if (retentionDictPolicyRules.TryGetValue(policyId, out value))
		{
			if (value == null)
			{
				return false;
			}
			foreach (SPPolicyRule item in value)
			{
				if (SPComplianceUtility.IsDefaultRetentionRuleOrApplyTagRule(item, defaultPolicyRuleConfigId, tagsDict))
				{
					SPComplianceTag tagtoapply;
					SPComplianceTag spTag;
					RetentionActionType actionType = GetActionType(item.Rule, out tagtoapply, out spTag);
					if (actionType == RetentionActionType.Delete || actionType == RetentionActionType.Recycle)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool IsBlockedDelete(SPListItem spListItem)
	{
		if ((!Records.IsRecord(spListItem) || !Records.IsDeleteBlocked(spListItem)) && !Records.IsOnHold(spListItem))
		{
			return spListItem.ComplianceInfo.TagPolicyHold;
		}
		return true;
	}

	private bool CheckItemBeforeDelete(SPSearchComplianceItemPagedReader reader, SPListItem item, SPFile file)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (item == null)
		{
			return true;
		}
		if (ValidateItemForRetention(reader, item, file))
		{
			if (PreservationUtility.IsOneNoteItem(item))
			{
				_ = item.Folder;
				if (item.Folder == null || item.Folder.Files == null)
				{
					return true;
				}
				foreach (SPFile item2 in (SPBaseCollection)item.Folder.Files)
				{
					SPFile val = item2;
					if (val != null && val.Item != null && !ValidateItemForRetention(reader, file.Item, val))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	private RetentionEventStatus GetEventStatus(string jsonData)
	{
		RetentionEventStatus result = GetEventStatusData(0u, 0u, isCompleted: true);
		if (!string.IsNullOrEmpty(jsonData))
		{
			try
			{
				result = JsonUtils.Deserialize<RetentionEventStatus>(jsonData);
			}
			catch (Exception)
			{
				result = GetEventStatusData(0u, 0u, isCompleted: true);
			}
		}
		return result;
	}

	private RetentionEventStatus GetEventStatusData(uint processedItems, uint failedItems, bool isCompleted)
	{
		RetentionEventStatus retentionEventStatus = new RetentionEventStatus();
		retentionEventStatus.Completed = isCompleted;
		retentionEventStatus.FailedItems = failedItems;
		retentionEventStatus.ProcessedItems = processedItems;
		retentionEventStatus.Identity = ((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
		retentionEventStatus.Name = GetPortalSiteUrl();
		retentionEventStatus.NumberOfRetries = 0;
		return retentionEventStatus;
	}

	private string GetPortalSiteUrl()
	{
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			return string.Empty;
		}
		string[] array = policyCenterUrl.Split('/');
		if (array.Length >= 3)
		{
			return string.Join("/", array, 0, 3);
		}
		return string.Empty;
	}

	private static int GetRetentionExpirationPeriod()
	{
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			string value = SPFarm.Local.InitializationSettings.GetValue<string>("Deployment_TargetEnvironmentSubtype");
			if (!string.IsNullOrWhiteSpace(value) && value.StartsWith("DProd", StringComparison.OrdinalIgnoreCase))
			{
				return 0;
			}
		}
		return 5;
	}

	public static void EnsureTagEventDateField(SPList list)
	{
		if (!list.Fields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
		{
			if (!list.ParentWeb.AvailableFields.ContainsFieldWithStaticName(SPComplianceConstants.TagEventDateProperty))
			{
				string text = SPComplianceUtility.CreateFieldXml("$Resources:core,doclib_TagEventDate;", SPComplianceConstants.TagEventDateProperty, SPComplianceConstants.TagEventDateProperty, SPComplianceConstants.TagEventDateFieldGuid, "DateTime", readOnly: true, sortable: true, required: false);
				list.Fields.AddFieldAsXml(text, false, (SPAddFieldOptions)8);
			}
			else
			{
				list.Fields.Add(list.ParentWeb.AvailableFields[SPComplianceConstants.TagEventDateFieldGuid]);
			}
		}
	}

	private void SetEventTime(SPListItem spListItem, DateTime? eventTime)
	{
		spListItem[SPComplianceConstants.TagEventDateFieldGuid] = (eventTime.HasValue ? eventTime.Value : DateTime.MaxValue);
		spListItem.SystemUpdate(false);
	}

	private Condition ConditionFromTagApplyCondition(OrCondition applyCondition)
	{
		OrCondition orCondition = new OrCondition();
		ApplyLabelPredicate applyLabelPredicate = null;
		Dictionary<string, List<ApplyLabelPredicate>> dictionary = new Dictionary<string, List<ApplyLabelPredicate>>();
		foreach (Condition subCondition in applyCondition.SubConditions)
		{
			ApplyLabelPredicate applyLabelPredicate2 = subCondition as ApplyLabelPredicate;
			if (applyLabelPredicate2 == null)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The sub condition {0} is not an ApplyLabelPredicate", new object[1] { applyLabelPredicate2 }));
			}
			KeyValuePair<string, string>? keyValuePair = applyLabelPredicate2.ApplySettings.GetKeyValuePair("autoapplytype");
			if (!keyValuePair.HasValue || !string.Equals(keyValuePair.Value.Value, "Automatic", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(35399314u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "autoapplytype is missing or it's value is not automatic");
			}
			else if (applyLabelPredicate2.Property.Name.Equals("contentQuery", StringComparison.OrdinalIgnoreCase))
			{
				string textQuery = "(" + applyLabelPredicate2.Value.ParsedValue.ToString() + ")";
				TextQueryPredicate item = new TextQueryPredicate(textQuery);
				orCondition.SubConditions.Add(item);
			}
			else if (applyLabelPredicate2.Property.Name.Equals("CCSI", StringComparison.OrdinalIgnoreCase))
			{
				if (!Guid.TryParse(applyLabelPredicate2.Value.ParsedValue.ToString(), out var result))
				{
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Invalid Guid {0} for CCSI", new object[1] { applyLabelPredicate2.Value.ParsedValue.ToString() }));
				}
				if (result == Guid.Empty)
				{
					if (applyLabelPredicate == null)
					{
						applyLabelPredicate = applyLabelPredicate2;
						continue;
					}
					throw new NotSupportedException("Multiple group definitions");
				}
				KeyValuePair<string, string>? keyValuePair2 = applyLabelPredicate2.ApplySettings.GetKeyValuePair("groupName");
				if (keyValuePair2.HasValue)
				{
					_ = keyValuePair2.Value.Value;
				}
				else
				{
					_ = string.Empty;
				}
				List<ApplyLabelPredicate> value = null;
				if (!dictionary.TryGetValue(keyValuePair2.Value.Value, out value))
				{
					value = new List<ApplyLabelPredicate>();
					dictionary.Add(keyValuePair2.Value.Value, value);
				}
				value.Add(applyLabelPredicate2);
			}
			else
			{
				ULS.SendTraceTag(35399315u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0} is not a supported predicate", applyLabelPredicate2.Property.Name);
			}
		}
		if (applyLabelPredicate == null)
		{
			if (dictionary.Any())
			{
				foreach (ApplyLabelPredicate item2 in dictionary.Values.First())
				{
					orCondition.SubConditions.Add(ConvertApplyLabelPredicateCCSI(item2));
				}
			}
			return orCondition;
		}
		orCondition.SubConditions.Add(ConvertCCSIConditionGroups(applyLabelPredicate, dictionary));
		return orCondition;
	}

	private Condition ConvertCCSIConditionGroups(ApplyLabelPredicate groupDefinition, Dictionary<string, List<ApplyLabelPredicate>> ccsiConditionGroups)
	{
		KeyValuePair<string, string>? keyValuePair = groupDefinition.ApplySettings.GetKeyValuePair("OuterOperation");
		if (keyValuePair.HasValue && !keyValuePair.Value.Value.Equals("OR", StringComparison.OrdinalIgnoreCase) && !keyValuePair.Value.Value.Equals("AND", StringComparison.OrdinalIgnoreCase))
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "OuterOperation condition {0} is not supported", new object[1] { keyValuePair.Value.Value }));
		}
		Condition condition = null;
		List<Condition> list = null;
		if (keyValuePair.HasValue && keyValuePair.Value.Value.Equals("AND", StringComparison.OrdinalIgnoreCase))
		{
			condition = new AndCondition();
			list = ((AndCondition)condition).SubConditions;
		}
		else
		{
			condition = new OrCondition();
			list = ((OrCondition)condition).SubConditions;
		}
		foreach (KeyValuePair<string, List<ApplyLabelPredicate>> ccsiConditionGroup in ccsiConditionGroups)
		{
			KeyValuePair<string, string>? keyValuePair2 = groupDefinition.ApplySettings.GetKeyValuePair(ccsiConditionGroup.Key);
			if (!keyValuePair2.HasValue)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Group {0} is missing", new object[1] { ccsiConditionGroup.Key }));
			}
			Condition condition2 = null;
			List<Condition> list2 = null;
			if (string.Equals(keyValuePair2.Value.Value, "AND", StringComparison.OrdinalIgnoreCase))
			{
				condition2 = new AndCondition();
				list2 = ((AndCondition)condition2).SubConditions;
			}
			else
			{
				if (!string.Equals(keyValuePair2.Value.Value, "OR", StringComparison.OrdinalIgnoreCase))
				{
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Group {0} is not valid. The condition is {1}", new object[2]
					{
						ccsiConditionGroup.Key,
						keyValuePair2.Value.Value
					}));
				}
				condition2 = new OrCondition();
				list2 = ((OrCondition)condition2).SubConditions;
			}
			foreach (ApplyLabelPredicate item in ccsiConditionGroup.Value)
			{
				list2.Add(ConvertApplyLabelPredicateCCSI(item));
			}
			list.Add(condition2);
		}
		return condition;
	}

	private ContentContainsSensitiveInformationPredicate ConvertApplyLabelPredicateCCSI(ApplyLabelPredicate applyLabelPredicate)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		list.Add(new KeyValuePair<string, string>("id", applyLabelPredicate.Value.ParsedValue.ToString()));
		if (applyLabelPredicate.ApplySettings != null)
		{
			foreach (KeyValuePair<string, string> applySetting in applyLabelPredicate.ApplySettings)
			{
				if (!string.Equals(applySetting.Key, "groupName", StringComparison.OrdinalIgnoreCase) && !string.Equals(applySetting.Key, "autoapplytype", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(applySetting);
				}
			}
		}
		List<List<KeyValuePair<string, string>>> list2 = new List<List<KeyValuePair<string, string>>>();
		list2.Add(list);
		return new ContentContainsSensitiveInformationPredicate(list2);
	}

	private List<AzureConnectionAndTables> GetAzureConnection(AzureConnectionAppName azureWorkload)
	{
		List<AzureConnectionAndTables> result = null;
		SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "Getting substrate Azure connection - siteSubscriptionId {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(36964484u), TaggingUtilities.ReserveTag(36964485u), TaggingUtilities.ReserveTag(36964486u), SPComponentId.Compliance, SPFeatureId.Compliance_SubstrateRetention, SPOperationId.Compliance_SubstrateRetention_GetAzureConnection, (SPLogType)0);
		sPReliabilityMonitor.SiteSubscriptionId = tenantId;
		using (SPReliabilityMonitor sPReliabilityMonitor2 = sPReliabilityMonitor)
		{
			try
			{
				Func<List<AzureConnectionAndTables>> action = () => SPComplianceUtility.GetSubstrateAzureConnection(policySite, msoTenantGuid, azureWorkload);
				Func<Exception, bool> isTransient = (Exception ex2) => ex2 is WebException || ex2 is TimeoutException;
				result = SPComplianceUtility.ExecuteWithRetries(action, isTransient, "GetAzureConnection");
				sPReliabilityMonitor2.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor2.UnexpectedFailure(ex);
			}
		}
		return result;
	}

	private SPPolicyRule LoadPolicyRule(Guid ruleId)
	{
		SPPolicyRule result = null;
		SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "Getting substrate Azure connection - siteSubscriptionId {0}", new object[1] { tenantId }), TaggingUtilities.ReserveTag(36964487u), TaggingUtilities.ReserveTag(36964488u), TaggingUtilities.ReserveTag(36964489u), SPComponentId.Compliance, SPFeatureId.Compliance_SubstrateRetention, SPOperationId.Compliance_SubstrateRetention_GetPolicyRule, (SPLogType)0);
		sPReliabilityMonitor.SiteSubscriptionId = tenantId;
		using (SPReliabilityMonitor sPReliabilityMonitor2 = sPReliabilityMonitor)
		{
			try
			{
				Func<SPPolicyRule> action = () => policyStore.GetPolicyRule(ruleId, throwIfNull: false);
				Func<Exception, bool> isTransient = (Exception ex2) => true;
				result = SPComplianceUtility.ExecuteWithRetries(action, isTransient, "LoadPolicyRule");
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor2.UnexpectedFailure(ex);
			}
		}
		return result;
	}

	private bool ValidateItemForRetention(string retentionBasedOnField, DateTime retentionBasedOnDateUTC, SPListItem spListItem, SPFile file)
	{
		if (!string.IsNullOrEmpty(retentionBasedOnField))
		{
			DateTime dateTime = DateTime.UtcNow;
			DateTime dateTime2 = DateTime.UtcNow;
			bool flag = false;
			object obj = null;
			try
			{
				switch (retentionBasedOnField)
				{
				case "Created":
					obj = ((SPItem)spListItem)["Created_x0020_Date"];
					if (file != null)
					{
						dateTime2 = file.TimeCreated;
						flag = true;
					}
					break;
				case "LastModifiedTime":
				case "LastModifiedTimeForRetention":
					obj = ((!ShouldValidateUseModified()) ? ((SPItem)spListItem)["Last_x0020_Modified"] : ((SPItem)spListItem)["Modified"]);
					if (file != null)
					{
						dateTime2 = file.TimeLastModified;
						flag = true;
					}
					break;
				case "ComplianceTagWrittenTime":
					obj = ((SPItem)spListItem)["_ComplianceTagWrittenTime"];
					break;
				case "TagEventDate":
					obj = ((SPItem)spListItem)["TagEventDate"];
					break;
				}
				if (obj != null)
				{
					dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(spListItem.ParentList.ParentWeb, (SPDateFormat)0, obj, true);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35973120u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Cannot get the item date Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3}  item {4} ,error {5})", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, ex);
			}
			if (flag && dateTime2 < dateTime)
			{
				dateTime = dateTime2;
			}
			if (dateTime > retentionBasedOnDateUTC)
			{
				bool flag2 = false;
				if ((DateTime.UtcNow - dateTime).TotalHours < 24.0)
				{
					flag2 = true;
				}
				if (flag2)
				{
					ULS.SendTraceTag(35973121u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring for date time mismatch item {4}, Query DateTime {5}, actual Item DateTime {6} )", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, retentionBasedOnDateUTC, dateTime);
				}
				else
				{
					ULS.SendTraceTag(35973122u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Tenant:{0}, SiteId:{1}, WebId:{2}, ListId:{3} Skip expiring for date time mismatch item {4}, Query DateTime {5}, actual Item DateTime {6} )", tenantId, spListItem.Web.Site.ID, spListItem.Web.ID, spListItem.ParentList.ID, ((SPItem)spListItem).ID, retentionBasedOnDateUTC, dateTime);
				}
				return false;
			}
		}
		return true;
	}

	private bool CheckItemBeforeDelete(string retentionBasedOnField, DateTime? retentionBasedOnDateUtc, SPListItem item, SPFile file)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (item == null)
		{
			return true;
		}
		if (ValidateItemForRetention(retentionBasedOnField, retentionBasedOnDateUtc.Value, item, file))
		{
			if (PreservationUtility.IsOneNoteItem(item))
			{
				_ = item.Folder;
				if (item.Folder == null || item.Folder.Files == null)
				{
					return true;
				}
				foreach (SPFile item2 in (SPBaseCollection)item.Folder.Files)
				{
					SPFile val = item2;
					if (val != null && val.Item != null && !ValidateItemForRetention(retentionBasedOnField, retentionBasedOnDateUtc.Value, file.Item, val))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	private void SendTagReviewNotification()
	{
		foreach (Guid key in startReviewDict.Keys)
		{
			if (startReviewDict[key] > 0 && tagsDict.TryGetValue(key, out var value))
			{
				if (string.IsNullOrEmpty(value.ReviewerEmail))
				{
					SendReviewNotification(value, startReviewDict[key], bPendingReview: true);
					SPComplianceUtility.EnsureReviewItemsTagFolderPermissions(reviewCenterWeb, value.TagName, value.ReviewerEmail);
				}
				else
				{
					RemoveReviewItemsTagFolder(value.TagName);
				}
			}
		}
		foreach (Guid key2 in completeReviewDict.Keys)
		{
			if (completeReviewDict[key2] > 0 && tagsDict.TryGetValue(key2, out var value2))
			{
				if (string.IsNullOrEmpty(value2.ReviewerEmail))
				{
					SendReviewNotification(value2, completeReviewDict[key2], bPendingReview: false);
					SPComplianceUtility.EnsureReviewItemsTagFolderPermissions(reviewCenterWeb, value2.TagName, value2.ReviewerEmail);
				}
				else
				{
					RemoveReviewItemsTagFolder(value2.TagName);
				}
			}
		}
	}

	private static string GetAppAzureTableName(string appName)
	{
		return $"{appName}{2018:0000}{1:00}{1:00}";
	}

	private void LogSubstrateRetention()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		try
		{
			foreach (RetentionActionType key in processActionDict.Keys)
			{
				IPSubstrateRetentionLog val = new IPSubstrateRetentionLog(tenantId, dateTimeStartProcessV2, dateTimeFinishProcessV2, key.ToString(), processActionDict[key][0], processActionDict[key][1]);
				SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36274657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Tenant={0}; Policycenter={1}. Failed log  Substrate retention logs for the tenant. Error: {2}", tenantId, policyCenterUrl, ex.ToString());
		}
	}

	private void LogProcessedAzureItems(Dictionary<Guid, List<Guid>> itemDict, bool IsEvent = false)
	{
		foreach (Guid key in itemDict.Keys)
		{
			List<Guid> list = itemDict[key];
			if (list != null)
			{
				if (!IsEvent)
				{
					ULS.SendTraceTag(36737347u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}, Rule={2}. Items processed: {3}", tenantId, policyCenterUrl, key, string.Join(",", list));
				}
				else
				{
					ULS.SendTraceTag(36737348u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant={0}; Policycenter={1}, Event={2}. Items processed: {3}", tenantId, policyCenterUrl, key, string.Join(",", list));
				}
			}
		}
	}

	private string GetRequestHeaderInfo(WebHeaderCollection headers)
	{
		string text = string.Empty;
		if (headers.AllKeys != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text2 in allKeys)
			{
				text = string.Join(",", text, $"{text2}:{headers[text2]}");
			}
		}
		return text;
	}
}
