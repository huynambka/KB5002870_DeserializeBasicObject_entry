using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AbsBlobStore;

public class DiagnosticDumpTable : ITable
{
	public class RowObject
	{
		private readonly object _obj;

		public object Obj => _obj;

		public bool DisplayLabel { get; set; }

		public RowObject(object obj)
		{
			_obj = obj;
		}
	}

	private readonly string[] _columns;

	private readonly IEnumerable<object[]> _rows;

	private readonly List<object[]> _rowsInternal;

	public int ColumnCount => _columns.Length;

	public string[] Columns => _columns;

	public IEnumerable<object[]> Rows => _rows;

	public DiagnosticDumpTable(params string[] columns)
	{
		_columns = columns;
		_rowsInternal = new List<object[]>();
		_rows = _rowsInternal;
	}

	public DiagnosticDumpTable(string[] columns, params object[][] rows)
	{
		_columns = columns;
		_rows = rows;
	}

	public DiagnosticDumpTable(string[] columns, IEnumerable<object[]> rows)
	{
		_columns = columns;
		_rows = rows;
	}

	public DiagnosticDumpTable(params object[][] rows)
	{
		_columns = new string[2] { "", "" };
		_rows = rows;
	}

	public DiagnosticDumpTable(IEnumerable<object[]> rows)
	{
		_columns = new string[2] { "", "" };
		_rows = rows;
	}

	public void AddRow(params object[] row)
	{
		if (row.Length != _columns.Length)
		{
			throw new ArgumentException("Count of values must be same as column count");
		}
		if (row.Any((object obj) => obj == this))
		{
			throw new ArgumentException("Value contains circular reference");
		}
		_rowsInternal.Add(row);
	}

	public void Write(TextWriter writer)
	{
		ObjectFormatter.Table table = new ObjectFormatter.Table(this, new ObjectFormatter.Settings
		{
			VerticalTableSeperators = false
		});
		int num = 0;
		string line;
		while ((line = table.GetLine(num)) != null)
		{
			writer.WriteLine(line);
			num = checked(num + 1);
		}
	}
}
