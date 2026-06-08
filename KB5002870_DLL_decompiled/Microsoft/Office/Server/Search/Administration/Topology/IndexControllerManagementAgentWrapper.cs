using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Admin;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Tools.Management.SystemController;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class IndexControllerManagementAgentWrapper : IIndexControllerManagementAgent, INodeOperationsManagementAgent, IIndexManagement, IAsyncOperations, IIndexBackupRestore, IIndexRepartitioning, IIndexDiagnostics
{
	private readonly SearchTopology topology;

	private readonly ISearchTopologyManager manager;

	private readonly TimeSpan defaultRetryTimeout = TimeSpan.FromSeconds(3.0);

	private readonly TimeSpan defaultConstSleepTime = TimeSpan.FromMilliseconds(100.0);

	private readonly TimeSpan defaultMaxSleepTime = TimeSpan.FromMilliseconds(1000.0);

	public IEnumerable<string> IndexSystemNames => RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).IndexSystemNames);

	public IEnumerable<string> NodeNames => RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).NodeNames);

	public IndexControllerManagementAgentWrapper(SearchTopology topology, ISearchTopologyManager manager)
	{
		this.topology = topology;
		this.manager = manager;
	}

	private void RetryWhileNoEndPoint(Action<IIndexControllerManagementAgent> action)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			action(agent);
			return 0;
		});
	}

	private T RetryWhileNoEndPoint<T>(Func<IIndexControllerManagementAgent, T> action)
	{
		//IL_0072: Expected O, but got Unknown
		Exception ex = null;
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = defaultConstSleepTime;
		int num = 1;
		while (DateTime.UtcNow - utcNow < defaultRetryTimeout)
		{
			try
			{
				IEnumerable<IndexComponent> source = topology.Components.OfType<IndexComponent>();
				string adminAgentName = source.First().AdminAgentName;
				SystemClient systemClient = topology.GetSystemClient();
				try
				{
					IIndexControllerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, adminAgentName);
					return action(managementAgentClient);
				}
				finally
				{
					((IDisposable)systemClient)?.Dispose();
				}
			}
			catch (ControllerException ex2)
			{
				ControllerException ex3 = ex2;
				ex = (Exception)(object)ex3;
			}
			catch (EndpointNotFoundException ex4)
			{
				ex = ex4;
			}
			catch (ServerTooBusyException ex5)
			{
				ex = ex5;
			}
			catch (InvalidOperationException ex6)
			{
				ex = ex6;
			}
			catch (TimeoutException ex7)
			{
				ex = ex7;
			}
			catch (FaultException ex8)
			{
				throw Extensions.PreserveStackTrace((Exception)ex8);
			}
			catch (CommunicationException ex9)
			{
				ex = ex9;
			}
			timeSpan += defaultConstSleepTime;
			if (timeSpan > defaultMaxSleepTime)
			{
				timeSpan = defaultMaxSleepTime;
			}
			ULS.SendTraceTag(5022882u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Connection problems with index controller. Sleeping {0} ms before next retry.", new object[1] { timeSpan }));
			ULS.SendTraceTag(5022883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Exception from WCF connection/call: {0}.", new object[1] { ex.Message }));
			Thread.Sleep(timeSpan);
			num++;
		}
		throw Extensions.PreserveStackTrace(ex);
	}

	public string AddNode()
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((INodeOperationsManagementAgent)agent).AddNode());
	}

	public string AddNamedNode(string node)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((INodeOperationsManagementAgent)agent).AddNamedNode(node));
	}

	public void RemoveNode(string node)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			((INodeOperationsManagementAgent)agent).RemoveNode(node);
		});
	}

	public int PushConfiguration()
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((INodeOperationsManagementAgent)agent).PushConfiguration());
	}

	public bool NodeOperationFinished(int handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((INodeOperationsManagementAgent)agent).NodeOperationFinished(handle));
	}

	public bool IsFinished(int handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IAsyncOperations)agent).IsFinished(handle));
	}

	public int GetIntReturnValue(int handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IAsyncOperations)agent).GetIntReturnValue(handle));
	}

	public long GetLongReturnValue(int handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IAsyncOperations)agent).GetLongReturnValue(handle));
	}

	public bool GetBoolReturnValue(int handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IAsyncOperations)agent).GetBoolReturnValue(handle));
	}

	public int CreateIndexSystem(IndexSystemModel model, string nodeName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).CreateIndexSystem(model, nodeName));
	}

	public int CreateIndexSystems(IndexSystemModel[] models, string nodeName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).CreateIndexSystems(models, nodeName));
	}

	public int NeedUpdateForIndexSystem(string name, long latestTimeStamp, bool maintainSnapshotsValue, bool pauseValue)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).NeedUpdateForIndexSystem(name, latestTimeStamp, maintainSnapshotsValue, pauseValue));
	}

	public IList<string> NeedUpdateForIndexSystems(IList<IndexSystemUpdateState> indexSystems)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).NeedUpdateForIndexSystems(indexSystems));
	}

	public int NeedToUpdateConfiguration(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).NeedToUpdateConfiguration(indexSystemName));
	}

	public int UpdateIndexSystem(IndexSystemModel model)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).UpdateIndexSystem(model));
	}

	public int UpdateIndexSystems(IndexSystemModel[] models)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).UpdateIndexSystems(models));
	}

	public int DeleteIndexSystem(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).DeleteIndexSystem(name));
	}

	public int DeleteIndexSystems(string[] names)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).DeleteIndexSystems(names));
	}

	public int ResetIndexSystem(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).ResetIndexSystem(name));
	}

	public int ResetIndexSystems(string[] names)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).ResetIndexSystems(names));
	}

	public IEnumerable<string> NodeIndexSystemNames(string node)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).NodeIndexSystemNames(node));
	}

	public IEnumerable<string> IndexSystemNodes(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).IndexSystemNodes(name));
	}

	public IndexSystemModel GetIndexSystemModel(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).GetIndexSystemModel(name));
	}

	public IList<IndexSystemModel> GetIndexSystemModels(string[] names)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).GetIndexSystemModels(names));
	}

	public IndexSystemModel CreateIndexSystemModel(string name, string modelTemplate)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).CreateIndexSystemModel(name, modelTemplate));
	}

	public string GetIndexWriterFlow(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).GetIndexWriterFlow(indexSystemName));
	}

	public IndexSystemState GetIndexSystemState(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetIndexSystemState(indexSystemName));
	}

	public ulong GetTenantSize(Guid tenantId, string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetTenantSize(tenantId, indexSystemName));
	}

	public IList<TenantSize> GetAllTenantsSize()
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetAllTenantsSize());
	}

	public IList<TenantSize> GetTenantSizesForIndexSystem(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetTenantSizesForIndexSystem(indexSystemName));
	}

	public IList<TenantSize> GetTopNTenantsSize(int n)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetTopNTenantsSize(n));
	}

	public ulong GetDocumentCount()
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetDocumentCount());
	}

	public long[] GetDocumentIdentifiers(long firstIdentifier)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetDocumentIdentifiers(firstIdentifier));
	}

	public long[] GetDocumentIdentifiersPerTenant(long firstIdentifier, Guid tenant)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetDocumentIdentifiersPerTenant(firstIdentifier, tenant));
	}

	public ActorIdentifiers GetActorIdentifiers(long firstIdentifier)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetActorIdentifiers(firstIdentifier));
	}

	public List<Edge> GetActions(long actorId, Guid tenantId)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetActions(actorId, tenantId));
	}

	public string StartFirstPhase(string indexSystemName, string directory)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).StartFirstPhase(indexSystemName, directory));
	}

	public string StartFirstPhaseP2P(string indexSystemName, string handle, IList<string> directories)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).StartFirstPhaseP2P(indexSystemName, handle, directories));
	}

	public int ProgressFirstPhase(string handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).ProgressFirstPhase(handle));
	}

	public void StartSecondPhase(string handle)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			((IIndexBackupRestore)agent).StartSecondPhase(handle);
		});
	}

	public int ProgressSecondPhase(string handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).ProgressSecondPhase(handle));
	}

	public void AbortBackup(string handle)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			((IIndexBackupRestore)agent).AbortBackup(handle);
		});
	}

	public long DiskSize(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).DiskSize(indexSystemName));
	}

	public IEnumerable<string> DiskLocations(string host)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).DiskLocations(host));
	}

	public string Restore(string indexSystemName, string directory, bool allReplicas, bool allowMove)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).Restore(indexSystemName, directory, allReplicas, allowMove));
	}

	public int ProgressRestore(string handle)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).ProgressRestore(handle));
	}

	public bool IsPaused(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).IsPaused(indexSystemName));
	}

	public bool IsPausedForBackup(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).IsPausedForBackup(indexSystemName));
	}

	public bool IsResumed(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).IsResumed(indexSystemName));
	}

	public bool IsMaintainSnapshots(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).IsMaintainSnapshots(indexSystemName));
	}

	public bool IsReleaseSnapshots(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexBackupRestore)agent).IsReleaseSnapshots(indexSystemName));
	}

	public bool IsEmptyIndex(string indexSystemName)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexRepartitioning)agent).IsEmptyIndex(indexSystemName));
	}

	public int InitiateRepartitioning(IndexSystemModel model)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexRepartitioning)agent).InitiateRepartitioning(model));
	}

	public int GetRepartitioningState(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexRepartitioning)agent).GetRepartitioningState(name));
	}

	public void StartRepartitionCommitPhase(string name)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			((IIndexRepartitioning)agent).StartRepartitionCommitPhase(name);
		});
	}

	public void RepartitioningComplete(IndexSystemModel model)
	{
		RetryWhileNoEndPoint(delegate(IIndexControllerManagementAgent agent)
		{
			((IIndexRepartitioning)agent).RepartitioningComplete(model);
		});
	}

	public int AbortRepartitioning(string name)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexRepartitioning)agent).AbortRepartitioning(name));
	}

	public int ForceCheckpoint(string indexSystem)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexManagement)agent).ForceCheckpoint(indexSystem));
	}

	public IList<TenantStats> GetAllTenantsStats(IList<string> queries, int bucketIdx, int numBuckets)
	{
		return RetryWhileNoEndPoint((IIndexControllerManagementAgent agent) => ((IIndexDiagnostics)agent).GetAllTenantsStats(queries, bucketIdx, numBuckets));
	}
}
