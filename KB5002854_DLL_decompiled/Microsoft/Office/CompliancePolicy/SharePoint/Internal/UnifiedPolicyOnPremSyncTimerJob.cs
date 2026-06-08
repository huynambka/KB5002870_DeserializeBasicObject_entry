using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("4719590C-4C97-4ED8-B761-0BD7970CF551")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class UnifiedPolicyOnPremSyncTimerJob : SPPausableJobDefinition
{
	public const string JobName = "UnifiedPolicyOnPremSyncTimerJob";

	[Persisted]
	private string strConfig;

	private SPSyncAgentConfiguration omConfig;

	public SPSyncAgentConfiguration Configuration
	{
		get
		{
			if (omConfig == null && !string.IsNullOrEmpty(strConfig))
			{
				omConfig = (SPSyncAgentConfiguration)SPComplianceUtility.StringToObject(strConfig);
			}
			return omConfig;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Configuration");
			}
			omConfig = value;
			strConfig = SPComplianceUtility.ObjectToString(omConfig);
		}
	}

	public override string DisplayName => Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicyOnPremSyncJobTitle);

	public override string Description => Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicyOnPremSyncJobDescription);

	public UnifiedPolicyOnPremSyncTimerJob()
	{
	}

	public UnifiedPolicyOnPremSyncTimerJob(SPWebApplication webApp, SPSyncAgentConfiguration configuration)
		: base("UnifiedPolicyOnPremSyncTimerJob", webApp, (SPServer)null, (SPJobLockType)2)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		Configuration = configuration;
	}

	public override void Execute(SPJobState jobState)
	{
		if (!SPComplianceUtility.IsUnifiedPolicySyncFlightEnabled())
		{
			ULS.SendTraceTag(8214280u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedPolicySyncError: IPUnifiedPolicySync flight is not enabled");
			return;
		}
		GrayException.Initialize(null, delegate(Exception ex3)
		{
			ULS.SendExceptionTag(8214281u, ULSCat.msoulscat_DLC_Policy, ex3);
		});
		try
		{
			GrayException.MapAndReportGrayExceptions(delegate
			{
				try
				{
					bool? flag = ((SPPersistedObject)SPFarm.LocalOrThrow).Properties["IsHybridUnifiedPolicyEnabled"] as bool?;
					if (!flag.HasValue || !flag.Value)
					{
						ULS.SendTraceTag(8762322u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Quit UnifiedPolicyOnPremSyncTimerJob because hybrid DLP scenario is not properly configured for the farm");
					}
					else
					{
						SyncWorkItem syncWorkItem = ConstructSyncWorkItem();
						if (syncWorkItem == null)
						{
							ULS.SendTraceTag(8214282u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Quit UnifiedPolicyOnPremSyncTimerJob because OAuth scenario is not properly configured for the farm, or policy center is not properly configured for the web app");
						}
						else
						{
							SyncAgentContext syncAgentContext = new SyncAgentContext(Configuration, new SPCredentialsFactory(), new TenantInfoProviderFactory(), PolicyConfigProviderManager<SPPolicyConfigProviderManager>.Instance, new SPHostStateProvider(jobState), new SPExecutionLog(), MonitoringEventPublisher.Instance, new SPPerfCounterProvider(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Name, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id), this, new SPBindingResolutionProvider());
							NullPersistentWorkItemQueueProvider persistentQueueProvider = new NullPersistentWorkItemQueueProvider();
							SerializedJobDispatcher serializedJobDispatcher = new SerializedJobDispatcher(syncAgentContext, 1);
							MemoryWorkItemQueueProvider memoryWorkItemQueueProvider = new MemoryWorkItemQueueProvider(persistentQueueProvider, serializedJobDispatcher, syncAgentContext);
							memoryWorkItemQueueProvider.Enqueue(syncWorkItem);
							serializedJobDispatcher.Dispatch(null);
						}
					}
				}
				catch (SyncAgentExceptionBase syncAgentExceptionBase)
				{
					ULS.SendTraceTag(8214283u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} job fails with Exception {1}: {2}", ((SPPersistedObject)this).DisplayName, syncAgentExceptionBase.Message, syncAgentExceptionBase.StackTrace);
					throw;
				}
			});
		}
		catch (GrayException ex)
		{
			SyncAgentPermanentException ex2 = new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: false);
			ULS.SendTraceTag(8214284u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} job fails with Exception {1}: {2}", ((SPPersistedObject)this).DisplayName, ex2.Message, ex2.StackTrace);
			throw ex2;
		}
	}

	internal SyncWorkItem ConstructSyncWorkItem()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(((SPJobDefinition)this).WebApplication.Sites[0].RootWeb);
		if (string.IsNullOrWhiteSpace(policyCenterUrl))
		{
			return null;
		}
		SPSite val = new SPSite(policyCenterUrl);
		Guid? msoTenantId;
		try
		{
			msoTenantId = SPComplianceUtility.GetMsoTenantId(val);
			if (!msoTenantId.HasValue)
			{
				return null;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string unifiedPolicyOnPremSyncSvcUrl = SPComplianceUtility.GetUnifiedPolicyOnPremSyncSvcUrl(policyCenterUrl);
		string text = Guid.NewGuid().ToString();
		SyncChangeInfo[] changeInfoList = new SyncChangeInfo[3]
		{
			new SyncChangeInfo(ConfigurationObjectType.Policy, ChangeType.Update),
			new SyncChangeInfo(ConfigurationObjectType.Rule, ChangeType.Update),
			new SyncChangeInfo(ConfigurationObjectType.Binding, ChangeType.Update)
		};
		SyncWorkItem syncWorkItem = new SyncWorkItem(text, processNow: false, new TenantContext(msoTenantId.Value, policyCenterUrl), changeInfoList, unifiedPolicyOnPremSyncSvcUrl, fullSyncForTenant: false, Workload.SharePointOnPremises, hasPersistentBackup: true);
		syncWorkItem.WorkItemId = text;
		return syncWorkItem;
	}
}
