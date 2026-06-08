using System;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarServiceProvider : DarServiceProvider
{
	private SPContentDatabase contentDatabase;

	private SPJobState jobState;

	private SPDarTaskQueue darTaskQueue;

	private SPDarTaskAggregateProvider darTaskAggregateProvider;

	private SPDarTaskFactory darTaskFactory;

	private SPPerfCounterProvider spPerformanceCounter;

	private bool useChangeBasedTaskProcessing;

	public SPDarServiceProvider(SPContentDatabase contentDatabase, SPJobState jobState)
		: this(contentDatabase, jobState, useChangeBasedTaskProcessing: false)
	{
	}

	internal SPDarServiceProvider(SPContentDatabase contentDatabase, SPJobState jobState, bool useChangeBasedTaskProcessing)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (jobState == null)
		{
			ULS.SendTraceTag(4842240u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Initializing Dar Service Provider with null JobState.");
		}
		this.contentDatabase = contentDatabase;
		this.jobState = jobState;
		this.useChangeBasedTaskProcessing = useChangeBasedTaskProcessing;
	}

	protected override DarTaskQueue CreateDarTaskQueue()
	{
		if (darTaskQueue == null)
		{
			darTaskQueue = new SPDarTaskQueue(contentDatabase, useChangeBasedTaskProcessing);
		}
		return darTaskQueue;
	}

	protected override DarTaskAggregateProvider CreateDarTaskAggregateProvider()
	{
		if (darTaskAggregateProvider == null)
		{
			darTaskAggregateProvider = new SPDarTaskAggregateProvider(contentDatabase.WebApplication);
		}
		return darTaskAggregateProvider;
	}

	protected override DarTaskFactory CreateDarTaskFactory()
	{
		if (darTaskFactory == null)
		{
			darTaskFactory = new SPDarTaskFactory(contentDatabase);
		}
		return darTaskFactory;
	}

	protected override DarWorkloadHost CreateDarWorkloadHost()
	{
		return new SPDarWorkloadHost(jobState);
	}

	protected override ExecutionLog CreateExecutionLog()
	{
		return new SPExecutionLog();
	}

	protected override PerfCounterProvider CreatePerformanceCounter()
	{
		if (spPerformanceCounter == null)
		{
			spPerformanceCounter = new SPPerfCounterProvider(((SPPersistedObject)contentDatabase.WebApplication).Name, ((SPPersistedObject)contentDatabase.WebApplication).Id);
		}
		return spPerformanceCounter;
	}

	protected override IMonitoringNotification CreateAlertProvider()
	{
		return MonitoringEventPublisher.Instance;
	}

	protected internal override IPolicySyncWebserviceClient TryGetSyncSvcClient(TenantContext tenantContext)
	{
		using ITenantInfoProvider tenantInfoProvider = new TenantInfoProviderFactory().CreateTenantInfoProvider(tenantContext, SPGlobal.IsSPO ? Workload.SharePoint : Workload.SharePointOnPremises);
		TenantInfo tenantInfo = tenantInfoProvider.Load();
		if (tenantInfo == null || string.IsNullOrWhiteSpace(tenantInfo.SyncSvcUrl))
		{
			return null;
		}
		return new PolicySyncWebserviceClientFactory(base.ExecutionLog).CreatePolicySyncWebserviceClient(new EndpointAddress(tenantInfo.SyncSvcUrl), new SPCredentialsFactory().GetCredential(tenantContext), GetPartnerName());
	}

	protected internal override string GetPartnerName()
	{
		return "SpoUnifiedPolicyDarCallerId";
	}
}
