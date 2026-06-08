using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class InitializationSubWorkItem : SubWorkItemBase
{
	internal InitializationSubWorkItem(SyncJob syncJob)
		: base(syncJob)
	{
	}

	public override void Execute()
	{
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Initialization SubWorkItem Begin", "Unified Policy Sync Initialization SubWorkItem Begin", null);
		SyncWorkItem workItem = base.SyncJob.CurrentWorkItem;
		workItem.TryCount++;
		SyncAgentContext agentContext = (SyncAgentContext)base.SyncJob.SyncAgentContext;
		base.SyncJob.MonitorEventTracker.TrackLatencyWrapper(LatencyType.TenantInfo, delegate
		{
			base.SyncJob.TenantInfoProvider = agentContext.TenantInfoProviderFactory.CreateTenantInfoProvider(workItem.TenantContext, workItem.Workload);
			base.SyncJob.TenantInfo = base.SyncJob.TenantInfoProvider.Load();
			if (base.SyncJob.TenantInfo == null)
			{
				base.SyncJob.TenantInfo = new TenantInfo(workItem.TenantContext.TenantId, workItem.SyncSvcUrl, new Dictionary<ConfigurationObjectType, SyncInfo>
				{
					{
						ConfigurationObjectType.Policy,
						new SyncInfo()
					},
					{
						ConfigurationObjectType.Rule,
						new SyncInfo()
					},
					{
						ConfigurationObjectType.Binding,
						new SyncInfo()
					},
					{
						ConfigurationObjectType.Association,
						new SyncInfo()
					}
				});
			}
			else
			{
				if (base.SyncJob.TenantInfo.SyncInfoTable == null || !base.SyncJob.TenantInfo.SyncInfoTable.Any())
				{
					base.SyncJob.TenantInfo.SyncInfoTable = new Dictionary<ConfigurationObjectType, SyncInfo>
					{
						{
							ConfigurationObjectType.Policy,
							new SyncInfo()
						},
						{
							ConfigurationObjectType.Rule,
							new SyncInfo()
						},
						{
							ConfigurationObjectType.Binding,
							new SyncInfo()
						},
						{
							ConfigurationObjectType.Association,
							new SyncInfo()
						}
					};
				}
				base.SyncJob.TenantInfo.TenantId = workItem.TenantContext.TenantId;
				base.SyncJob.TenantInfo.SyncSvcUrl = workItem.SyncSvcUrl;
			}
			base.SyncJob.TenantInfo.LastAttemptedSyncUTC = DateTime.UtcNow;
			base.SyncJob.TenantInfo.LastMasterCorrelationId = workItem.ExternalIdentity;
			base.SyncJob.TenantInfoProvider.Save(base.SyncJob.TenantInfo);
		});
		base.SyncJob.MonitorEventTracker.TrackLatencyWrapper(LatencyType.Initialization, delegate
		{
			if (string.IsNullOrWhiteSpace(agentContext.SyncAgentConfig.CertificateSubject))
			{
				ICredentials credential = agentContext.CredentialFactory.GetCredential(workItem.TenantContext);
				base.SyncJob.SyncSvcClient = agentContext.SyncSvcClientFactory.CreatePolicySyncWebserviceClient(new EndpointAddress(workItem.SyncSvcUrl), credential, agentContext.SyncAgentConfig.PartnerName);
			}
			else
			{
				X509Certificate2 credential2 = agentContext.CredentialFactory.GetCredential(agentContext.SyncAgentConfig.CertificateSubject);
				base.SyncJob.SyncSvcClient = agentContext.SyncSvcClientFactory.CreatePolicySyncWebserviceClient(new EndpointAddress(workItem.SyncSvcUrl), credential2, agentContext.SyncAgentConfig.PartnerName);
			}
			base.SyncJob.PolicyConfigProvider = agentContext.PolicyConfigProviderFactory.CreateForSyncEngine(workItem.TenantContext.TenantId, workItem.TenantContext.TenantContextInfo, agentContext.SyncAgentConfig.EnablePolicyApplication, base.SyncJob.LogProvider);
			base.SyncJob.PolicyConfigProvider.PolicyConfigCommitted += base.SyncJob.OnPolicyConfigCommitted;
			base.SyncJob.PolicyConfigProvider.PolicyApplicationChangeScheduled += base.SyncJob.OnPolicyApplicationChangeScheduled;
		});
		string syncCorrelationId = base.SyncJob.LogProvider.GetSyncCorrelationId(workItem);
		base.SyncJob.MonitoringStatusCache = new DiagnosticsMonitoringStatusCache(workItem.TenantContext.TenantId, syncCorrelationId, delegate(IEnumerable<PublishMonitoringStatus> statuses)
		{
			base.SyncJob.PolicyConfigProvider.PublishMonitoringStatus(statuses, base.SyncJob.SyncSvcClient, agentContext.SyncAgentConfig.PartnerName);
		});
		base.SyncJob.LogProvider.LogOneEntry("UnifiedPolicySyncAgent", base.SyncJob.CurrentWorkItem.TenantContext.TenantId.ToString(), base.SyncJob.CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy Sync Initialization SubWorkItem End", "Unified Policy Sync Initialization SubWorkItem End", null);
	}

	public override void BeginExecute(Action<SubWorkItemBase> callback)
	{
		Execute();
		callback(this);
	}
}
