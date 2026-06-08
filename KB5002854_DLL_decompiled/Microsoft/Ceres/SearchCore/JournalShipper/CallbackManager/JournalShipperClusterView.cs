using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class JournalShipperClusterView : IJournalShipperClusterView
{
	private readonly ILogFront log;

	private readonly IClock clock;

	private readonly IClusterStateView viewSource;

	private readonly ISyncStateNotifier syncStateNotifier;

	private ClusterView currentView;

	private readonly IDictionary<string, DateTime> promotedMembers = new Dictionary<string, DateTime>();

	public bool Ready
	{
		get
		{
			if (currentView != null)
			{
				return currentView.ReplicationStatus != null;
			}
			return false;
		}
	}

	private string Primary
	{
		get
		{
			if (currentView != null)
			{
				return currentView.Primary;
			}
			return null;
		}
	}

	public IEnumerable<string> RequiredSynchronizedMembers
	{
		get
		{
			ThrowIfNotReady();
			return currentView.ReplicationStatus.RequiredSynchronizationMembers.Union(promotedMembers.Keys).Except(new string[1] { currentView.Primary });
		}
	}

	internal JournalShipperClusterView(Config config, IClusterStateView view, ISyncStateNotifier syncStateNotifier)
	{
		log = config.CreateLogger((LogCategory)0);
		viewSource = view;
		clock = config.Clock;
		this.syncStateNotifier = syncStateNotifier;
	}

	public ClusterReplicationStatus RefreshReplicationStatus()
	{
		Update();
		if (Ready && PrimaryAllowedToLeaveBehind())
		{
			((ILevelMessageLogger)log.TraceTag(8198043u, "RefreshReplicationStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\JournalShipperClusterView.cs", 57)).Medium("Primary is left behind. Registering it in sync.", new object[0]);
			syncStateNotifier.RequestPromotion(currentView.Primary);
		}
		if (currentView != null)
		{
			return currentView.ReplicationStatus;
		}
		return null;
	}

	public bool Promote(string member, ILogMessageBuilder logEntry)
	{
		if (currentView == null || currentView.ReplicationStatus == null || !currentView.ReplicationStatus.RequiredSynchronizationMembers.Contains(member) || currentView.ReplicationStatus.PermittedLeaveBehindMembers.Contains(member))
		{
			if (promotedMembers.ContainsKey(member))
			{
				logEntry.Add("Already promoted.", "Promote", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\JournalShipperClusterView.cs", 73);
			}
			else
			{
				logEntry.Add("Promoting to in sync.", "Promote", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\JournalShipperClusterView.cs", 77);
				promotedMembers.Add(member, clock.UtcNow);
			}
			return true;
		}
		logEntry.Format("Promote", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\JournalShipperClusterView.cs", 84).Add("Replication state does not fit promotion: {0}", new object[1] { (currentView == null || currentView.ReplicationStatus == null) ? "(null)" : ((object)currentView.ReplicationStatus).ToString() });
		return false;
	}

	private bool PrimaryAllowedToLeaveBehind()
	{
		return currentView.ReplicationStatus.PermittedLeaveBehindMembers.Contains(currentView.Primary);
	}

	private void Update()
	{
		currentView = viewSource.View;
		promotedMembers.Clear();
		((ILevelMessageLogger)log.TraceTag(8198045u, "Update", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\JournalShipperClusterView.cs", 100)).Medium("New state received: {0}.", new object[1] { ToString() });
	}

	public override string ToString()
	{
		if (currentView == null)
		{
			return "[No cluster state view received]";
		}
		return string.Format(CultureInfo.InvariantCulture, "[Primary: {0}, Replication state: {1}]", new object[2]
		{
			Primary ?? "(null)",
			(currentView.ReplicationStatus != null) ? ((object)currentView.ReplicationStatus).ToString() : "(null)"
		});
	}

	private void ThrowIfNotReady()
	{
		if (!Ready)
		{
			throw new InvalidOperationException("Must be ready to call this function.");
		}
	}
}
