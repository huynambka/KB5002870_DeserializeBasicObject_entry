using System;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

[DebuggerDisplay("FromColumn={FromColumn.Name}, ToColumn={ToColumn.Name}, LocalScore={LocalScore}, FromTable={FromColumn.Table.Name}, ToTable={ToColumn.Table.Name}")]
internal class RelationshipCandidate : RelationshipDetectionHelperObject
{
	private ColumnHelperObject _fromColumn;

	private ColumnHelperObject _toColumn;

	private double _localScore;

	private LocalFeatures _features;

	private bool _isDeclared;

	private bool _isDataContainmentSufficient;

	internal ColumnHelperObject FromColumn => _fromColumn;

	internal ColumnHelperObject ToColumn => _toColumn;

	internal double LocalScore
	{
		get
		{
			return _localScore;
		}
		set
		{
			_localScore = value;
		}
	}

	internal LocalFeatures Features
	{
		get
		{
			return _features;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_features = value;
		}
	}

	internal bool IsDeclared
	{
		get
		{
			return _isDeclared;
		}
		set
		{
			_isDeclared = value;
		}
	}

	internal bool IsDataContainmentSufficient
	{
		get
		{
			return _isDataContainmentSufficient;
		}
		set
		{
			_isDataContainmentSufficient = value;
		}
	}

	internal RelationshipCandidate(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (fromColumn == null)
		{
			throw new ArgumentNullException("fromColumn");
		}
		if (toColumn == null)
		{
			throw new ArgumentNullException("toColumn");
		}
		_fromColumn = fromColumn;
		_toColumn = toColumn;
	}
}
