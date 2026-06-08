using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class CandidateEntry : IGraphEdge
{
	private RelationshipCandidate _candidate;

	private CandidateState _state;

	private int _position;

	public RelationshipCandidate Candidate => _candidate;

	public ColumnHelperObject FromColumn => _candidate.FromColumn;

	public TableHelperObject FromTable => FromColumn.Table;

	public ColumnHelperObject ToColumn => _candidate.ToColumn;

	public TableHelperObject ToTable => ToColumn.Table;

	public double LocalScore => _candidate.LocalScore;

	public bool IsDataContainmentSufficient => _candidate.IsDataContainmentSufficient;

	public bool IsDeclared => _candidate.IsDeclared;

	public bool IsValid
	{
		get
		{
			if (State != CandidateState.Pruned)
			{
				return State != CandidateState.VerifiedFalse;
			}
			return false;
		}
	}

	public CandidateState State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	public int Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public CandidateEntry(RelationshipCandidate candidate)
	{
		if (candidate == null)
		{
			throw new ArgumentNullException("candidate");
		}
		_candidate = candidate;
		_state = CandidateState.ToBeVerified;
	}
}
