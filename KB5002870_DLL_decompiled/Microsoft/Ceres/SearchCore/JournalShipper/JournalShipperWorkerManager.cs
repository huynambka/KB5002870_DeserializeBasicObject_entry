using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class JournalShipperWorkerManager : IJournalShipperWorkerManager
{
	private sealed class JournalShipperWorkerManagerMutex
	{
	}

	private readonly JournalShipperWorkerManagerMutex mutex = new JournalShipperWorkerManagerMutex();

	private readonly CopyOnWriteWrapper<Dictionary<int, IJournalShipperWorker>> journalShippers = new CopyOnWriteWrapper<Dictionary<int, IJournalShipperWorker>>(new Dictionary<int, IJournalShipperWorker>(), (Func<Dictionary<int, IJournalShipperWorker>, Dictionary<int, IJournalShipperWorker>>)((Dictionary<int, IJournalShipperWorker> oldDictionary) => new Dictionary<int, IJournalShipperWorker>(oldDictionary)));

	private readonly Dictionary<string, int> nameToIdentifierNumberMapping = new Dictionary<string, int>();

	private readonly IJournalShipperWorkerFactory workerFactory;

	private readonly IThreadManager threadManager;

	private readonly IClusterStateView clusterStateView;

	private readonly ICallbackManager callbackManager;

	private readonly Action<int> removedRecieverCallback;

	private readonly LogContext log;

	private bool closed;

	private int nextJournalStreamReceiverIdentifierNumber;

	public JournalShipperWorkerManager(IJournalShipperWorkerFactory workerFactory, IThreadManager threadManager, IClusterStateView clusterStateView, ICallbackManager callbackManager, Action<int> removedRecieverCallback, LogContext log)
	{
		this.workerFactory = workerFactory;
		this.threadManager = threadManager;
		this.clusterStateView = clusterStateView;
		this.callbackManager = callbackManager;
		this.removedRecieverCallback = removedRecieverCallback;
		this.log = log;
	}

	public void RemoveStaleShippers()
	{
		ULS.SendTraceTag(4468813u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Responding to change in cluster, will review shipper workers.", new object[0]));
		Dictionary<int, IJournalShipperWorker> dictionary = journalShippers.Read().ToDictionary((KeyValuePair<int, IJournalShipperWorker> journalShipperWorker) => journalShipperWorker.Key, (KeyValuePair<int, IJournalShipperWorker> journalShipperWorker) => journalShipperWorker.Value);
		if (clusterStateView != null)
		{
			ClusterView view = clusterStateView.View;
			if (view != null && view.Members != null)
			{
				foreach (ClusterMemberInfo member in view.Members)
				{
					if (nameToIdentifierNumberMapping.TryGetValue(member.Name, out var value))
					{
						dictionary.Remove(value);
					}
				}
			}
		}
		WorkerHelper.InitiateStopAndJoinWorkers((IEnumerable<IWorker>)(object)dictionary.Values, 60000);
		foreach (IJournalShipperWorker value2 in dictionary.Values)
		{
			ULS.SendTraceTag(4468814u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Removing stale shipper: " + value2.TargetName, new object[0]));
			RemoveJournalShipperWorker(value2);
		}
	}

	public void StopAndClose()
	{
		lock (mutex)
		{
			closed = true;
		}
		WorkerHelper.InitiateStopAndJoinWorkers((IEnumerable<IWorker>)(object)journalShippers.Write((Action<Dictionary<int, IJournalShipperWorker>>)delegate(Dictionary<int, IJournalShipperWorker> d)
		{
			d.Clear();
		}).Values, 60000);
	}

	public bool TryGetShipper(int streamerId, out IJournalShipperWorker shipperWorker)
	{
		return journalShippers.Read().TryGetValue(streamerId, out shipperWorker);
	}

	public int AddJournalShipperWorker(string clusterMemberName)
	{
		lock (mutex)
		{
			if (closed)
			{
				return -3;
			}
		}
		ClusterView view = clusterStateView.View;
		ClusterMemberInfo clusterMember = view.Members.FirstOrDefault((ClusterMemberInfo member) => member.Name == clusterMemberName);
		int identifierNumber;
		if (clusterMember != null)
		{
			lock (mutex)
			{
				if (!nameToIdentifierNumberMapping.TryGetValue(clusterMemberName, out identifierNumber))
				{
					identifierNumber = nextJournalStreamReceiverIdentifierNumber++;
					nameToIdentifierNumberMapping[clusterMemberName] = identifierNumber;
				}
			}
			ULS.SendTraceTag(4468815u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Starting shipper worker for target: " + clusterMember, new object[0]));
			IJournalShipperWorker worker = workerFactory.Create(clusterMember, identifierNumber);
			journalShippers.Write((Action<Dictionary<int, IJournalShipperWorker>>)delegate(Dictionary<int, IJournalShipperWorker> oldDictionary)
			{
				if (oldDictionary.TryGetValue(identifierNumber, out var value))
				{
					ULS.SendTraceTag(4468816u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Terminating stale shipper for {0}", new object[1] { clusterMember }));
					((IWorker)value).InitiateStop();
					((IWorker)value).JoinWorker(10000);
				}
				oldDictionary[identifierNumber] = worker;
			});
			callbackManager.RegisteredReceiver(clusterMember.Name, identifierNumber);
			threadManager.StartWorker((IWorker)worker);
		}
		else
		{
			ULS.SendTraceTag(4468817u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Cluster member is null, request cluster member was: {0}, cluster state view is: {1}", new object[2] { clusterMemberName, view }));
			identifierNumber = -3;
		}
		return identifierNumber;
	}

	public void RemoveJournalShipperWorker(IJournalShipperWorker journalShipperWorker)
	{
		ULS.SendTraceTag(4468818u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Removing receiver with buffer wrapper: {0}.", new object[1] { journalShipperWorker.ReadBufferWrapper }));
		journalShippers.Write((Action<Dictionary<int, IJournalShipperWorker>>)delegate(Dictionary<int, IJournalShipperWorker> oldDictionary)
		{
			using IEnumerator<KeyValuePair<int, IJournalShipperWorker>> enumerator = oldDictionary.Where((KeyValuePair<int, IJournalShipperWorker> journalShipper) => journalShipper.Value == journalShipperWorker).GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, IJournalShipperWorker> current = enumerator.Current;
				oldDictionary.Remove(current.Key);
				removedRecieverCallback(current.Key);
			}
		});
		((IWorker)journalShipperWorker).InitiateStop();
	}
}
