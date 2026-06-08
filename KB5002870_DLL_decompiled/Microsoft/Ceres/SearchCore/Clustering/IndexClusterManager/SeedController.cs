using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class SeedController
{
	private static readonly LogContext log = new LogContext(typeof(SeedController));

	private readonly Dictionary<string, IndexingState> sources = new Dictionary<string, IndexingState>();

	private readonly Dictionary<string, IndexingState> targets = new Dictionary<string, IndexingState>();

	private readonly Dictionary<string, DateTime> sourcesWithoutTargets = new Dictionary<string, DateTime>();

	private readonly Dictionary<string, DateTime> targetsWithoutSources = new Dictionary<string, DateTime>();

	internal TimeSpan WaitForSeedingStarted { get; set; }

	internal TimeSpan WaitForSeedingEnded { get; set; }

	internal SeedController()
	{
		WaitForSeedingStarted = TimeSpan.FromMinutes(10.0);
		WaitForSeedingEnded = TimeSpan.FromMinutes(10.0);
	}

	public void ProcessSeedStatus(Cluster cluster, IndexClusterState state, ILogMessageBuilder stateLogger)
	{
		CheckSourcesAndTargets(cluster, state, stateLogger);
		StartSeedingIfNecessary(cluster, state, stateLogger);
	}

	private static ClusterMemberInfo LookupFileTransferClusterId(Cluster cluster, string member)
	{
		return cluster.MemberInfos.Values.FirstOrDefault((ClusterMemberInfo x) => x.FileTransferClusterId == member);
	}

	private void CheckSourcesAndTargets(Cluster cluster, IndexClusterState state, ILogMessageBuilder stateLogger)
	{
		PopulateSourcesAndTargets(state);
		ProcessSources(cluster, stateLogger);
		ProcessTargets(cluster, stateLogger);
	}

	private void PopulateSourcesAndTargets(IndexClusterState state)
	{
		sources.Clear();
		targets.Clear();
		foreach (KeyValuePair<string, ClusterMemberState> item in state)
		{
			if (IsSeedSource(item.Value.State))
			{
				sources[item.Key] = item.Value.State;
			}
			else if (IsSeedTarget(item.Value.State))
			{
				targets[item.Key] = item.Value.State;
			}
		}
	}

	private static bool IsSeedTarget(IndexingState state)
	{
		string seedingSource = state.SeedingState.SeedingSource;
		if (seedingSource != null)
		{
			return !seedingSource.StartsWith("SPECIAL", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool IsSeedSource(IndexingState state)
	{
		string seedingTarget = state.SeedingState.SeedingTarget;
		if (seedingTarget != null)
		{
			return !seedingTarget.StartsWith("SPECIAL", StringComparison.Ordinal);
		}
		return false;
	}

	private void ProcessSources(Cluster cluster, ILogMessageBuilder stateLogger)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		foreach (KeyValuePair<string, IndexingState> source in sources)
		{
			string seedingTarget = source.Value.SeedingState.SeedingTarget;
			ClusterMemberInfo val = LookupFileTransferClusterId(cluster, seedingTarget);
			if (val == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Aborting seed of {0} with non-existing seeding target {1}.", new object[2] { source, seedingTarget });
				stateLogger.Add(text, "ProcessSources", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 114);
				ULS.SendTraceTag(2398049u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, text);
				AbortSeed(cluster, source, new FailureCode(2398049, text, (Severity)0), stateLogger);
			}
			else
			{
				if (targets.ContainsKey(val.Name) && cluster.MemberInfos.ContainsKey(source.Key) && !(targets[val.Name].SeedingState.SeedingSource != cluster.MemberInfos[source.Key].FileTransferClusterId))
				{
					continue;
				}
				if (sourcesWithoutTargets.TryGetValue(source.Key, out var value))
				{
					TimeSpan timeSpan = DateTime.UtcNow - value;
					if (timeSpan > WaitForSeedingStarted)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Member {0} seeding target {1}, have used more than {2} minutes to accept seed operation ({3} minutes).", source, seedingTarget, WaitForSeedingStarted.TotalMinutes, timeSpan.TotalMinutes);
						stateLogger.Add(text2, "ProcessSources", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 137);
						ULS.SendTraceTag(2398050u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, text2);
						if (AbortSeed(cluster, source, new FailureCode(2398050, text2, (Severity)0), stateLogger))
						{
							sourcesWithoutTargets.Remove(source.Key);
						}
						else
						{
							stateLogger.Add("Failed to abort seeding.", "ProcessSources", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 150);
						}
					}
					else
					{
						stateLogger.Format("ProcessSources", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 155).Add("Member {0} has yet to accept to seed target {1}.", new object[2] { source, val });
					}
				}
				else
				{
					sourcesWithoutTargets[source.Key] = DateTime.UtcNow;
				}
			}
		}
	}

	private static bool AbortSeed(Cluster cluster, KeyValuePair<string, IndexingState> source, FailureCode reason, ILogMessageBuilder stateLogger)
	{
		string key = source.Key;
		IndexingState value = source.Value;
		int? seedingHandle = value.SeedingState.SeedingHandle;
		if (!seedingHandle.HasValue)
		{
			stateLogger.Format("AbortSeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 173).Add("No handle, cannot abort seed {0}", new object[1] { value.SeedingState });
			return true;
		}
		try
		{
			cluster.Members[key].AbortJob(seedingHandle.Value);
			stateLogger.Format("AbortSeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 180).Add("Aborting job due to {0}", new object[1] { reason });
			ULS.SendTraceTag(2398080u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Seeding is aborted for cluster {0}: {1} -> {2}. Reason:", new object[4]
			{
				cluster.ClusterName,
				key,
				value.SeedingState.SeedingTarget,
				reason
			}));
			return true;
		}
		catch (StaleServiceReferenceException)
		{
			stateLogger.Format("AbortSeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 193).Add("Stale service when trying to abort seeding from {0}", new object[1] { key });
			return true;
		}
		catch (ThreadAbortException)
		{
			return false;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			stateLogger.Format("AbortSeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 207).Add("Failed to abort seeding of {0} from {1} due to {2}. Will retry later.", new object[3]
			{
				value.SeedingState.SeedingTarget,
				source,
				ex4.Message
			});
			ULS.SendTraceTag(2398082u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE(string.Format(CultureInfo.InvariantCulture, "Error aborting seed from {0}. Handle={1}. Will retry later.", new object[2] { key, seedingHandle.Value }), ex4));
			return false;
		}
	}

	private void ProcessTargets(Cluster cluster, ILogMessageBuilder stateLogger)
	{
		foreach (KeyValuePair<string, IndexingState> target in targets)
		{
			string seedingSource = target.Value.SeedingState.SeedingSource;
			ClusterMemberInfo val = LookupFileTransferClusterId(cluster, seedingSource);
			if (val == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Restarting seed of {0} with non-existing seeding source {1}.", new object[2] { target, seedingSource });
				stateLogger.Add(text, "ProcessTargets", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 243);
				ULS.SendTraceTag(2398083u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, text);
				RestartSeed(target);
			}
			else
			{
				if (sources.ContainsKey(val.Name) && cluster.MemberInfos.ContainsKey(target.Key) && !(sources[val.Name].SeedingState.SeedingTarget != cluster.MemberInfos[target.Key].FileTransferClusterId))
				{
					continue;
				}
				if (targetsWithoutSources.TryGetValue(target.Key, out var value))
				{
					TimeSpan timeSpan = DateTime.UtcNow - value;
					if (timeSpan > WaitForSeedingEnded)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Seeding never completed on member {0} seeding from source {1}. Have waited {2} minutes, which is more than the maximum of {3} minutes.", target, seedingSource, timeSpan, WaitForSeedingEnded);
						stateLogger.Add(text2, "ProcessTargets", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 267);
						ULS.SendTraceTag(2398084u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, text2);
						RestartSeed(target);
						targetsWithoutSources.Remove(target.Key);
					}
				}
				else
				{
					targetsWithoutSources[target.Key] = DateTime.UtcNow;
				}
			}
		}
	}

	private static void RestartSeed(KeyValuePair<string, IndexingState> target)
	{
		ULS.SendTraceTag(2398085u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Trying to restart seed operation to " + target.Key, new object[0]));
		target.Value.IsInvalid = true;
		target.Value.SeedingState.SeedingSource = null;
	}

	private static void StartSeedingIfNecessary(Cluster cluster, IndexClusterState clusterState, ILogMessageBuilder stateLogger)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ClusterMemberState> item in clusterState)
		{
			if (ShouldSeed(cluster, item.Value.State, item.Key, clusterState))
			{
				string key = item.Key;
				string text = FindSource(item.Key, clusterState, list);
				if (text == null)
				{
					stateLogger.Format("StartSeedingIfNecessary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 303).Add("Not starting seeding on {0} with state {1} as no acceptable seed source could be found", new object[2] { key, item.Value });
					continue;
				}
				stateLogger.Format("StartSeedingIfNecessary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 309).Add("Member {0} with state {1} started seeding from {2} with state {3}", new object[4]
				{
					key,
					item.Value,
					text,
					clusterState[text].State
				});
				StartSeeding(cluster, text, key, item.Value.WorstIssueReported, stateLogger);
				list.Add(text);
			}
		}
	}

	private static bool CompatibleSourceAndTarget(IndexingState source, IndexingState target)
	{
		if (source == target || source.IsInvalid || source.SeedingState.SeedingHandle.HasValue || source.SeedingState.SeedingSource != null)
		{
			return false;
		}
		if (source.IndexSequence != target.IndexSequence)
		{
			return false;
		}
		if (target.IndexVersion == null || source.IndexVersion == null)
		{
			return true;
		}
		return source.IndexVersion.CompareTo(target.IndexVersion) <= 0;
	}

	internal static string FindSource(string target, IndexClusterState clusterState, IList<string> excludedSources)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		IndexingState state = clusterState[target].State;
		GenerationId val = GenerationId.Genesis;
		Version version = null;
		string result = null;
		foreach (KeyValuePair<string, ClusterMemberState> item in clusterState)
		{
			IndexingState state2 = item.Value.State;
			if (excludedSources.Contains(item.Key) || !CompatibleSourceAndTarget(state2, state))
			{
				continue;
			}
			if (GenerationId.op_Implicit(state2.LastGenerationCompleted) > val)
			{
				val = GenerationId.op_Implicit(state2.LastGenerationCompleted);
				version = state2.IndexVersion;
				result = item.Key;
			}
			else if (GenerationId.op_Implicit(state2.LastGenerationCompleted) == val)
			{
				if (version == null)
				{
					version = state2.IndexVersion;
					result = item.Key;
				}
				else if (state2.IndexVersion != null && state2.IndexVersion > version)
				{
					version = state2.IndexVersion;
					result = item.Key;
				}
			}
		}
		return result;
	}

	private static bool ShouldSeed(Cluster cluster, IndexingState memberState, string memberName, IndexClusterState state)
	{
		if (memberState.IsInvalid && IsLeftBehind(cluster, memberName))
		{
			return !AwaitingSeeding(cluster, memberName, state);
		}
		return false;
	}

	private static bool IsLeftBehind(Cluster cluster, string memberName)
	{
		if (cluster.ReplicationStatus == null)
		{
			return false;
		}
		return cluster.ReplicationStatus.PermittedLeaveBehindMembers.Contains(memberName);
	}

	private static bool AwaitingSeeding(Cluster cluster, string memberName, IndexClusterState state)
	{
		if (cluster.MemberInfos.TryGetValue(memberName, out var memberInfo))
		{
			return state.Any((KeyValuePair<string, ClusterMemberState> s) => s.Value.State.SeedingState.SeedingTarget == memberInfo.FileTransferClusterId);
		}
		return false;
	}

	private static void StartSeeding(Cluster cluster, string source, string target, FailureCode reason, ILogMessageBuilder stateLogger)
	{
		if (!cluster.MemberInfos.TryGetValue(target, out var value))
		{
			stateLogger.Format("StartSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 428).Add("Failed to start seeding as there are no member info for target {0}. Will retry later.", new object[1] { target });
			return;
		}
		try
		{
			stateLogger.Format("StartSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 434).Add("Started seeding {0} from {1} due to target having issue {2}.", new object[3] { target, source, reason });
			cluster.Members[source].StartSeeding(value);
			ULS.SendTraceTag(2398089u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Seeding is started for cluster {0}: {1} -> {2}", new object[3] { cluster.ClusterName, source, target }));
		}
		catch (StaleServiceReferenceException)
		{
			if (log.IsVerboseExEnabled())
			{
				stateLogger.Format("StartSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 445).Add("Stale service when trying to start seeding to {0}", new object[1] { target });
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			stateLogger.Format("StartSeeding", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\SeedController.cs", 457).Add("Failed to start seeding of {0} from {1} due to {2}. Will retry later.", new object[3] { target, source, ex4.Message });
			ULS.SendTraceTag(2398091u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE(string.Format(CultureInfo.InvariantCulture, "Error starting seed from {0} to {1}. Will retry later.", new object[2] { source, target }), ex4));
		}
	}
}
