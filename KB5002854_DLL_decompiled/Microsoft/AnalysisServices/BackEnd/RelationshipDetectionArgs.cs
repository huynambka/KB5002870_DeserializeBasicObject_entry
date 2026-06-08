using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipDetectionArgs
{
	private const int DefaultMaxGraphs = 1;

	private const double DefaultMaxScoreGap = 0.1;

	private int _maxGraphs;

	private double _maxScoreGap;

	private bool _cancelPending;

	private List<RelationshipCandidate> _fixedCandidates;

	public bool CancelPending => _cancelPending;

	public RelationshipDetectionFlavor RelationshipDetectionFlavor { get; set; }

	public CrossFilterDirection CrossFilterDirection { get; set; }

	public double CandidateLocalScoreThreshold { get; set; }

	public int MaxGraphs
	{
		get
		{
			return _maxGraphs;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maxGraphs = value;
		}
	}

	public double MaxScoreGap
	{
		get
		{
			return _maxScoreGap;
		}
		set
		{
			if (value < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_maxScoreGap = value;
		}
	}

	internal List<RelationshipCandidate> FixedCandidates => _fixedCandidates;

	public RelationshipDetectionArgs()
	{
		_maxGraphs = 1;
		_maxScoreGap = 0.1;
		_fixedCandidates = new List<RelationshipCandidate>();
	}

	public void Cancel()
	{
		_cancelPending = true;
	}
}
