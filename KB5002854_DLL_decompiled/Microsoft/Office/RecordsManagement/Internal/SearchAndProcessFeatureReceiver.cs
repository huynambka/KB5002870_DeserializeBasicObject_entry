using System;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAndProcessFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWebApplication wa = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		ProvisionDefaultTimerJobs(wa);
	}

	internal static void ProvisionDefaultTimerJobs(SPWebApplication wa)
	{
		if ((SPPersistedObject)(object)wa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("wa");
		}
		if (wa is SPAdministrationWebApplication)
		{
			return;
		}
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "PolicyUpdateProcessing");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "ExpirationProcessing");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "SearchAndProcess");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "HoldProcessing");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "RouterProcessingJob");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "ProjectPolicyTeamMailBoxJob");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "PreservationProcessingJob");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "PolicyProcessing");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "HiPriPolicyProcessing");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "DarProcessing");
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "DarMaintenanceJob");
		}
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "HoldSnapshotJob");
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "HoldValidationJob");
		}
		foreach (string jobName in SPMultiInstanceJobDBSelector<DarProcessingMuxJobDefinition>.GetJobNames(DarProcessingMuxJobDefinition.DefaultName, DarProcessingMuxJobDefinition.MaxJobCount))
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, jobName);
		}
		foreach (string jobName2 in SPMultiInstanceJobDBSelector<HiPriPolicyProcessingMuxJobDefinition>.GetJobNames(HiPriPolicyProcessingMuxJobDefinition.DefaultName, HiPriPolicyProcessingMuxJobDefinition.MaxJobCount))
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, jobName2);
		}
		if (SPGlobal.IsSPO)
		{
			foreach (string jobName3 in SPMultiInstanceJobDBSelector<ExpirationProcessingMuxJobDefinition>.GetJobNames(ExpirationProcessingMuxJobDefinition.DefaultName, ExpirationProcessingMuxJobDefinition.MaxJobCount))
			{
				PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, jobName3);
			}
		}
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UnifiedPolicySyncJob");
		}
		else
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UnifiedPolicyOnPremSyncTimerJob");
		}
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UnifiedPolicySyncStatusUpdateJob");
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UpdateListRetentionJob");
		}
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "GlobalHoldStampingJob");
		}
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UnifiedPolicyFileSyncJobDefinition");
		PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "UnifiedPolicyFileSyncUrgentJobDefinition");
		if (SPGlobal.IsSPO)
		{
			PolicyConfigService.EnsureJobDefinitionDefaultSchedule(wa, "PolicyEventsPurgingJob");
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		object parent = properties.Feature.Parent;
		SPWebApplication webApp = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		TimerJobUtility.RemoveJobDefinition<SearchAndProcessWIJD>(webApp, SearchAndProcessWIJD.SearchAndProcessJobName);
		TimerJobUtility.RemoveJobDefinition<PolicyProcessingJobDefinition>(webApp, "PolicyProcessing");
		TimerJobUtility.RemoveJobDefinition<DarProcessingJobDefinition>(webApp, "DarProcessing");
		TimerJobUtility.RemoveJobDefinition<HiPriPolicyProcessingJobDefinition>(webApp, "HiPriPolicyProcessing");
		if (SPGlobal.IsSPO)
		{
			TimerJobUtility.RemoveJobDefinition<SPDarMaintenanceJobDefinition>(webApp, "DarMaintenanceJob");
			TimerJobUtility.RemoveJobDefinition<UnifiedPolicySyncTimerJob>(webApp, "UnifiedPolicySyncJob");
		}
		else
		{
			TimerJobUtility.RemoveJobDefinition<UnifiedPolicyOnPremSyncTimerJob>(webApp, "UnifiedPolicyOnPremSyncTimerJob");
		}
		TimerJobUtility.RemoveJobDefinition<UnifiedPolicyFileSyncJobDefinition>(webApp, "UnifiedPolicyFileSyncJobDefinition");
		TimerJobUtility.RemoveJobDefinition<UnifiedPolicyFileSyncUrgentJobDefinition>(webApp, "UnifiedPolicyFileSyncUrgentJobDefinition");
		foreach (string jobName in SPMultiInstanceJobDBSelector<DarProcessingMuxJobDefinition>.GetJobNames(DarProcessingMuxJobDefinition.DefaultName, DarProcessingMuxJobDefinition.MaxJobCount))
		{
			TimerJobUtility.RemoveJobDefinition<DarProcessingMuxJobDefinition>(webApp, jobName);
		}
		foreach (string jobName2 in SPMultiInstanceJobDBSelector<HiPriPolicyProcessingMuxJobDefinition>.GetJobNames(HiPriPolicyProcessingMuxJobDefinition.DefaultName, HiPriPolicyProcessingMuxJobDefinition.MaxJobCount))
		{
			TimerJobUtility.RemoveJobDefinition<HiPriPolicyProcessingMuxJobDefinition>(webApp, jobName2);
		}
		if (SPGlobal.IsSPO)
		{
			foreach (string jobName3 in SPMultiInstanceJobDBSelector<ExpirationProcessingMuxJobDefinition>.GetJobNames(ExpirationProcessingMuxJobDefinition.DefaultName, ExpirationProcessingMuxJobDefinition.MaxJobCount))
			{
				TimerJobUtility.RemoveJobDefinition<ExpirationProcessingMuxJobDefinition>(webApp, jobName3);
			}
		}
		TimerJobUtility.RemoveJobDefinition<UnifiedPolicySyncStatusUpdateTimerJob>(webApp, "UnifiedPolicySyncStatusUpdateJob");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
