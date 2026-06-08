using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

internal sealed class ClusterMemberState
{
	internal IndexingState State { get; private set; }

	internal bool IsSeeding
	{
		get
		{
			if (State.SeedingState != null)
			{
				return State.SeedingState.SeedingSource != null;
			}
			return false;
		}
	}

	internal bool IsInvalid => State.IsInvalid;

	internal bool IsEmpty => State.LastGenerationCompleted < 0;

	internal long LastGenerationCompleted => State.LastGenerationCompleted;

	internal string Primary => State.Primary;

	internal FailureCode WorstIssueReported => (FailureCode)(((object)State.Reason) ?? ((object)new FailureCode((Severity)255)));

	internal ClusterMemberState(IndexingState state)
	{
		State = Verify.NotNull<IndexingState>(state);
	}
}
