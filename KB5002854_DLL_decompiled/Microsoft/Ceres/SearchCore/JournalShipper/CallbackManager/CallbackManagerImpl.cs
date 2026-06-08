using System;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class CallbackManagerImpl : INamedCallbackManager
{
	private readonly CloseableSynchronizer synchronizer;

	private readonly IJournalShipperClusterView clusterView;

	private readonly ISyncStateNotifier syncStateNotifier;

	private readonly IGenerationState generationState;

	private readonly GenerationWaiter generationWaiter;

	internal CallbackManagerImpl(Config config, IClusterStateView clusterStateView, IWorkerMonitor workerMonitor)
	{
		synchronizer = new CloseableSynchronizer(config.Clock, workerMonitor);
		syncStateNotifier = new SyncStateNotifier(config, config.SyncStatePusher ?? new AsyncSyncStatePusher(config, clusterStateView));
		clusterView = new JournalShipperClusterView(config, clusterStateView, syncStateNotifier);
		generationState = new GenerationState(config, clusterView, synchronizer, syncStateNotifier);
		generationWaiter = new GenerationWaiter(synchronizer, clusterView, config, generationState, syncStateNotifier);
	}

	public void GenerationPrepared(GenerationId generationId, string receiver)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lock (synchronizer)
		{
			generationState.GenerationPrepared(generationId, receiver);
		}
	}

	public void GenerationEnded(GenerationId generationId, string receiver)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lock (synchronizer)
		{
			generationState.GenerationEnded(generationId, receiver);
		}
	}

	public void RefreshReplicationStatus()
	{
		lock (synchronizer)
		{
			ClusterReplicationStatus val = clusterView.RefreshReplicationStatus();
			if (val != null)
			{
				syncStateNotifier.Update(val);
				generationState.Update(val);
			}
			synchronizer.NotifyStateChange();
		}
	}

	public void StartGeneration(GenerationId generationId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lock (synchronizer)
		{
			generationState.StartGeneration(generationId);
		}
	}

	public void EndGeneration(GenerationId generationId)
	{
	}

	public void RollbackGeneration(GenerationId generationId)
	{
	}

	public void Close()
	{
		lock (synchronizer)
		{
			synchronizer.Close();
		}
	}

	public void RecoveryFinished(GenerationId generationId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		lock (synchronizer)
		{
			generationState.RecoveryFinished(generationId);
		}
	}

	public TimeSpan AwaitPrepareGeneration()
	{
		lock (synchronizer)
		{
			return generationWaiter.AwaitPrepareGeneration();
		}
	}
}
