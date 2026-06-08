using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cobalt;

public class Histogram : IDiagnosticDumpable
{
	private readonly DiagnosticDumpTable _table;

	public FormattedString DiagnosticDumpName => "Histogram";

	public Histogram(string column1, string column2, Tuple<ulong, ulong>[] histogram, IEnumerable<ulong> counts, Func<ulong, object> formatUnit = null)
	{
		formatUnit = formatUnit ?? ((Func<ulong, object>)(Func<ulong, string>)((ulong x) => x.ToString()));
		_table = new DiagnosticDumpTable(column1, column2);
		checked
		{
			foreach (ulong count in counts)
			{
				int num = 0;
				for (int num2 = 0; num2 < histogram.Length; num2++)
				{
					if (count > histogram[num2].Item1)
					{
						num = num2;
					}
				}
				histogram[num] = new Tuple<ulong, ulong>(histogram[num].Item1, histogram[num].Item2 + 1);
			}
			foreach (Tuple<ulong, ulong> tuple in histogram)
			{
				if (tuple.Item2 != 0)
				{
					_table.AddRow(formatUnit(tuple.Item1).ToString(), tuple.Item2.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
	}

	public static Histogram CreateLogHistogram(string column1, string column2, IEnumerable<ulong> counts, Func<ulong, object> formatUnit = null)
	{
		Tuple<ulong, ulong>[] array = new Tuple<ulong, ulong>[32];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = new Tuple<ulong, ulong>((ulong)(1L << i), 0uL);
		}
		return new Histogram(column1, column2, array, counts, formatUnit);
	}

	public object ToDiagnosticDump()
	{
		return _table;
	}
}
