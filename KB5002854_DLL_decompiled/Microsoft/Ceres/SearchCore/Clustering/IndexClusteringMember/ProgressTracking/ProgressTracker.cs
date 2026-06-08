using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;

internal sealed class ProgressTracker : IProgressTracking
{
	private readonly LogContext log;

	private readonly ConcurrentDictionary<string, UniqueGeneration> progress = new ConcurrentDictionary<string, UniqueGeneration>();

	private readonly ProgressTrackingRegistration registration;

	private readonly LocalJournalListener listener;

	internal ProgressTrackingRegistration Registration => registration;

	internal IJournalListener Listener => (IJournalListener)(object)listener;

	internal IJournalWriter JournalWriter { get; set; }

	internal GenerationId LowWaterMark
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			if (progress.Count == 0)
			{
				return GenerationId.Genesis;
			}
			GenerationId val = GenerationId.Armageddon;
			foreach (KeyValuePair<string, UniqueGeneration> item in progress)
			{
				GenerationId generation = item.Value.Generation;
				val = ((val > generation) ? generation : val);
			}
			if (!(val == GenerationId.Armageddon))
			{
				return val;
			}
			return GenerationId.Genesis;
		}
	}

	public ProgressTracker(string memberName, string cellName, string indexSystemName)
	{
		log = LoggingUtils.GetLogger(GetType(), indexSystemName, (string)null);
		registration = new ProgressTrackingRegistration(this, indexSystemName);
		listener = new LocalJournalListener(this, memberName, cellName);
	}

	public void RecordProgress(string member, UniqueGeneration generation)
	{
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(2397916u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(member + " is at " + generation, new object[0]));
		}
		progress.AddOrUpdate(member, generation, (string k, UniqueGeneration prev) => generation);
	}

	public void ForceProgress(string member, GenerationId generation)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(2397917u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format(member + " forced to " + generation, new object[0]));
		}
		UniqueGeneration gen = new UniqueGeneration(generation, string.Empty);
		progress.AddOrUpdate(member, gen, (string k, UniqueGeneration prev) => gen);
	}

	internal void Redo(ProgressTrackingEntry entry)
	{
		foreach (KeyValuePair<string, UniqueGeneration> item in entry.Progress)
		{
			RecordProgress(item.Key, item.Value);
		}
	}

	internal void PrepareEntry(ProgressTrackingEntry journalEntry)
	{
		journalEntry.Progress = progress;
	}

	internal bool KnowsAllMembers(ClusterView clusterView)
	{
		if (clusterView.ReplicationStatus == null)
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		CollectionUtils.AddAll<string, string>((ICollection<string>)hashSet, (IEnumerable<string>)clusterView.ReplicationStatus.RequiredSynchronizationMembers);
		CollectionUtils.AddAll<string, string>((ICollection<string>)hashSet, (IEnumerable<string>)clusterView.ReplicationStatus.PermittedLeaveBehindMembers);
		foreach (KeyValuePair<string, UniqueGeneration> item in progress)
		{
			if (!hashSet.Contains(item.Key))
			{
				progress.TryRemove(item.Key, out var _);
				ULS.SendTraceTag(3761046u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(item.Key + " no longer tracked since it's not in cluster.", new object[0]));
			}
		}
		return hashSet.All(progress.ContainsKey);
	}

	public void IndexActivated(string name, long lastGenerationCheckpointed)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		UniqueGeneration gen = new UniqueGeneration(GenerationId.op_Implicit(lastGenerationCheckpointed), string.Empty);
		foreach (string item in progress.Keys.Where((string n) => n != name))
		{
			progress.AddOrUpdate(item, gen, (string k, UniqueGeneration prev) => (!(gen < prev)) ? prev : gen);
		}
	}

	public void Prune(GenerationId limit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, UniqueGeneration> item in progress)
		{
			if (item.Value.Generation < limit && progress.TryRemove(item.Key, out var _))
			{
				ULS.SendTraceTag(2397918u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Pruned stale cluster member: " + item, new object[0]));
			}
		}
	}
}
