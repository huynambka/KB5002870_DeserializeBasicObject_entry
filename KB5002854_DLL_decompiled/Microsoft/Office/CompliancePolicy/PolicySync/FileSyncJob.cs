using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal class FileSyncJob : JobBase, IDisposable
{
	internal ITenantInfoProvider FileSyncTenantInfoProvider { get; set; }

	internal TenantInfo FileSyncTenantInfo { get; set; }

	internal FileSyncWorkItem CurrentWorkItem { get; set; }

	public FileSyncJob(FileSyncWorkItem workItem, Action<JobBase> onJobCompleted, FileSyncAgentContext fileSyncAgentContext)
		: this(new List<FileSyncWorkItem> { workItem }, onJobCompleted, fileSyncAgentContext)
	{
	}

	public FileSyncJob(IEnumerable<FileSyncWorkItem> workItems, Action<JobBase> onJobCompleted, FileSyncAgentContext fileSyncAgentContext)
		: base(workItems, onJobCompleted, fileSyncAgentContext)
	{
		if (base.WorkItems.Count() != 1)
		{
			throw new NotSupportedException("For file sync job, only one work item per job is allowed. The input work item count is instead " + base.WorkItems.Count());
		}
		CurrentWorkItem = (FileSyncWorkItem)base.WorkItems.First();
	}

	public static string CreateDiagnosticHeader()
	{
		return $"ClientName={Environment.MachineName.ToUpper()} BuildVersion={CommonUtility.GetAssemblyFileVersion()}";
	}

	public override void Begin(object state)
	{
		SafeExecute(delegate
		{
			BeginImpl(state);
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal void DoWork(FileSyncWorkItem fileSyncWorkItem)
	{
		FileSyncAgentContext fileSyncAgentContext = (FileSyncAgentContext)base.SyncAgentContext;
		switch (fileSyncWorkItem.SyncType)
		{
		case ConfigurationObjectType.CustomClassification:
			FileSyncTenantInfoProvider = base.SyncAgentContext.TenantInfoProviderFactory.CreateTenantInfoProviderForCustomClassificationFileSync(fileSyncWorkItem.TenantContext, CurrentWorkItem.Workload);
			break;
		case ConfigurationObjectType.TenantPolicyConfig:
			FileSyncTenantInfoProvider = base.SyncAgentContext.TenantInfoProviderFactory.CreateTenantInfoProviderForTenantPolicyConfigFileSync(fileSyncWorkItem.TenantContext, CurrentWorkItem.Workload);
			break;
		default:
			throw new SyncAgentPermanentException("Only SyncType of CustomClassification and TenantPolicyConfig are supported. Input synctype is " + CurrentWorkItem.SyncType);
		}
		FileSyncTenantInfo = FileSyncTenantInfoProvider.Load();
		if (FileSyncTenantInfo == null)
		{
			FileSyncTenantInfo = new TenantInfo(fileSyncWorkItem.TenantContext.TenantId, string.Empty, new Dictionary<ConfigurationObjectType, SyncInfo>
			{
				{
					ConfigurationObjectType.CustomClassification,
					new SyncInfo()
				},
				{
					ConfigurationObjectType.TenantPolicyConfig,
					new SyncInfo()
				}
			});
		}
		fileSyncAgentContext.FileSyncStore.TenantInfoProvider = FileSyncTenantInfoProvider;
		FileSyncClient fileSyncClient = null;
		if (fileSyncAgentContext.CustomHttpMessageHandler != null)
		{
			fileSyncClient = new FileSyncClient(fileSyncAgentContext.CustomHttpMessageHandler);
		}
		else
		{
			ICredentials credential = fileSyncAgentContext.CredentialFactory.GetCredential(fileSyncWorkItem.TenantContext);
			fileSyncClient = new FileSyncClient(credential);
		}
		using (fileSyncClient)
		{
			FileSyncAgent fileSyncAgent = new FileSyncAgent(fileSyncAgentContext.FileSyncStore, fileSyncClient, fileSyncAgentContext.LogProvider, fileSyncAgentContext.PerfCounterProvider, fileSyncAgentContext.MonitorProvider, CreateDiagnosticHeader());
			if (!fileSyncWorkItem.FirstExecutionTimeUTC.HasValue)
			{
				fileSyncWorkItem.FirstExecutionTimeUTC = DateTime.UtcNow;
			}
			else
			{
				fileSyncWorkItem.LastExecutionTimeUTC = DateTime.UtcNow;
			}
			base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy file sync WorkItem Details", $"Unified Policy file sync WorkItem Details: SyncType: {CurrentWorkItem.SyncType}, threadId: {Thread.CurrentThread.ManagedThreadId} ", null);
			Task task = fileSyncAgent.RunFileSyncAsync(fileSyncWorkItem.SyncType, fileSyncWorkItem.SyncSvcUrl, FileSyncTenantInfo);
			if (!task.Wait(base.SyncAgentContext.SyncAgentConfig.WorkItemAsyncExecuteWaitTime))
			{
				throw new SyncAgentTransientException(string.Format(CultureInfo.InvariantCulture, "Unified Policy file sync work item did not complete within {0} seconds.", new object[1] { base.SyncAgentContext.SyncAgentConfig.WorkItemAsyncExecuteWaitTime.Seconds }));
			}
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && FileSyncTenantInfoProvider != null)
		{
			FileSyncTenantInfoProvider.Dispose();
			FileSyncTenantInfoProvider = null;
		}
	}

	private void SafeExecute(Action executionDelegate)
	{
		try
		{
			GrayException.MapAndReportGrayExceptions(executionDelegate);
		}
		catch (GrayException ex)
		{
			CurrentWorkItem.Errors.Add(new SyncAgentPermanentException($"Permanent error in file sync invocation - Begin. Details: {ex.Message}", ex, isPerObjectException: false));
			WorkItemCompleted(CurrentWorkItem);
			JobCompleted();
		}
	}

	private void BeginImpl(object state)
	{
		if (!base.HostStateProvider.IsShuttingDown())
		{
			base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy file sync WorkItem Details", $"Unified Policy file sync WorkItem Details: SyncType: {CurrentWorkItem.SyncType} ", null);
			CurrentWorkItem.TryCount++;
			try
			{
				DoWork(CurrentWorkItem);
			}
			catch (AggregateException ex)
			{
				bool flag = false;
				if (ex.InnerExceptions != null)
				{
					foreach (Exception innerException in ex.InnerExceptions)
					{
						if (innerException is SyncAgentPermanentException)
						{
							CurrentWorkItem.Errors.Add(new SyncAgentPermanentException(ex.Flatten().ToString(), ex));
							flag = true;
							break;
						}
						if (innerException is SyncAgentAuthenticationFailureException)
						{
							CurrentWorkItem.Errors.Add(new SyncAgentAuthenticationFailureException(ex.Flatten().ToString(), ex));
							flag = true;
							break;
						}
						if (innerException is SyncAgentNetworkFailureException)
						{
							CurrentWorkItem.Errors.Add(new SyncAgentNetworkFailureException(ex.Flatten().ToString(), ex));
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					CurrentWorkItem.Errors.Add(new SyncAgentTransientException(ex.Flatten().ToString(), ex));
				}
			}
			catch (SyncAgentPermanentException item)
			{
				CurrentWorkItem.Errors.Add(item);
			}
			catch (SyncAgentTransientException item2)
			{
				CurrentWorkItem.Errors.Add(item2);
			}
			WorkItemCompleted(CurrentWorkItem);
		}
		else
		{
			base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", CurrentWorkItem.TenantContext.TenantId.ToString(), CurrentWorkItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy file sync WorkItem Details", $"Not able to start sync because host is shutting down. Attempted for SyncType: {CurrentWorkItem.SyncType} ", null);
			CurrentWorkItem.Status = WorkItemStatus.NotStarted;
		}
		JobCompleted();
	}

	private void WorkItemCompleted(WorkItemBase workItem)
	{
		if (workItem.Errors != null && workItem.Errors.Any())
		{
			workItem.Status = WorkItemStatus.Fail;
			foreach (SyncAgentExceptionBase error in workItem.Errors)
			{
				base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Error, "Unified Policy File Sync WorkItem Error", "Unified Policy file sync WorkItem Error", error);
			}
		}
		else
		{
			workItem.Status = WorkItemStatus.Success;
		}
		if (FileSyncTenantInfoProvider != null)
		{
			DateTime utcNow = DateTime.UtcNow;
			Exception ex = null;
			try
			{
				FileSyncTenantInfo.LastAttemptedSyncUTC = utcNow;
				switch (workItem.Status)
				{
				case WorkItemStatus.Success:
					FileSyncTenantInfo.LastSuccessfulSyncUTC = utcNow;
					FileSyncTenantInfo.LastErrors = null;
					FileSyncTenantInfo.LastErrorTimeUTC = null;
					break;
				case WorkItemStatus.Fail:
				{
					FileSyncTenantInfo.LastErrorTimeUTC = utcNow;
					TenantInfo fileSyncTenantInfo = FileSyncTenantInfo;
					string[] lastErrors = FileSyncTenantInfo.LastErrors;
					fileSyncTenantInfo.LastErrors = ((lastErrors != null) ? ((IEnumerable<string>)lastErrors) : Enumerable.Empty<string>()).Concat(workItem.Errors.Select((SyncAgentExceptionBase p) => new SerializableException(p).ExceptionChain)).ToArray();
					break;
				}
				}
				FileSyncTenantInfoProvider.Save(FileSyncTenantInfo);
			}
			catch (SyncAgentPermanentException ex2)
			{
				CurrentWorkItem.Errors.Add(ex2);
				ex = ex2;
			}
			catch (SyncAgentTransientException ex3)
			{
				CurrentWorkItem.Errors.Add(ex3);
				ex = ex3;
			}
			if (ex != null)
			{
				base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Error, "Unified Policy file sync WorkItem End-Save TenantInfo", $"Failed to save error information to tenant info. Error is {ex.ToString()}.", ex);
				List<string> list = null;
				if (FileSyncTenantInfo != null && FileSyncTenantInfo.LastErrors != null)
				{
					list = new List<string>(FileSyncTenantInfo.LastErrors);
					list.Add(ex.ToString());
					FileSyncTenantInfo.LastErrors = list.ToArray();
				}
				else
				{
					list = new List<string>(new string[0]);
					list.Add(ex.ToString());
				}
			}
		}
		base.LogProvider.LogOneEntry("UnifiedPolicyFileSyncAgent", workItem.TenantContext.TenantId.ToString(), workItem.ExternalIdentity, ExecutionLog.EventType.Information, "Unified Policy file sync WorkItem End", $"Unified Policy file sync WorkItem End. Result is {workItem.Status}. TryCount is {workItem.TryCount}.", null);
	}

	private void JobCompleted()
	{
		try
		{
			base.OnJobCompleted(this);
		}
		finally
		{
			if (FileSyncTenantInfoProvider != null)
			{
				FileSyncTenantInfoProvider.Dispose();
				FileSyncTenantInfoProvider = null;
			}
		}
	}
}
