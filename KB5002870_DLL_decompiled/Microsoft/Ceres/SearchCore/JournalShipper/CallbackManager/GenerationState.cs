using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class GenerationState : IGenerationState
{
	private readonly ILogFront log;

	private readonly Config config;

	private readonly IJournalShipperClusterView view;

	private readonly IStateChangeNotifier synchronizer;

	private readonly ISyncStateNotifier syncStateNotifier;

	private readonly HashSet<string> receivedPreparedCallbacks = new HashSet<string>();

	public IEnumerable<string> MissingCallbacks => view.RequiredSynchronizedMembers.Except(receivedPreparedCallbacks);

	public GenerationId CurrentGeneration { get; private set; }

	public DateTime LastOutofSyncCallbackUtc { get; private set; }

	internal GenerationState(Config config, IJournalShipperClusterView view, IStateChangeNotifier synchronizer, ISyncStateNotifier syncStateNotifier)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		log = config.CreateLogger((LogCategory)0);
		this.config = config;
		this.view = view;
		this.synchronizer = synchronizer;
		this.syncStateNotifier = syncStateNotifier;
		CurrentGeneration = GenerationId.Armageddon;
		LastOutofSyncCallbackUtc = DateTime.MinValue;
	}

	public bool HasAllRequiredCallbacks()
	{
		return !MissingCallbacks.Any();
	}

	public void StartGeneration(GenerationId generationId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CurrentGeneration = generationId;
		receivedPreparedCallbacks.Clear();
		((ILevelMessageLogger)log.TraceTag(8198021u, "StartGeneration", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 55)).Verbose("Starting generation {0}.", new object[1] { generationId });
	}

	public void RecoveryFinished(GenerationId generationId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		CurrentGeneration = generationId;
		((ILevelMessageLogger)log.TraceTag(8198023u, "RecoveryFinished", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 61)).Verbose("Finished recovery of generation {0}.", new object[1] { generationId });
	}

	private bool PromoteIfLeftBehind(string member, ILogMessageBuilder logEntry)
	{
		if (view.Promote(member, logEntry))
		{
			syncStateNotifier.RequestPromotion(member);
			LastOutofSyncCallbackUtc = DateTime.MinValue;
			return true;
		}
		return false;
	}

	private void TagLatestGenerationPrepared(string member, ILogMessageBuilder logEntry)
	{
		bool flag = PromoteIfLeftBehind(member, logEntry);
		if (flag | receivedPreparedCallbacks.Add(member))
		{
			synchronizer.NotifyStateChange();
		}
	}

	public void GenerationPrepared(GenerationId generationId, string member)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8198025u, "GenerationPrepared", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 89)).BuildVerbose();
		try
		{
			if (generationId == CurrentGeneration)
			{
				val.Format("GenerationPrepared", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 93).Add("Member {0}, prepared current generation {1}.", new object[2] { member, generationId });
				TagLatestGenerationPrepared(member, val);
			}
			else
			{
				val.Format("GenerationPrepared", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 98).Add("Member {0}, prepared old generation {1} (!= {2}).", new object[3] { member, generationId, CurrentGeneration });
				LastOutofSyncCallbackUtc = config.Clock.UtcNow;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void GenerationEnded(GenerationId generationId, string member)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8198027u, "GenerationEnded", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 107)).BuildVerbose();
		try
		{
			if (generationId == CurrentGeneration)
			{
				val.Format("GenerationEnded", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 111).Add("Member {0}, committed current generation {1}.", new object[2] { member, generationId });
				TagLatestGenerationPrepared(member, val);
			}
			else
			{
				val.Format("GenerationEnded", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 116).Add("Member {0}, committed old generation {1} (!= {2}).", new object[3] { member, generationId, CurrentGeneration });
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override string ToString()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "[Current generation: {0}, Need callbacks from: [{1}], Received callbacks from: [{2}]]", new object[3]
		{
			CurrentGeneration,
			string.Join(", ", view.RequiredSynchronizedMembers.OrderBy((string s) => s)),
			string.Join(", ", receivedPreparedCallbacks.OrderBy((string s) => s))
		});
	}

	public bool HasRecentProgress()
	{
		if (LastOutofSyncCallbackUtc == DateTime.MinValue)
		{
			return false;
		}
		return config.Clock.UtcNow - LastOutofSyncCallbackUtc < config.ProgressRequirementForCatchupWait;
	}

	public void Update(ClusterReplicationStatus newReplicationState)
	{
		IEnumerable<string> enumerable = receivedPreparedCallbacks.Except(newReplicationState.RequiredSynchronizationMembers);
		((ILevelMessageLogger)log.TraceTag(8198029u, "Update", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\JournalShipper\\CallbackManager\\GenerationState.cs", 145)).Medium("Removing members [{0}] from set of prepared callbacks as member is not required to be in sync.", new object[1] { string.Join(", ", enumerable) });
		receivedPreparedCallbacks.RemoveWhere(enumerable.Contains<string>);
	}
}
