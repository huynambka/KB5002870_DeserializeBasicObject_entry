using System;
using System.Linq;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Utils.Thread;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class GenerationWaiter
{
	private readonly ILogFront log;

	private readonly CloseableSynchronizer synchronizer;

	private readonly IJournalShipperClusterView clusterView;

	private readonly Config config;

	private readonly IGenerationState generationState;

	private readonly ISyncStateNotifier syncStateNotifier;

	internal GenerationWaiter(CloseableSynchronizer synchronizer, IJournalShipperClusterView clusterView, Config config, IGenerationState generationState, ISyncStateNotifier syncStateNotifier)
	{
		log = config.CreateLogger((LogCategory)0);
		this.synchronizer = synchronizer;
		this.clusterView = clusterView;
		this.generationState = generationState;
		this.syncStateNotifier = syncStateNotifier;
		this.config = config;
	}

	internal TimeSpan AwaitPrepareGeneration()
	{
		((ILevelMessageLogger)log.TraceTag(8198031u, "AwaitPrepareGeneration", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 34)).Verbose("Awaiting prepare generation.", new object[0]);
		DateTime utcNow = config.Clock.UtcNow;
		WaitForReplicationStatus();
		WaitForPrepareGeneration();
		if (generationState.HasRecentProgress())
		{
			SlowDownFeedForCatchup();
		}
		return config.Clock.UtcNow - utcNow;
	}

	private void WaitForReplicationStatus()
	{
		while (((Synchronizer)synchronizer).WaitFor((Func<bool>)(() => clusterView.Ready), config.WaitForReplicationStatusLogTimeout).TimedOut())
		{
			((ILevelMessageLogger)log.TraceTag(8198033u, "WaitForReplicationStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 52)).Medium("Waiting for replication status from clustering. Has been waiting for {0} seconds.", new object[1] { ((Synchronizer)synchronizer).LastWaitResult.WaitTime.TotalSeconds });
		}
		((ILevelMessageLogger)log.TraceTag(8198035u, "WaitForReplicationStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 57)).Verbose("Replication status present.", new object[0]);
	}

	private void WaitForPrepareGeneration()
	{
		DateTime utcNow = config.Clock.UtcNow;
		while (((Synchronizer)synchronizer).WaitFor((Func<bool>)(() => generationState.HasAllRequiredCallbacks()), GetLeaveBehindTimeout()).TimedOut())
		{
			syncStateNotifier.ReportLaggingMembers(generationState.MissingCallbacks, "Missing generation callbacks", config.Clock.UtcNow - utcNow);
		}
		if (!clusterView.RequiredSynchronizedMembers.Any())
		{
			((ILevelMessageLogger)log.TraceTag(8198037u, "WaitForPrepareGeneration", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 74)).Medium("Did not wait for callbacks, there are no required receivers.", new object[0]);
			return;
		}
		((ILevelMessageLogger)log.TraceTag(8198039u, "WaitForPrepareGeneration", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 78)).Medium("Awaiting generation {0}.", new object[1] { generationState });
	}

	private void SlowDownFeedForCatchup()
	{
		((ILevelMessageLogger)log.TraceTag(8198041u, "SlowDownFeedForCatchup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationWaiter.cs", 84)).Medium("Applying breaks in order to catch up slow receivers. Will wait up to {0} seconds.", new object[1] { config.WaitForCatchupReceiversTimeout });
		((Synchronizer)synchronizer).WaitFor((Func<bool>)(() => !generationState.HasRecentProgress()), config.WaitForCatchupReceiversTimeout);
	}

	private TimeSpan GetLeaveBehindTimeout()
	{
		if (!(config.WaitForPrepareGenerationTimeout > config.OptimisticLeaveBehindTimeout))
		{
			return config.WaitForPrepareGenerationTimeout;
		}
		return config.OptimisticLeaveBehindTimeout;
	}
}
