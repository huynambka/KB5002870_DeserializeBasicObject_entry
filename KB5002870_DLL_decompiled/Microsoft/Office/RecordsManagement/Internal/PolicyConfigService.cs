using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Workflow;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("737317AA-5F24-4b95-A9F8-EFD60ADE89E0")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class PolicyConfigService : SPService
{
	[Persisted]
	internal Dictionary<string, string> m_featuresList;

	[Persisted]
	internal Dictionary<string, string> m_resourcesList;

	public static string ServiceName => "PolicyConfigService";

	public override string TypeName => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyConfigServiceInstanceTypeName);

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyConfigServiceInstanceDisplayName);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.PolicyConfigServiceDescription);

	public override bool Hidden => true;

	public PolicyConfigService()
	{
		m_featuresList = new Dictionary<string, string>();
		m_resourcesList = new Dictionary<string, string>();
	}

	public PolicyConfigService(SPFarm farm)
		: base(ServiceName, farm)
	{
	}

	public static void ProvisionPolicy()
	{
		EnsurePolicyConfigServiceProvisioned();
	}

	internal static PolicyConfigService EnsurePolicyConfigServiceProvisioned()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		PolicyConfigService policyConfigService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(ServiceName);
		if ((SPPersistedObject)(object)policyConfigService == (SPPersistedObject)null)
		{
			policyConfigService = new PolicyConfigService(SPFarm.Local);
			policyConfigService.m_featuresList = new Dictionary<string, string>();
			policyConfigService.m_resourcesList = new Dictionary<string, string>();
			((SPPersistedObject)policyConfigService).Update();
		}
		PolicyConfigServiceInstance policyConfigServiceInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<PolicyConfigServiceInstance>(string.Empty);
		if ((SPPersistedObject)(object)policyConfigServiceInstance == (SPPersistedObject)null)
		{
			policyConfigServiceInstance = new PolicyConfigServiceInstance(string.Empty, SPServer.Local, policyConfigService);
			((SPPersistedObject)policyConfigServiceInstance).Update();
		}
		((SPService)policyConfigService).AutoProvision = true;
		((SPPersistedObject)policyConfigService).Update();
		if (((SPServiceInstance)policyConfigServiceInstance).ShouldProvision(SPServer.Local.Role))
		{
			((SPPersistedObject)policyConfigServiceInstance).Status = (SPObjectStatus)0;
			((SPPersistedObject)policyConfigServiceInstance).Update();
		}
		return policyConfigService;
	}

	public static void UnProvisionPolicy()
	{
		PolicyConfigServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<PolicyConfigServiceInstance>(string.Empty);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
		}
		PolicyConfigService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(ServiceName);
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			((SPPersistedObject)value2).Delete();
		}
	}

	internal static SPJobDefinition EnsureJobDefinitionDefaultSchedule(SPWebApplication webApp, string strJobName)
	{
		string empty = string.Empty;
		switch (strJobName)
		{
		case "PolicyUpdateProcessing":
			empty = "weekly at Fri 23:00:00";
			break;
		case "ExpirationProcessing":
			empty = "weekly at Sat 23:00:00";
			break;
		case "PolicyEventsPurgingJob":
			empty = "weekly at Sun 23:00:00";
			break;
		case "SearchAndProcess":
			empty = "daily between 22:30:00 and 23:00:00";
			break;
		case "HoldProcessing":
			empty = "daily between 23:30:00 and 23:45:00";
			break;
		case "RouterProcessingJob":
			empty = "daily between 23:30:00 and 23:45:00";
			break;
		case "BulkWorkflow":
			empty = "daily between 23:00:00 and 23:30:00";
			break;
		case "PreservationProcessingJob":
			empty = "hourly between 0 and 59";
			break;
		case "ProjectPolicyTeamMailBoxJob":
			empty = "daily between 01:00:00 and 02:00:00";
			break;
		case "PolicyProcessing":
			empty = "daily between 03:30:00 and 04:30:00";
			break;
		case "HiPriPolicyProcessing":
			empty = "every 15 minutes between 0 and 59";
			break;
		case "HoldSnapshotJob":
			empty = "daily between 00:30:00 and 01:00:00";
			break;
		case "HoldValidationJob":
			empty = "hourly between 0 and 59";
			break;
		case "DarMaintenanceJob":
			empty = "daily between 00:30:00 and 01:00:00";
			break;
		case "DarProcessing":
			empty = "every 10 minutes between 0 and 59";
			break;
		case "UnifiedPolicySyncJob":
			empty = "every 5 minutes";
			break;
		case "UnifiedPolicySyncStatusUpdateJob":
			empty = "every 5 minutes";
			break;
		case "UnifiedPolicyOnPremSyncTimerJob":
			empty = "hourly between 0 and 59";
			break;
		case "UpdateListRetentionJob":
			empty = "daily between 01:30:00 and 02:00:00";
			break;
		case "GlobalHoldStampingJob":
			empty = "daily between 23:00:00 and 23:30:00";
			break;
		case "UnifiedPolicyFileSyncJobDefinition":
			empty = UnifiedPolicyFileSyncJobDefinition.ScheduleIntervalString;
			break;
		case "UnifiedPolicyFileSyncUrgentJobDefinition":
			empty = UnifiedPolicyFileSyncUrgentJobDefinition.ScheduleIntervalString;
			break;
		default:
		{
			IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<DarProcessingMuxJobDefinition>.GetJobNames(DarProcessingMuxJobDefinition.DefaultName, DarProcessingMuxJobDefinition.MaxJobCount);
			IEnumerable<string> jobNames2 = SPMultiInstanceJobDBSelector<HiPriPolicyProcessingMuxJobDefinition>.GetJobNames(HiPriPolicyProcessingMuxJobDefinition.DefaultName, HiPriPolicyProcessingMuxJobDefinition.MaxJobCount);
			IEnumerable<string> jobNames3 = SPMultiInstanceJobDBSelector<ExpirationProcessingMuxJobDefinition>.GetJobNames(ExpirationProcessingMuxJobDefinition.DefaultName, ExpirationProcessingMuxJobDefinition.MaxJobCount);
			if (jobNames.Contains(strJobName))
			{
				empty = "every 10 minutes between 0 and 59";
				break;
			}
			if (jobNames2.Contains(strJobName))
			{
				empty = "every 15 minutes between 0 and 59";
				break;
			}
			if (jobNames3.Contains(strJobName))
			{
				empty = "daily between 01:00:00 and 02:00:00";
				break;
			}
			throw new NotSupportedException("Unrecognized job: " + strJobName);
		}
		}
		return EnsureJobDefinitionSchedule(webApp, strJobName, empty, fSetSchedule: false);
	}

	internal static SPJobDefinition EnsureJobDefinitionSchedule(SPWebApplication webApp, string strJobName, string strSchedule, bool fSetSchedule)
	{
		switch (strJobName)
		{
		case "PolicyUpdateProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<PolicyUpdatesJobDefinition>(webApp, "PolicyUpdateProcessing", (TimerJobUtility.CreateNewJobDefinition<PolicyUpdatesJobDefinition>)((SPWebApplication _webApp) => new PolicyUpdatesJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "ExpirationProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<ExpirationJobDefinition>(webApp, "ExpirationProcessing", (TimerJobUtility.CreateNewJobDefinition<ExpirationJobDefinition>)((SPWebApplication _webApp) => new ExpirationJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "SearchAndProcess":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<SearchAndProcessWIJD>(webApp, "SearchAndProcess", (TimerJobUtility.CreateNewJobDefinition<SearchAndProcessWIJD>)((SPWebApplication _webApp) => new SearchAndProcessWIJD(_webApp)), strSchedule, fSetSchedule);
		case "HoldProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<HoldReportJobDefinition>(webApp, "HoldProcessing", (TimerJobUtility.CreateNewJobDefinition<HoldReportJobDefinition>)((SPWebApplication _webApp) => new HoldReportJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "RouterProcessingJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<RecordsRepositoryJobDefinition>(webApp, "RouterProcessingJob", (TimerJobUtility.CreateNewJobDefinition<RecordsRepositoryJobDefinition>)((SPWebApplication _webApp) => new RecordsRepositoryJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "BulkWorkflow":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<BulkWorkflowWIJD>(webApp, "BulkWorkflow", (TimerJobUtility.CreateNewJobDefinition<BulkWorkflowWIJD>)((SPWebApplication _webApp) => new BulkWorkflowWIJD(_webApp)), strSchedule, fSetSchedule);
		case "PreservationProcessingJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule((SPService)(object)webApp.WebService, "PreservationProcessingJob", (SPService _service) => new PreservationJobDefinition(_service, null, (SPJobLockType)2), strSchedule, fSetSchedule);
		case "ProjectPolicyTeamMailBoxJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<ProjectPolicyTeamMailBoxJobDefinition>(webApp, "ProjectPolicyTeamMailBoxJob", (TimerJobUtility.CreateNewJobDefinition<ProjectPolicyTeamMailBoxJobDefinition>)((SPWebApplication _webApp) => new ProjectPolicyTeamMailBoxJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "PolicyProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<PolicyProcessingJobDefinition>(webApp, "PolicyProcessing", (TimerJobUtility.CreateNewJobDefinition<PolicyProcessingJobDefinition>)((SPWebApplication _webApp) => new PolicyProcessingJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "HiPriPolicyProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<HiPriPolicyProcessingJobDefinition>(webApp, "HiPriPolicyProcessing", (TimerJobUtility.CreateNewJobDefinition<HiPriPolicyProcessingJobDefinition>)((SPWebApplication _webApp) => new HiPriPolicyProcessingJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "HoldSnapshotJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<HoldSnapshotJobDefinition>(webApp, "HoldSnapshotJob", (TimerJobUtility.CreateNewJobDefinition<HoldSnapshotJobDefinition>)((SPWebApplication _webApp) => new HoldSnapshotJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "HoldValidationJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<HoldValidationJobDefinition>(webApp, "HoldValidationJob", (TimerJobUtility.CreateNewJobDefinition<HoldValidationJobDefinition>)((SPWebApplication _webApp) => new HoldValidationJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "DarProcessing":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<DarProcessingJobDefinition>(webApp, "DarProcessing", (TimerJobUtility.CreateNewJobDefinition<DarProcessingJobDefinition>)((SPWebApplication _webApp) => new DarProcessingJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "DarMaintenanceJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<SPDarMaintenanceJobDefinition>(webApp, "DarMaintenanceJob", (TimerJobUtility.CreateNewJobDefinition<SPDarMaintenanceJobDefinition>)((SPWebApplication _webApp) => new SPDarMaintenanceJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "UpdateListRetentionJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UpdateListRetentionJobDefinition>(webApp, "UpdateListRetentionJob", (TimerJobUtility.CreateNewJobDefinition<UpdateListRetentionJobDefinition>)((SPWebApplication _webApp) => new UpdateListRetentionJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "GlobalHoldStampingJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<GlobalHoldStampingJobDefinition>(webApp, "GlobalHoldStampingJob", (TimerJobUtility.CreateNewJobDefinition<GlobalHoldStampingJobDefinition>)((SPWebApplication _webApp) => new GlobalHoldStampingJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "PolicyEventsPurgingJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<PolicyEventPurgingJobDefinition>(webApp, "PolicyEventsPurgingJob", (TimerJobUtility.CreateNewJobDefinition<PolicyEventPurgingJobDefinition>)((SPWebApplication _webApp) => new PolicyEventPurgingJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "UnifiedPolicySyncJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UnifiedPolicySyncTimerJob>(webApp, "UnifiedPolicySyncJob", (TimerJobUtility.CreateNewJobDefinition<UnifiedPolicySyncTimerJob>)delegate(SPWebApplication _webApp)
			{
				SPSyncAgentConfiguration configuration = new SPSyncAgentConfiguration(3, Workload.SharePoint | Workload.OneDriveForBusiness | Workload.ModernGroup, asyncCallSyncSvc: false, 10, 1, 1, TimeSpan.FromSeconds(15.0), 5, 5000, reEnqueueNonSuccessWorkItem: false, null, null, "SpoUnifiedPolicySyncAgentCallerId", enablePolicyApplication: true, TimeSpan.FromSeconds(30.0), TimeSpan.FromMinutes(30.0), enableMonitor: true, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, string.Empty);
				return new UnifiedPolicySyncTimerJob(_webApp, configuration);
			}, strSchedule, fSetSchedule);
		case "UnifiedPolicySyncStatusUpdateJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UnifiedPolicySyncStatusUpdateTimerJob>(webApp, "UnifiedPolicySyncStatusUpdateJob", (TimerJobUtility.CreateNewJobDefinition<UnifiedPolicySyncStatusUpdateTimerJob>)delegate(SPWebApplication _webApp)
			{
				SPSyncAgentConfiguration configuration = new SPSyncAgentConfiguration(3, SPGlobal.IsSPO ? Workload.SharePoint : Workload.SharePointOnPremises, asyncCallSyncSvc: false, 10, 1, 1, TimeSpan.FromSeconds(15.0), 5, 5000, reEnqueueNonSuccessWorkItem: false, null, null, "SpoUnifiedPolicySyncAgentCallerId", enablePolicyApplication: true, TimeSpan.FromSeconds(30.0), TimeSpan.FromMinutes(30.0), enableMonitor: true, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, string.Empty);
				return new UnifiedPolicySyncStatusUpdateTimerJob(_webApp, configuration);
			}, strSchedule, fSetSchedule);
		case "UnifiedPolicyOnPremSyncTimerJob":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UnifiedPolicyOnPremSyncTimerJob>(webApp, "UnifiedPolicyOnPremSyncTimerJob", (TimerJobUtility.CreateNewJobDefinition<UnifiedPolicyOnPremSyncTimerJob>)delegate(SPWebApplication _webApp)
			{
				SPSyncAgentConfiguration configuration = new SPSyncAgentConfiguration(3, Workload.SharePointOnPremises, asyncCallSyncSvc: false, 10, 1, 1, TimeSpan.FromSeconds(15.0), 5, 5000, reEnqueueNonSuccessWorkItem: false, null, null, "SpoUnifiedPolicySyncAgentCallerId", enablePolicyApplication: true, TimeSpan.FromSeconds(30.0), TimeSpan.FromMinutes(30.0), enableMonitor: true, 1, 1, string.Empty);
				return new UnifiedPolicyOnPremSyncTimerJob(_webApp, configuration);
			}, strSchedule, fSetSchedule);
		case "UnifiedPolicyFileSyncJobDefinition":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UnifiedPolicyFileSyncJobDefinition>(webApp, "UnifiedPolicyFileSyncJobDefinition", (TimerJobUtility.CreateNewJobDefinition<UnifiedPolicyFileSyncJobDefinition>)((SPWebApplication _webApp) => new UnifiedPolicyFileSyncJobDefinition(_webApp)), strSchedule, fSetSchedule);
		case "UnifiedPolicyFileSyncUrgentJobDefinition":
			return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<UnifiedPolicyFileSyncUrgentJobDefinition>(webApp, "UnifiedPolicyFileSyncUrgentJobDefinition", (TimerJobUtility.CreateNewJobDefinition<UnifiedPolicyFileSyncUrgentJobDefinition>)((SPWebApplication _webApp) => new UnifiedPolicyFileSyncUrgentJobDefinition(_webApp)), strSchedule, fSetSchedule);
		default:
		{
			IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<DarProcessingMuxJobDefinition>.GetJobNames(DarProcessingMuxJobDefinition.DefaultName, DarProcessingMuxJobDefinition.MaxJobCount);
			IEnumerable<string> jobNames2 = SPMultiInstanceJobDBSelector<HiPriPolicyProcessingMuxJobDefinition>.GetJobNames(HiPriPolicyProcessingMuxJobDefinition.DefaultName, HiPriPolicyProcessingMuxJobDefinition.MaxJobCount);
			IEnumerable<string> jobNames3 = SPMultiInstanceJobDBSelector<ExpirationProcessingMuxJobDefinition>.GetJobNames(ExpirationProcessingMuxJobDefinition.DefaultName, ExpirationProcessingMuxJobDefinition.MaxJobCount);
			if (jobNames.Contains(strJobName))
			{
				return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<DarProcessingMuxJobDefinition>(webApp, strJobName, (TimerJobUtility.CreateNewJobDefinition<DarProcessingMuxJobDefinition>)((SPWebApplication _webApp) => new DarProcessingMuxJobDefinition(strJobName, _webApp)), strSchedule, fSetSchedule);
			}
			if (jobNames2.Contains(strJobName))
			{
				return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<HiPriPolicyProcessingMuxJobDefinition>(webApp, strJobName, (TimerJobUtility.CreateNewJobDefinition<HiPriPolicyProcessingMuxJobDefinition>)((SPWebApplication _webApp) => new HiPriPolicyProcessingMuxJobDefinition(strJobName, _webApp)), strSchedule, fSetSchedule);
			}
			if (jobNames3.Contains(strJobName))
			{
				return (SPJobDefinition)(object)TimerJobUtility.EnsureJobDefinitionSchedule<ExpirationProcessingMuxJobDefinition>(webApp, strJobName, (TimerJobUtility.CreateNewJobDefinition<ExpirationProcessingMuxJobDefinition>)((SPWebApplication _webApp) => new ExpirationProcessingMuxJobDefinition(strJobName, _webApp)), strSchedule, fSetSchedule);
			}
			throw new NotSupportedException("Unrecognized job: " + strJobName);
		}
		}
	}
}
