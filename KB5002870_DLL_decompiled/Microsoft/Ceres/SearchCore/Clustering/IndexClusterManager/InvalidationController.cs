using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class InvalidationController
{
	private static readonly LogContext log = new LogContext(typeof(InvalidationController));

	private readonly ILogFront searchLog;

	private readonly IDefaultClusteringPolicyConfig config;

	internal InvalidationController(IDefaultClusteringPolicyConfig config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.config = config;
		searchLog = new UlsLogFactory((IClock)null).CreateLogger((LogCategory)0, (string)null);
	}

	internal void InvalidateBadMemberIfOtherSeedingSourceExist(Cluster cluster, IndexClusterState state, ILogMessageBuilder stateLogger)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Severity invalidateMembersMoreCriticalThan = config.InvalidateMembersMoreCriticalThan;
		searchLog.TraceTag(8197968u, "InvalidateBadMemberIfOtherSeedingSourceExist", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\InvalidationController.cs", 36).Edge().High("Invalidate threshold: More critical than '{0}'", new object[1] { invalidateMembersMoreCriticalThan });
		Verify.NotNull<Cluster>(cluster);
		string worstInvalidationCandidate = Verify.NotNull<IndexClusterState>(state).GetWorstInvalidationCandidate();
		if (worstInvalidationCandidate == null)
		{
			return;
		}
		if (state.Without(worstInvalidationCandidate).SeedingSourceAvailable())
		{
			FailureCode worstIssueReported = state[worstInvalidationCandidate].WorstIssueReported;
			if (worstIssueReported.MoreCriticalThan(invalidateMembersMoreCriticalThan))
			{
				stateLogger.Format("InvalidateBadMemberIfOtherSeedingSourceExist", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\InvalidationController.cs", 47).Add("Invalidig worst member {0}, due to states: {1}", new object[2]
				{
					worstInvalidationCandidate,
					GetMemberStatesToLog(state)
				});
				InvalidateMember(worstInvalidationCandidate, cluster.Members[worstInvalidationCandidate], worstIssueReported);
				state[worstInvalidationCandidate].State.IsInvalid = true;
			}
			else
			{
				stateLogger.Format("InvalidateBadMemberIfOtherSeedingSourceExist", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\InvalidationController.cs", 57).Add("Member {0} with worst issue {1} not critical enough to invalidate node. Requires more critical than {2}.", new object[3]
				{
					worstInvalidationCandidate,
					state[worstInvalidationCandidate].WorstIssueReported,
					invalidateMembersMoreCriticalThan
				});
			}
		}
		else
		{
			stateLogger.Format("InvalidateBadMemberIfOtherSeedingSourceExist", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\InvalidationController.cs", 66).Add("No other seeding source available. Not invalidating member {0} with issue {1}", new object[2]
			{
				worstInvalidationCandidate,
				state[worstInvalidationCandidate].WorstIssueReported
			});
		}
	}

	internal static void InvalidateMember(string memberName, IClusterMember member, FailureCode issue)
	{
		//IL_008a: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Verify.NotNull<string>(memberName);
		Verify.NotNull<FailureCode>(issue);
		try
		{
			Verify.NotNull<IClusterMember>(member).MemberInvalidatedWithReason(new FailureCode(issue.Code, string.Format(CultureInfo.InvariantCulture, "Invalidating {0} with worst issue seen: {1}", new object[2] { memberName, issue }), issue.MySeverity));
		}
		catch (StaleServiceReferenceException)
		{
			if (log.IsVerboseExEnabled())
			{
				ULS.SendTraceTag(5769226u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Stale service when attempting invalidation of {0}", new object[1] { memberName }));
			}
		}
		catch (ServiceInvocationException ex2)
		{
			ServiceInvocationException ex3 = ex2;
			ULS.SendTraceTag(5769227u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Exception when setting invalidation of " + memberName, (Exception)(object)ex3));
		}
	}

	private static string GetMemberStatesToLog(IndexClusterState state)
	{
		List<string> values = state.Select((KeyValuePair<string, ClusterMemberState> v) => GetMemberStatesToLog(v.Key, v.Value)).ToList();
		return string.Format(CultureInfo.InvariantCulture, "TopologyCount:{0} KnownCount:{1} ReplicationState:({2}) Member states:{3}", state.HeardOfMemberCount, state.Count, state.ReplicationState, string.Join(", ", values));
	}

	private static string GetMemberStatesToLog(string member, ClusterMemberState state)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(member).Append('(');
		if (state.IsInvalid)
		{
			stringBuilder.Append("Invalid,");
		}
		if (state.IsSeeding)
		{
			stringBuilder.Append("Seeding,");
		}
		if (state.Primary != null)
		{
			stringBuilder.AppendFormat("Primary:{0},", state.Primary);
		}
		stringBuilder.AppendFormat("LastGenerationCompleted:{0},", state.LastGenerationCompleted);
		stringBuilder.AppendFormat("Issue:{0}", state.WorstIssueReported);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
