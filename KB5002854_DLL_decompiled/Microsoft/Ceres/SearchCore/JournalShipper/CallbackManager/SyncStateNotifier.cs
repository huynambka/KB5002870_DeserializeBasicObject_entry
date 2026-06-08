using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class SyncStateNotifier : ISyncStateNotifier
{
	private readonly ILogFront log;

	private readonly IClock clock;

	private readonly ISyncStatePusher statePusher;

	private MemberSynchronizationData syncData;

	internal SyncStateNotifier(Config config, ISyncStatePusher pusher)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		log = config.CreateLogger((LogCategory)0);
		clock = config.Clock;
		statePusher = pusher;
		syncData = new MemberSynchronizationData().SetConfig(config.WaitForPrepareGenerationTimeout, config.OptimisticLeaveBehindTimeout);
	}

	public void ReportLaggingMembers(IEnumerable<string> missing, string reason, TimeSpan timeWaited)
	{
		log.TraceTag(8198093u, "ReportLaggingMembers", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 32).Edge().Medium("Requesting leave behind due to {0}: [{1}].", new object[2]
		{
			reason,
			string.Join(", ", missing)
		});
		PushSynchronizationState(syncData.SetMembersPendingLast(missing, timeWaited));
	}

	public void RequestPromotion(string member)
	{
		MemberSynchronizationData val = syncData.SetCaughtUpMembers(((IEnumerable<string>)syncData.LeftBehindMembersCaughtUp).Union(new string[1] { member }));
		if (!val.EqualMembers(syncData))
		{
			((ILevelMessageLogger)log.TraceTag(8198095u, "RequestPromotion", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 44)).Medium("Requesting promotion to in sync of receiver {0}.", new object[1] { member });
			PushSynchronizationState(val);
		}
		else
		{
			((ILevelMessageLogger)log.TraceTag(8198097u, "RequestPromotion", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 50)).Medium("A promote request for {0} already exist.", new object[1] { member });
		}
	}

	public void Update(ClusterReplicationStatus state)
	{
		((ILevelMessageLogger)log.TraceTag(8198099u, "Update", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 57)).Medium("Got new replication state {0}.", new object[1] { state });
		MemberSynchronizationData val = syncData.SetCaughtUpMembers(((IEnumerable<string>)syncData.LeftBehindMembersCaughtUp).Except(state.RequiredSynchronizationMembers.Except(state.PermittedLeaveBehindMembers))).SetMembersPendingLast(((IEnumerable<string>)syncData.PendingLastGeneration).Except(state.PermittedLeaveBehindMembers), syncData.PendingWaitedTime);
		if (!((IEnumerable<string>)val.PendingLastGeneration).Any())
		{
			val = val.SetMembersPendingLast((IEnumerable<string>)val.PendingLastGeneration, syncData.PendingWaitedTime);
		}
		if (!val.EqualMembers(syncData))
		{
			PushSynchronizationState(val);
		}
	}

	private void PushSynchronizationState(MemberSynchronizationData data)
	{
		if (data.EqualMembers(syncData) && data.PendingWaitedTime - syncData.PendingWaitedTime > TimeSpan.FromMinutes(2.0))
		{
			((ILevelMessageLogger)log.TraceTag(8198101u, "PushSynchronizationState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 82)).Medium("Pushing synchronization data to update timestamp waited: {0}", new object[1] { data });
		}
		else if (!data.EqualMembers(syncData))
		{
			((ILevelMessageLogger)log.TraceTag(18653892u, "PushSynchronizationState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\SyncStateNotifier.cs", 86)).Medium("Registrating new sync data {0}.", new object[1] { data });
		}
		syncData = data;
		statePusher.Push(data);
	}
}
