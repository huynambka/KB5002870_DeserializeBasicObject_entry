using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionOptions
{
	private bool _allowBooleanColumn;

	private bool _dataTypeMustBeTheSame;

	private List<string> _columnNameBlacklist;

	private bool _trustBigNumberCandidates;

	private long _bigNumberThreshold;

	private double _scoreBiasWhenDataContainmentIsSufficient;

	private double _minNameSimilarityForIntegerColumn;

	private double _fromColumnNameToColumnNameWeightForIntegerColumn;

	private double _fromColumnNameToTableNameWeightForIntegerColumn;

	private double _fromColumnNameToCombinedNameWeightForIntegerColumn;

	private double _mutualContainmentWeightForIntegerColumn;

	private double _keyKeyJoinWeightForIntegerColumn;

	private double _fromColumnNameToColumnNameWeightForStringColumn;

	private double _fromColumnNameToTableNameWeightForStringColumn;

	private double _fromColumnNameToCombinedNameWeightForStringColumn;

	private double _mutualContainmentWeightForStringColumn;

	private double _keyKeyJoinWeightForStringColumn;

	private bool _enableSampleProbingVerificationForIntegerColumn;

	private bool _enableMinHashVerificationForIntegerColumn;

	private bool _enableFullJoinVerificationForIntegerColumn;

	private int _numOfProbesForIntegerColumn;

	private int _numOfSignaturesForIntegerColumn;

	private bool _enableSampleProbingVerificationForStringColumn;

	private bool _enableMinHashVerificationForStringColumn;

	private bool _enableFullJoinVerificationForStringColumn;

	private int _numOfProbesForStringColumn;

	private int _numOfSignaturesForStringColumn;

	private long[] _stepsForIntegerColumnApproximateRelationship;

	private double[] _ratiosForIntegerColumnApproximateRelationship;

	private long[] _stepsForStringColumnApproximateRelationship;

	private double[] _ratiosForStringColumnApproximateRelationship;

	public bool AllowBooleanColumn
	{
		get
		{
			return _allowBooleanColumn;
		}
		set
		{
			_allowBooleanColumn = value;
		}
	}

	public bool DataTypeMustBeTheSame
	{
		get
		{
			return _dataTypeMustBeTheSame;
		}
		set
		{
			_dataTypeMustBeTheSame = value;
		}
	}

	public List<string> ColumnNameBlacklist => _columnNameBlacklist;

	public bool TrustBigNumberCandidates
	{
		get
		{
			return _trustBigNumberCandidates;
		}
		set
		{
			_trustBigNumberCandidates = value;
		}
	}

	public long BigNumberThreshold
	{
		get
		{
			return _bigNumberThreshold;
		}
		set
		{
			_bigNumberThreshold = value;
		}
	}

	public double ScoreBiasWhenDataContainmentIsSufficient
	{
		get
		{
			return _scoreBiasWhenDataContainmentIsSufficient;
		}
		set
		{
			_scoreBiasWhenDataContainmentIsSufficient = value;
		}
	}

	public double MinNameSimilarityForIntegerColumn
	{
		get
		{
			return _minNameSimilarityForIntegerColumn;
		}
		set
		{
			_minNameSimilarityForIntegerColumn = value;
		}
	}

	public double FromColumnNameToColumnNameWeightForIntegerColumn
	{
		get
		{
			return _fromColumnNameToColumnNameWeightForIntegerColumn;
		}
		set
		{
			_fromColumnNameToColumnNameWeightForIntegerColumn = value;
		}
	}

	public double FromColumnNameToTableNameWeightForIntegerColumn
	{
		get
		{
			return _fromColumnNameToTableNameWeightForIntegerColumn;
		}
		set
		{
			_fromColumnNameToTableNameWeightForIntegerColumn = value;
		}
	}

	public double FromColumnNameToCombinedNameWeightForIntegerColumn
	{
		get
		{
			return _fromColumnNameToCombinedNameWeightForIntegerColumn;
		}
		set
		{
			_fromColumnNameToCombinedNameWeightForIntegerColumn = value;
		}
	}

	public double MutualContainmentWeightForIntegerColumn
	{
		get
		{
			return _mutualContainmentWeightForIntegerColumn;
		}
		set
		{
			_mutualContainmentWeightForIntegerColumn = value;
		}
	}

	public double KeyKeyJoinWeightForIntegerColumn
	{
		get
		{
			return _keyKeyJoinWeightForIntegerColumn;
		}
		set
		{
			_keyKeyJoinWeightForIntegerColumn = value;
		}
	}

	public double FromColumnNameToColumnNameWeightForStringColumn
	{
		get
		{
			return _fromColumnNameToColumnNameWeightForStringColumn;
		}
		set
		{
			_fromColumnNameToColumnNameWeightForStringColumn = value;
		}
	}

	public double FromColumnNameToTableNameWeightForStringColumn
	{
		get
		{
			return _fromColumnNameToTableNameWeightForStringColumn;
		}
		set
		{
			_fromColumnNameToTableNameWeightForStringColumn = value;
		}
	}

	public double FromColumnNameToCombinedNameWeightForStringColumn
	{
		get
		{
			return _fromColumnNameToCombinedNameWeightForStringColumn;
		}
		set
		{
			_fromColumnNameToCombinedNameWeightForStringColumn = value;
		}
	}

	public double MutualContainmentWeightForStringColumn
	{
		get
		{
			return _mutualContainmentWeightForStringColumn;
		}
		set
		{
			_mutualContainmentWeightForStringColumn = value;
		}
	}

	public double KeyKeyJoinWeightForStringColumn
	{
		get
		{
			return _keyKeyJoinWeightForStringColumn;
		}
		set
		{
			_keyKeyJoinWeightForStringColumn = value;
		}
	}

	public bool EnableSampleProbingVerificationForIntegerColumn
	{
		get
		{
			return _enableSampleProbingVerificationForIntegerColumn;
		}
		set
		{
			_enableSampleProbingVerificationForIntegerColumn = value;
		}
	}

	public bool EnableMinHashVerificationForIntegerColumn
	{
		get
		{
			return _enableMinHashVerificationForIntegerColumn;
		}
		set
		{
			_enableMinHashVerificationForIntegerColumn = value;
		}
	}

	public bool EnableFullJoinVerificationForIntegerColumn
	{
		get
		{
			return _enableFullJoinVerificationForIntegerColumn;
		}
		set
		{
			_enableFullJoinVerificationForIntegerColumn = value;
		}
	}

	public bool EnableSampleProbingVerificationForStringColumn
	{
		get
		{
			return _enableSampleProbingVerificationForStringColumn;
		}
		set
		{
			_enableSampleProbingVerificationForStringColumn = value;
		}
	}

	public bool EnableMinHashVerificationForStringColumn
	{
		get
		{
			return _enableMinHashVerificationForStringColumn;
		}
		set
		{
			_enableMinHashVerificationForStringColumn = value;
		}
	}

	public bool EnableFullJoinVerificationForStringColumn
	{
		get
		{
			return _enableFullJoinVerificationForStringColumn;
		}
		set
		{
			_enableFullJoinVerificationForStringColumn = value;
		}
	}

	public int NumOfProbesForIntegerColumn
	{
		get
		{
			return _numOfProbesForIntegerColumn;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numOfProbesForIntegerColumn = value;
		}
	}

	public int NumOfSignaturesForIntegerColumn
	{
		get
		{
			return _numOfSignaturesForIntegerColumn;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numOfSignaturesForIntegerColumn = value;
		}
	}

	public int NumOfProbesForStringColumn
	{
		get
		{
			return _numOfProbesForStringColumn;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numOfProbesForStringColumn = value;
		}
	}

	public int NumOfSignaturesForStringColumn
	{
		get
		{
			return _numOfSignaturesForStringColumn;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numOfSignaturesForStringColumn = value;
		}
	}

	public long[] StepsForIntegerColumnApproximateRelationship
	{
		get
		{
			return _stepsForIntegerColumnApproximateRelationship;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_stepsForIntegerColumnApproximateRelationship = value;
		}
	}

	public double[] RatiosForIntegerColumnApproximateRelationship
	{
		get
		{
			return _ratiosForIntegerColumnApproximateRelationship;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_ratiosForIntegerColumnApproximateRelationship = value;
		}
	}

	public long[] StepsForStringColumnApproximateRelationship
	{
		get
		{
			return _stepsForStringColumnApproximateRelationship;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_stepsForStringColumnApproximateRelationship = value;
		}
	}

	public double[] RatiosForStringColumnApproximateRelationship
	{
		get
		{
			return _ratiosForStringColumnApproximateRelationship;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_ratiosForStringColumnApproximateRelationship = value;
		}
	}

	public RelationshipDetectionOptions()
	{
		_allowBooleanColumn = false;
		_dataTypeMustBeTheSame = false;
		_columnNameBlacklist = new List<string>(DefaultOptionsConstants.DefaultColumnNameBlacklist);
		_trustBigNumberCandidates = true;
		_bigNumberThreshold = 100000000L;
		_scoreBiasWhenDataContainmentIsSufficient = 0.3;
		_minNameSimilarityForIntegerColumn = 0.7;
		_fromColumnNameToColumnNameWeightForIntegerColumn = 0.35;
		_fromColumnNameToTableNameWeightForIntegerColumn = 0.35;
		_fromColumnNameToCombinedNameWeightForIntegerColumn = 0.1;
		_mutualContainmentWeightForIntegerColumn = 0.2;
		_keyKeyJoinWeightForIntegerColumn = -0.2;
		_fromColumnNameToColumnNameWeightForStringColumn = 0.35;
		_fromColumnNameToTableNameWeightForStringColumn = 0.35;
		_fromColumnNameToCombinedNameWeightForStringColumn = 0.1;
		_mutualContainmentWeightForStringColumn = 0.2;
		_keyKeyJoinWeightForStringColumn = -0.2;
		_enableSampleProbingVerificationForIntegerColumn = true;
		_enableMinHashVerificationForIntegerColumn = false;
		_enableFullJoinVerificationForIntegerColumn = true;
		_enableSampleProbingVerificationForStringColumn = true;
		_enableMinHashVerificationForStringColumn = false;
		_enableFullJoinVerificationForStringColumn = true;
		_numOfProbesForIntegerColumn = 10;
		_numOfProbesForStringColumn = 10;
		_numOfSignaturesForIntegerColumn = 100;
		_numOfSignaturesForStringColumn = 100;
		_stepsForIntegerColumnApproximateRelationship = DefaultOptionsConstants.DefaultStepsForApproximateRelationship;
		_ratiosForIntegerColumnApproximateRelationship = DefaultOptionsConstants.DefaultRatiosForApproximateRelationship;
		_stepsForStringColumnApproximateRelationship = DefaultOptionsConstants.DefaultStepsForApproximateRelationship;
		_ratiosForStringColumnApproximateRelationship = DefaultOptionsConstants.DefaultRatiosForApproximateRelationship;
	}
}
