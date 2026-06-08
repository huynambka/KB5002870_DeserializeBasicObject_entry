using System;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent.Reactor;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal class AsyncSyncStatePusher : ISyncStatePusher
{
	private readonly ILogFront log;

	private readonly Reactor<MemberSynchronizationData> pusher;

	internal AsyncSyncStatePusher(Config config, IClusterStateView view)
	{
		log = config.CreateLogger((LogCategory)0);
		Action<MemberSynchronizationData> obj = view.RegisterMemberSynchronizationDelta;
		Action<MemberSynchronizationData, Exception> action = delegate(MemberSynchronizationData data, Exception exception)
		{
			((ILevelMessageLogger)log.TraceTag(8198019u, ".ctor", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\AsyncSyncStatePusher.cs", 22)).Unexpected("Failed to push synchronization state: {0}", new object[1] { exception });
		};
		pusher = new Reactor<MemberSynchronizationData>(obj, action, (IReactorQueue<MemberSynchronizationData>)(object)new OverwriteReactorQueue<MemberSynchronizationData>(), (IReactorPolicy<MemberSynchronizationData>)(object)new SingleWorkerReactorPolicy<MemberSynchronizationData>());
	}

	public void Push(MemberSynchronizationData data)
	{
		pusher.RunAsync(data);
	}
}
