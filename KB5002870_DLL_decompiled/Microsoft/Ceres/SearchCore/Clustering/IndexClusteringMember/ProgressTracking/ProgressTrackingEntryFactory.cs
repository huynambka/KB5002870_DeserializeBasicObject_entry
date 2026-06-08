using System;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Services.Journal;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;

internal sealed class ProgressTrackingEntryFactory : IFactory<IJournalEntry>
{
	public Type Type => typeof(ProgressTrackingEntry);

	public IJournalEntry Produce()
	{
		return (IJournalEntry)(object)new ProgressTrackingEntry();
	}
}
