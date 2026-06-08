using System;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class PageCache : IDisposable
{
	private long firstRow;

	private Array[] values;

	public long FirstRow => firstRow;

	public PageCache(long firstRow, Array[] values)
	{
		this.firstRow = firstRow;
		this.values = values;
	}

	internal object GetValue(int colIndex, long rowIndex)
	{
		rowIndex -= firstRow;
		if (colIndex < values.Length && rowIndex < values[colIndex].Length)
		{
			return values[colIndex].GetValue(rowIndex);
		}
		return null;
	}

	internal bool SetValue(int colIndex, long rowIndex, object value, Type type)
	{
		if (values.GetLength(0) < colIndex)
		{
			return false;
		}
		if (values[colIndex].GetLongLength(0) < rowIndex)
		{
			return false;
		}
		values[colIndex].SetValue(Convert.ChangeType(value, type, CultureInfo.InvariantCulture), rowIndex);
		return true;
	}

	internal int GetLength()
	{
		return values[0].GetLength(0);
	}

	public void Dispose()
	{
		if (values != null)
		{
			Array[] array = values;
			foreach (Array array2 in array)
			{
				Array.Clear(array2, 0, array2.Length);
			}
		}
	}
}
