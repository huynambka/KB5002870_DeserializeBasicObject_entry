using System;
using System.Collections.Generic;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataTypeStatistics
{
	private const double MajorityPercentage = 0.95;

	private Dictionary<OleDbType, long> statistics;

	private long totalSampleCount;

	private long dateCountStrict;

	internal DataTypeStatistics()
	{
		OleDbType[] supportedDataTypes = ColumnDataTypeDetector.GetSupportedDataTypes();
		statistics = new Dictionary<OleDbType, long>(supportedDataTypes.Length);
		OleDbType[] array = supportedDataTypes;
		foreach (OleDbType key in array)
		{
			statistics.Add(key, 0L);
		}
		totalSampleCount = 0L;
		dateCountStrict = 0L;
	}

	internal void AddDateStatisticsStrict()
	{
		dateCountStrict++;
	}

	internal void AddSampleCount()
	{
		totalSampleCount++;
	}

	internal void AddStatistics(OleDbType dataType)
	{
		if (dataType != OleDbType.Empty)
		{
			statistics[dataType]++;
		}
	}

	internal OleDbType GetDataType()
	{
		return GetDataTypeInternal(1.0);
	}

	internal OleDbType GetSuggestedDataType()
	{
		return GetDataTypeInternal(0.95);
	}

	private OleDbType GetDataTypeInternal(double percentage)
	{
		if (totalSampleCount == 0)
		{
			return OleDbType.Empty;
		}
		int num = (int)Math.Round((double)totalSampleCount * percentage);
		if (statistics[OleDbType.Boolean] >= num)
		{
			return OleDbType.Boolean;
		}
		if (dateCountStrict >= num && statistics[OleDbType.Date] >= num)
		{
			return OleDbType.Date;
		}
		if (statistics[OleDbType.BigInt] >= num)
		{
			return OleDbType.BigInt;
		}
		if (statistics[OleDbType.Date] >= num)
		{
			return OleDbType.Date;
		}
		if (statistics[OleDbType.Double] >= num)
		{
			return OleDbType.Double;
		}
		if (statistics[OleDbType.Currency] >= num)
		{
			return OleDbType.Currency;
		}
		return OleDbType.WChar;
	}
}
