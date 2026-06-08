using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.DLC.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class SyncTimerJobBase : SPWorkItemJobDefinition
{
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

	public override bool AutoDeleteWorkItemWhenException => false;

	protected abstract int WorkItemsPerJob { get; }

	protected SyncTimerJobBase()
	{
	}

	protected SyncTimerJobBase(string jobName, SPWebApplication webApp, SPSyncAgentConfiguration configuration)
		: base(jobName, webApp, (SPJobLockType)1)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration");
		}
		Configuration = configuration;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		SPReliabilityMonitor monitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "ProcessWorkItems[JobName:{0},ContentDatabase:{1},WorkItemType:{2}]", new object[3]
		{
			((SPPersistedObject)this).DisplayName,
			((SPPersistedObject)contentDatabase).Name,
			((SPWorkItemJobDefinition)this).WorkItemType()
		}), TaggingUtilities.ReserveTag(9241620u), TaggingUtilities.ReserveTag(9241621u), TaggingUtilities.ReserveTag(9241622u), (SPLogType)1);
		try
		{
			bool result = true;
			if (!SPComplianceUtility.IsUnifiedPolicySyncFlightEnabled())
			{
				ULS.SendTraceTag(4822542u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UnifiedPolicySyncError: IPUnifiedPolicySync flight is not enabled");
				return false;
			}
			SPPerfCounterProvider perfCounterProvider = null;
			try
			{
				GrayException.MapAndReportGrayExceptions(delegate
				{
					//IL_0434: Expected O, but got Unknown
					//IL_0159: Unknown result type (might be due to invalid IL or missing references)
					//IL_0160: Expected O, but got Unknown
					try
					{
						perfCounterProvider = new SPPerfCounterProvider(((SPPersistedObject)((SPJobDefinition)this).WebApplication).Name, ((SPPersistedObject)((SPJobDefinition)this).WebApplication).Id);
						SyncAgentContext syncAgentContext = new SyncAgentContext(Configuration, new SPCredentialsFactory(), new TenantInfoProviderFactory(), PolicyConfigProviderManager<SPPolicyConfigProviderManager>.Instance, new SPHostStateProvider(jobState), new SPExecutionLog(), MonitoringEventPublisher.Instance, perfCounterProvider, null, null);
						PersistentWorkItemQueueProvider persistentWorkItemQueueProvider = PersistentWorkItemQueueProvider.CreateForTimerJob(workItems, Configuration.MaxQueueLength);
						SerializedJobDispatcher serializedJobDispatcher = new SerializedJobDispatcher(syncAgentContext, WorkItemsPerJob);
						MemoryWorkItemQueueProvider memoryWorkItemQueueProvider = new MemoryWorkItemQueueProvider(persistentWorkItemQueueProvider, serializedJobDispatcher, syncAgentContext);
						SerializedJobDispatcher serializedJobDispatcher2 = null;
						MemoryWorkItemQueueProvider memoryWorkItemQueueProvider2 = null;
						if (this is UnifiedPolicySyncTimerJob)
						{
							serializedJobDispatcher2 = new SerializedJobDispatcher(syncAgentContext, WorkItemsPerJob);
							memoryWorkItemQueueProvider2 = new MemoryWorkItemQueueProvider(persistentWorkItemQueueProvider, serializedJobDispatcher2, syncAgentContext);
						}
						SerializedJobDispatcher serializedJobDispatcher3 = null;
						MemoryWorkItemQueueProvider memoryWorkItemQueueProvider3 = null;
						if (this is UnifiedPolicySyncTimerJob)
						{
							serializedJobDispatcher3 = new SerializedJobDispatcher(syncAgentContext, WorkItemsPerJob);
							memoryWorkItemQueueProvider3 = new MemoryWorkItemQueueProvider(persistentWorkItemQueueProvider, serializedJobDispatcher3, syncAgentContext);
						}
						bool flag = true;
						foreach (SPWorkItem item in (SPBaseCollection)workItems)
						{
							SPWorkItem val = item;
							byte[] binaryPayload = val.BinaryPayload;
							WorkItemBase workItemBase = null;
							try
							{
								workItemBase = WorkItemBase.Deserialize(binaryPayload);
								if (workItemBase == null)
								{
									ULS.SendTraceTag(51701536u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error while Deserialization of WorkItemBase");
									continue;
								}
							}
							catch (SafeSerialization.BlockedTypeException ex3)
							{
								ULS.SendTraceTag(508870809u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error while Deserialization of WorkItemBase : exception " + ex3.Message + "Call stack :" + ex3.StackTrace);
								continue;
							}
							workItemBase.WorkItemId = val.Id.ToString();
							workItemBase.HasPersistentBackUp = true;
							try
							{
								if (this is UnifiedPolicySyncTimerJob && ((SyncWorkItem)workItemBase).Workload == Workload.OneDriveForBusiness)
								{
									memoryWorkItemQueueProvider2.Enqueue(workItemBase);
								}
								else if (this is UnifiedPolicySyncTimerJob && ((SyncWorkItem)workItemBase).Workload == Workload.ModernGroup)
								{
									memoryWorkItemQueueProvider3.Enqueue(workItemBase);
								}
								else
								{
									memoryWorkItemQueueProvider.Enqueue(workItemBase);
								}
							}
							catch (SyncAgentExceptionBase syncAgentExceptionBase)
							{
								ULSEvent.eventDlcUnifiedPolicyWorkItemEnqueueError_sss.Send(((SPPersistedObject)this).DisplayName, syncAgentExceptionBase.Message, syncAgentExceptionBase.StackTrace);
								switch (syncAgentExceptionBase.ErrorCode)
								{
								case SyncAgentErrorCode.EnqueueErrorMergeConflict:
									workItemBase.ExecuteTimeUTC = DateTime.UtcNow + Configuration.RetryStrategy.GetRetryInterval(workItemBase.TryCount);
									persistentWorkItemQueueProvider.Update(workItemBase);
									break;
								case SyncAgentErrorCode.EnqueueErrorQueueFull:
									flag = false;
									ULS.SendTraceTag(4822544u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} batch fetch limit configuration error: more work items than one job iteration could handle. Leave to next iteration.", ((SPPersistedObject)this).DisplayName, syncAgentExceptionBase.Message, syncAgentExceptionBase.StackTrace);
									break;
								case SyncAgentErrorCode.EnqueueErrorShutDown:
									flag = false;
									result = false;
									break;
								case SyncAgentErrorCode.EnqueueErrorItemFailure:
									result = false;
									throw;
								default:
									result = false;
									throw;
								}
							}
							if (!flag)
							{
								break;
							}
						}
						if (result)
						{
							serializedJobDispatcher.Dispatch(null);
							serializedJobDispatcher2?.Dispatch(null);
							serializedJobDispatcher3?.Dispatch(null);
						}
						monitor.Success();
					}
					catch (SyncAgentExceptionBase syncAgentExceptionBase2)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "UnifiedPolicySyncError: {0} job fails with Exception {1}: {2}", new object[3]
						{
							((SPPersistedObject)this).DisplayName,
							syncAgentExceptionBase2.Message,
							syncAgentExceptionBase2.StackTrace
						});
						ULS.SendTraceTag(4822545u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, text);
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241623u), text);
						throw;
					}
					catch (SPException ex4)
					{
						SPException ex5 = ex4;
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241624u), (Exception)(object)ex5);
						throw;
					}
					catch (Exception ex6)
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9241625u), ex6);
						throw;
					}
				});
			}
			catch (GrayException ex)
			{
				SyncAgentPermanentException ex2 = new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: false);
				ULS.SendTraceTag(4822546u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} job fails with Exception {1}: {2}", ((SPPersistedObject)this).DisplayName, ex2.Message, ex2.StackTrace);
				throw ex2;
			}
			return result;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}
}
