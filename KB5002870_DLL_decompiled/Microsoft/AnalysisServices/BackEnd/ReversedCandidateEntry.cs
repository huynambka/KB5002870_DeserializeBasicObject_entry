using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class ReversedCandidateEntry : IGraphEdge
{
	private CandidateEntry entry;

	public CandidateEntry Entry => entry;

	public TableHelperObject FromTable => entry.ToTable;

	public ColumnHelperObject FromColumn => entry.ToColumn;

	public TableHelperObject ToTable => entry.FromTable;

	public ColumnHelperObject ToColumn => entry.FromColumn;

	public bool IsDataContainmentSufficient => entry.IsDataContainmentSufficient;

	public double LocalScore => entry.LocalScore - 0.2;

	public CandidateState State
	{
		get
		{
			return entry.State;
		}
		set
		{
			entry.State = value;
		}
	}

	public bool IsValid => entry.IsValid;

	public bool IsDeclared => entry.IsDeclared;

	public ReversedCandidateEntry(CandidateEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		this.entry = entry;
	}
}
