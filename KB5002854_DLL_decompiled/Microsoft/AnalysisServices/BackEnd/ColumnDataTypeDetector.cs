using System;
using System.Data.OleDb;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ColumnDataTypeDetector
{
	private static readonly OleDbType[] supportedDataTypes = new OleDbType[6]
	{
		OleDbType.Boolean,
		OleDbType.BigInt,
		OleDbType.Double,
		OleDbType.Currency,
		OleDbType.Date,
		OleDbType.WChar
	};

	private DataTypeStatistics[] dataTypeStatistics;

	private bool useExcelDataTypes;

	public ColumnDataTypeDetector(int columnCount, bool useExcelDataTypes)
	{
		dataTypeStatistics = new DataTypeStatistics[columnCount];
		for (int i = 0; i < columnCount; i++)
		{
			dataTypeStatistics[i] = new DataTypeStatistics();
		}
		this.useExcelDataTypes = useExcelDataTypes;
	}

	public void AddStringSamples(object[][] data)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		for (int i = 0; i < data.Length; i++)
		{
			for (int j = 0; j < data[0].Length; j++)
			{
				DetectDataTypeFromString(dataTypeStatistics[j], data[i][j], useExcelDataTypes);
			}
		}
	}

	public void AddExcelDataSamples(Array data)
	{
		if (data == null || data.GetLength(0) == 0 || data.GetLength(1) == 0)
		{
			return;
		}
		for (int i = 0; i < data.GetLength(0); i++)
		{
			for (int j = 0; j < data.GetLength(1); j++)
			{
				DetectDataTypeFromString(dataTypeStatistics[j], data.GetValue(i + 1, j + 1), useExcelDataType: true);
			}
		}
	}

	public OleDbType[] GetColumnDataTypes()
	{
		OleDbType[] array = new OleDbType[dataTypeStatistics.Length];
		for (int i = 0; i < dataTypeStatistics.Length; i++)
		{
			array[i] = dataTypeStatistics[i].GetDataType();
		}
		return array;
	}

	public OleDbType[] GetSuggestedColumnDataTypes()
	{
		OleDbType[] array = new OleDbType[dataTypeStatistics.Length];
		for (int i = 0; i < dataTypeStatistics.Length; i++)
		{
			array[i] = dataTypeStatistics[i].GetSuggestedDataType();
		}
		return array;
	}

	public static void DetectDataTypeFromString(DataTypeStatistics dataTypeStats, object value, bool useExcelDataType)
	{
		if (useExcelDataType)
		{
			if (value == null)
			{
				return;
			}
			dataTypeStats.AddSampleCount();
			if (value.GetType() == typeof(Currency) || value.GetType() == typeof(decimal))
			{
				dataTypeStats.AddStatistics(OleDbType.Currency);
			}
			else if (value.GetType() == typeof(double))
			{
				string s = Convert.ToString(value, CultureInfo.CurrentCulture);
				if (long.TryParse(s, NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var _))
				{
					dataTypeStats.AddStatistics(OleDbType.BigInt);
				}
				dataTypeStats.AddStatistics(OleDbType.Currency);
				dataTypeStats.AddStatistics(OleDbType.Double);
			}
			else if (value.GetType() == typeof(DateTime))
			{
				dataTypeStats.AddStatistics(OleDbType.Date);
			}
			else if (value.GetType() == typeof(bool))
			{
				dataTypeStats.AddStatistics(OleDbType.Boolean);
			}
			else
			{
				dataTypeStats.AddStatistics(OleDbType.WChar);
			}
		}
		else if (value != null && !string.IsNullOrEmpty(value.ToString().Trim()))
		{
			dataTypeStats.AddSampleCount();
			if (DateTime.TryParse(value.ToString(), CultureInfo.CurrentCulture, DateTimeStyles.None, out var result2))
			{
				dataTypeStats.AddDateStatisticsStrict();
			}
			DateTimeFormatInfo dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
			string[] allDateTimePatterns = dateTimeFormat.GetAllDateTimePatterns();
			if (DateTime.TryParseExact(value.ToString(), allDateTimePatterns, CultureInfo.CurrentCulture, DateTimeStyles.None, out result2))
			{
				dataTypeStats.AddStatistics(OleDbType.Date);
			}
			if (long.TryParse(value.ToString(), NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var _))
			{
				dataTypeStats.AddStatistics(OleDbType.BigInt);
			}
			if (double.TryParse(value.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var _))
			{
				dataTypeStats.AddStatistics(OleDbType.Double);
			}
			if (decimal.TryParse(value.ToString(), NumberStyles.Currency, CultureInfo.CurrentCulture, out var _))
			{
				dataTypeStats.AddStatistics(OleDbType.Currency);
			}
			dataTypeStats.AddStatistics(OleDbType.WChar);
		}
	}

	public static bool IsTypeTextType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.BSTR:
		case OleDbType.Char:
		case OleDbType.WChar:
		case OleDbType.VarChar:
		case OleDbType.LongVarChar:
		case OleDbType.VarWChar:
		case OleDbType.LongVarWChar:
			return true;
		default:
			return false;
		}
	}

	public static OleDbType[] GetSupportedDataTypes()
	{
		return (OleDbType[])supportedDataTypes.Clone();
	}
}
