using System;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataFactorPolicy : IDataFactorPolicy
{
	private bool _trustBigNumberCandidates;

	private long _bigNumberThreshold;

	private double _scoreBias;

	internal bool TrustBigNumberCandidates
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

	internal long BigNumberThreshold
	{
		get
		{
			return _bigNumberThreshold;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_bigNumberThreshold = value;
		}
	}

	internal double ScoreBias
	{
		get
		{
			return _scoreBias;
		}
		set
		{
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_scoreBias = value;
		}
	}

	internal DataFactorPolicy()
	{
		_bigNumberThreshold = long.MaxValue;
	}

	public bool IsDataContainmentSufficient(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (fromColumn == null)
		{
			throw new ArgumentNullException("fromColumn");
		}
		if (toColumn == null)
		{
			throw new ArgumentNullException("toColumn");
		}
		if ((fromColumn.DataTypeClass == DataTypeClass.String && toColumn.DataTypeClass == DataTypeClass.String) || (fromColumn.DataTypeClass == DataTypeClass.DateTime && toColumn.DataTypeClass == DataTypeClass.DateTime))
		{
			return true;
		}
		if (fromColumn.DataTypeClass == DataTypeClass.Integer && toColumn.DataTypeClass == DataTypeClass.Integer)
		{
			long andSetMinLongValue = GetAndSetMinLongValue(fromColumn);
			long andSetMinLongValue2 = GetAndSetMinLongValue(toColumn);
			if (andSetMinLongValue > _bigNumberThreshold)
			{
				return andSetMinLongValue2 > _bigNumberThreshold;
			}
			return false;
		}
		return false;
	}

	public double AdjustScore(double rawScore)
	{
		double d = ScoreBias + (1.0 - ScoreBias) * Util.ClampBetween0And1(rawScore);
		return Util.ClampBetween0And1(d);
	}

	private static long GetAndSetMinLongValue(ColumnHelperObject columnHelper)
	{
		long? minLongValue = columnHelper.MinLongValue;
		if (minLongValue.HasValue)
		{
			return minLongValue.Value;
		}
		object minValue = DataModelingUtil.GetMinValue(columnHelper.Column);
		long num = 0L;
		if (minValue != null && !(minValue is DBNull))
		{
			try
			{
				num = Convert.ToInt64(minValue, CultureInfo.InvariantCulture);
			}
			catch
			{
				num = 0L;
			}
		}
		columnHelper.MinLongValue = num;
		return num;
	}
}
