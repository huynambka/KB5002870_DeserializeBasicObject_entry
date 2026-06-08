using System.Collections.Generic;

namespace Cobalt;

public class Counts<T> : IDiagnosticDumpable
{
	private readonly string _name;

	private readonly Dictionary<T, int> _counts;

	public int Total => _counts.Count;

	public FormattedString DiagnosticDumpName => _name;

	public Counts(string name)
	{
		_name = name;
		_counts = new Dictionary<T, int>();
	}

	public void Increment(T t)
	{
		_counts.TryGetValue(t, out var value);
		_counts[t] = checked(value + 1);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		foreach (KeyValuePair<T, int> count in _counts)
		{
			diagnosticDumpTable.AddRow(count.Key.ToString(), count.Value.ToString());
		}
		return diagnosticDumpTable;
	}
}
