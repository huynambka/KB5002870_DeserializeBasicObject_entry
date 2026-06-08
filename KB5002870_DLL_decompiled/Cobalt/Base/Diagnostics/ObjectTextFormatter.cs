using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Cobalt.Base.Diagnostics;

public abstract class ObjectTextFormatter : IEnumerable<string>, IEnumerable
{
	public class StringFormatter : ObjectTextFormatter
	{
		private readonly string _str;

		public override int Width => _str.Length;

		public StringFormatter(string str)
		{
			_str = str;
		}

		public override IEnumerator<string> GetEnumerator()
		{
			yield return _str;
		}
	}

	public class ListFormatter : ObjectTextFormatter
	{
		private readonly int _width;

		private readonly List<string> _strings;

		public override int Width => _width;

		public ListFormatter(IEnumerable enumerable, Settings settings)
		{
			_strings = new List<string>();
			IEnumerable<object> source = enumerable.Cast<object>();
			Func<object, ObjectTextFormatter> selector = (object x) => Get(x, settings);
			foreach (ObjectTextFormatter item in source.Select(selector))
			{
				int num = 0;
				foreach (string item2 in item)
				{
					_strings.Add(item2);
					_width = Math.Max(_width, item2.Length);
					num = checked(num + 1);
				}
				if (num > 1)
				{
					_strings.Add("");
				}
			}
		}

		public override IEnumerator<string> GetEnumerator()
		{
			foreach (string @string in _strings)
			{
				yield return @string;
			}
		}
	}

	public class TableFormatter : ObjectTextFormatter
	{
		private class Row
		{
			public int CountOfColumns => RowValues.Count;

			public List<RowColumnValue> RowValues { get; private set; }

			public Row(object[] objs, Settings settings)
			{
				Func<object, RowColumnValue> selector = (object x) => new RowColumnValue(x, settings);
				RowValues = objs.Select(selector).ToList();
			}

			public int GetColumnWidth(int column)
			{
				return RowValues[column].FormatterForValue.Width;
			}
		}

		private class RowColumnValue
		{
			public ObjectTextFormatter FormatterForValue { get; private set; }

			public RowColumnValue(object obj, Settings settings)
			{
				FormatterForValue = Get(obj, settings);
			}
		}

		private const string ColumnHeaderSpacer = " | ";

		private const string ColumnHeaderSeperatorSpacer = " + ";

		private const string ColumnSpacer = " | ";

		private const string RowStart = "";

		private const string RowEnd = "";

		private readonly ITable _table;

		private readonly List<string> _tableHeaderStrings;

		private readonly List<Row> _rows;

		private readonly int _width;

		private readonly string[] _columnValuesFormat;

		public override int Width => _width;

		public TableFormatter(ITable table, Settings settings)
		{
			_table = table;
			IEnumerable<object[]> rows = table.Rows;
			Func<object[], Row> selector = (object[] x) => new Row(x, settings);
			_rows = rows.Select(selector).ToList();
			CalculateColumnWidths(_rows, _table.Columns, out var columnWidths, out _width);
			_columnValuesFormat = columnWidths.Select((int width) => string.Format(CultureInfo.InvariantCulture, "{{0,-{0}}}", new object[1] { width })).ToArray();
			_tableHeaderStrings = new List<string>();
			string[] array = columnWidths.Select((int width) => string.Format(CultureInfo.InvariantCulture, "{{0,-{0}}}", new object[1] { width })).ToArray();
			StringBuilder stringBuilder = new StringBuilder(Math.Max(0, _width));
			bool flag = false;
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int num = 0; num < _table.Columns.Length; num = checked(num + 1))
			{
				if (num > 0)
				{
					stringBuilder2.Append(" | ");
					stringBuilder.Append(" + ");
				}
				stringBuilder2.AppendFormat(array[num], _table.Columns[num]);
				stringBuilder.Append(new string('-', columnWidths[num]));
				if (!flag && _table.Columns[num].Length > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				_tableHeaderStrings.Add(stringBuilder2.ToString());
			}
			if (_tableHeaderStrings.Count > 0 && settings.HorizontalTableSeperators)
			{
				_tableHeaderStrings.Add(stringBuilder.ToString());
			}
		}

		public override IEnumerator<string> GetEnumerator()
		{
			foreach (string tableHeaderString in _tableHeaderStrings)
			{
				yield return tableHeaderString;
			}
			checked
			{
				foreach (Row row in _rows)
				{
					List<IEnumerator<string>> enumerators = row.RowValues.Select((RowColumnValue x) => x.FormatterForValue.GetEnumerator()).ToList();
					bool allValuesFinished = false;
					while (!allValuesFinished)
					{
						StringBuilder builder = new StringBuilder();
						allValuesFinished = true;
						for (int num = 0; num < row.CountOfColumns; num++)
						{
							if (num > 0)
							{
								builder.Append(" | ");
							}
							if (num == 0)
							{
								builder.Append("");
							}
							if (enumerators[num].MoveNext())
							{
								builder.AppendFormat(_columnValuesFormat[num], enumerators[num].Current);
								allValuesFinished = false;
							}
							else
							{
								builder.AppendFormat(_columnValuesFormat[num], "");
							}
							if (num == row.CountOfColumns - 1)
							{
								builder.Append("");
							}
						}
						if (!allValuesFinished)
						{
							yield return builder.ToString();
						}
					}
				}
			}
		}

		private static void CalculateColumnWidths(List<Row> rows, string[] columns, out int[] columnWidths, out int totalWidth)
		{
			columnWidths = new int[columns.Length];
			checked
			{
				for (int i = 0; i < columns.Length; i++)
				{
					columnWidths[i] = columns[i].Length;
					foreach (Row row in rows)
					{
						columnWidths[i] = Math.Max(columnWidths[i], row.GetColumnWidth(i));
					}
				}
				totalWidth = columnWidths.Aggregate(0, (int acc, int width) => acc + width) + (columnWidths.Length - 1) * " | ".Length + "".Length + "".Length;
			}
		}
	}

	public class Labeled : ObjectTextFormatter
	{
		private readonly ObjectTextFormatter _objectFormatter;

		private readonly string _label;

		private readonly int _width;

		public override int Width => _width;

		public Labeled(ObjectTextFormatter objectFormatter, string label, Settings settings)
		{
			_objectFormatter = objectFormatter;
			_label = label;
			_width = Math.Max(label.Length, objectFormatter.Width);
		}

		public override IEnumerator<string> GetEnumerator()
		{
			yield return new string('=', Width);
			yield return _label;
			yield return new string('-', Width);
			foreach (string item in _objectFormatter)
			{
				yield return item;
			}
		}
	}

	public class Settings
	{
		public Func<object, Tuple<object, string>> ObjectMapper;

		public bool VerticalTableSeperators { get; set; }

		public bool HorizontalTableSeperators { get; set; }

		public Settings()
		{
			VerticalTableSeperators = true;
			HorizontalTableSeperators = true;
		}
	}

	public abstract int Width { get; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (IEnumerator<string> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				stringBuilder.AppendLine(current);
			}
		}
		return stringBuilder.ToString();
	}

	public abstract IEnumerator<string> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public static ObjectTextFormatter Get(object obj, Settings settings = null)
	{
		string text = null;
		ObjectTextFormatter objectTextFormatter = null;
		if (settings != null && settings.ObjectMapper != null)
		{
			Tuple<object, string> tuple = settings.ObjectMapper(obj);
			obj = tuple.Item1;
			if (text == null)
			{
				text = tuple.Item2;
			}
		}
		if (obj == null)
		{
			objectTextFormatter = Get("null", settings);
		}
		else if (obj is IDiagnosticDumpable)
		{
			objectTextFormatter = Get(((IDiagnosticDumpable)obj).ToDiagnosticDump(), settings);
		}
		else if (obj is ObjectTextFormatter)
		{
			objectTextFormatter = (ObjectTextFormatter)obj;
		}
		else if (obj is ITable)
		{
			objectTextFormatter = new TableFormatter((ITable)obj, settings ?? new Settings());
		}
		else if (obj is LabeledObject)
		{
			LabeledObject labeledObject = (LabeledObject)obj;
			objectTextFormatter = ((labeledObject.Label == null) ? Get(labeledObject.Obj, settings) : new Labeled(Get(labeledObject.Obj, settings), labeledObject.Label, settings));
		}
		else if (obj is IEnumerable && obj.GetType() != typeof(string))
		{
			objectTextFormatter = new ListFormatter((IEnumerable)obj, settings);
		}
		else
		{
			if (obj.GetType().IsGenericType && obj.GetType().GetGenericTypeDefinition() == typeof(KeyValuePair<, >))
			{
				PropertyInfo property = obj.GetType().GetProperty("Key", BindingFlags.Instance | BindingFlags.Public);
				PropertyInfo property2 = obj.GetType().GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
				if (property == null || property2 == null)
				{
					throw new ShipAssertFailedException("KeyValuePair must have Key and Value properties");
				}
				object value = property.GetValue(obj);
				object value2 = property2.GetValue(obj);
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				diagnosticDumpTable.AddRow("Key", value);
				diagnosticDumpTable.AddRow("Value", value2);
				return new TableFormatter(diagnosticDumpTable, settings);
			}
			objectTextFormatter = ((!(obj is TimeSpan timeSpan)) ? new StringFormatter(obj.ToString()) : ((!(timeSpan.TotalMilliseconds < 80000.0)) ? new StringFormatter(obj.ToString()) : new StringFormatter(timeSpan.TotalMilliseconds.ToString("N0") + " msec")));
		}
		if (string.IsNullOrEmpty(text))
		{
			return objectTextFormatter;
		}
		return new Labeled(objectTextFormatter, text, settings);
	}
}
