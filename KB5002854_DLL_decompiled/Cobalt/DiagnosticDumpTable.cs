using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Cobalt;

public class DiagnosticDumpTable : ITable
{
	private string[] _columns;

	private readonly IEnumerable<object[]> _rows;

	private readonly List<object[]> _rowsInternal;

	public int ColumnCount => _columns.Length;

	public string[] Columns => _columns;

	public IEnumerable<object[]> Rows => _rows;

	public DiagnosticDumpTable()
	{
		_columns = new string[0];
		_rowsInternal = new List<object[]>();
		_rows = _rowsInternal;
	}

	public DiagnosticDumpTable(IDictionary dictionary)
		: this()
	{
		foreach (KeyValuePair<object, object> item in dictionary.Keys.Cast<object>().Zip(dictionary.Values.Cast<object>(), (object k, object v) => new KeyValuePair<object, object>(k, v)))
		{
			AddRow(item.Key, item.Value);
		}
	}

	public DiagnosticDumpTable(params string[] columns)
	{
		if (columns.Length == 0)
		{
			throw new ArgumentException("Must have at least one column");
		}
		_columns = columns;
		_rowsInternal = new List<object[]>();
		_rows = _rowsInternal;
	}

	public DiagnosticDumpTable(TableColumns columns, IEnumerable<TableRow> rows)
	{
		if (columns.ColumnColunt == 0)
		{
			throw new ArgumentException("Must have at least one column");
		}
		if (rows.Any((TableRow r) => r.ColumnColunt != columns.ColumnColunt))
		{
			throw new ArgumentException("All rows do not match specified column count");
		}
		_columns = columns.HeaderNames;
		_rows = rows.Select((TableRow r) => r.RowObjects);
	}

	public DiagnosticDumpTable(TableColumns columns, params TableRow[] rows)
		: this(columns, (IEnumerable<TableRow>)rows)
	{
	}

	public DiagnosticDumpTable(params TableRow[] rows)
	{
		TableRow tableRow = rows.FirstOrDefault();
		if (tableRow != null)
		{
			if (tableRow.ColumnColunt == 0)
			{
				throw new ArgumentException("First row must have at least one column");
			}
			_columns = new string[tableRow.ColumnColunt];
			for (int i = 0; i < _columns.Length; i = checked(i + 1))
			{
				_columns[i] = "";
			}
		}
		else
		{
			_columns = new string[0];
		}
		if (rows.Any((TableRow r) => r.ColumnColunt != _columns.Length))
		{
			throw new ArgumentException("All rows do not match specified column count");
		}
		_rows = rows.Select((TableRow r) => r.RowObjects);
	}

	public void AddRow(params object[] row)
	{
		if (_rows == null)
		{
			throw new InvalidOperationException();
		}
		if (_columns.Length == 0)
		{
			if (row.Length == 0)
			{
				throw new ArgumentException("Must have at least one column", "row");
			}
			_columns = new string[row.Length];
			for (int i = 0; i < _columns.Length; i = checked(i + 1))
			{
				_columns[i] = "";
			}
		}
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

	public void AddRow(string column1, Func<object> funcGetObject)
	{
		try
		{
			AddRow(column1, funcGetObject());
		}
		catch (Exception arg)
		{
			AddRow(column1, $"{arg}");
		}
	}

	public void AddRows<T>(IEnumerable<T> values) where T : IDiagnosticDumpable
	{
		foreach (T value in values)
		{
			AddRow(value.DiagnosticDumpName, value);
		}
	}

	public void AddRow(MemberInfo member, object obj)
	{
		switch (member.MemberType)
		{
		case MemberTypes.Field:
		{
			object value2 = ((FieldInfo)member).GetValue(obj);
			AddRow(member.Name, value2);
			break;
		}
		case MemberTypes.Property:
		{
			object value = ((PropertyInfo)member).GetValue(obj, null);
			AddRow(member.Name, value);
			break;
		}
		}
	}

	public override string ToString()
	{
		MultiLineStringDiagnosticDumpWriter multiLineStringDiagnosticDumpWriter = new MultiLineStringDiagnosticDumpWriter();
		multiLineStringDiagnosticDumpWriter.WriteObject("Table", this);
		return multiLineStringDiagnosticDumpWriter.ToString();
	}
}
