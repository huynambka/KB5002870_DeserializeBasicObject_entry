using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompTupleRecord
{
	private readonly List<string> _rowSelections;

	private readonly List<string> _columnSelections;

	private string _backgroundMeasureName;

	public List<string> RowSelections => _rowSelections;

	public List<string> ColumnSelections => _columnSelections;

	public string BackgroundMeasureName
	{
		get
		{
			return _backgroundMeasureName;
		}
		set
		{
			_backgroundMeasureName = value;
		}
	}

	public DecompTupleRecord()
	{
		_rowSelections = new List<string>();
		_columnSelections = new List<string>();
	}

	public void Validate()
	{
		if (_rowSelections != null && _columnSelections != null)
		{
			_ = _backgroundMeasureName;
		}
	}

	public string GetCacheKeyString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(_backgroundMeasureName))
		{
			stringBuilder.Append("bgMeas:");
			stringBuilder.Append(_backgroundMeasureName);
		}
		stringBuilder.Append(";tuple:");
		for (int i = 0; i < _rowSelections.Count; i++)
		{
			stringBuilder.Append("+");
			stringBuilder.Append(_rowSelections[i]);
		}
		for (int j = 0; j < _columnSelections.Count; j++)
		{
			stringBuilder.Append("+");
			stringBuilder.Append(_columnSelections[j]);
		}
		return stringBuilder.ToString();
	}
}
