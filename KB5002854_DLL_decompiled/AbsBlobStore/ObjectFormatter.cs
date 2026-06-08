using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AbsBlobStore;

public abstract class ObjectFormatter
{
	public class SimpleString : ObjectFormatter
	{
		private readonly string _str;

		public override int Width => _str.Length;

		public SimpleString(string str)
		{
			_str = str;
		}

		public override string GetLine(int iLine)
		{
			if (iLine == 0)
			{
				return _str;
			}
			return null;
		}
	}

	public class SimpleStrings : ObjectFormatter
	{
		private readonly int _width;

		private readonly string[] _strings;

		public override int Width => _width;

		public SimpleStrings(string[] strings)
		{
			_strings = strings;
			_width = ((strings.Length > 0) ? strings.Max((string str) => str.Length) : 0);
		}

		public override string GetLine(int iLine)
		{
			if (iLine < _strings.Length)
			{
				return _strings[iLine];
			}
			return null;
		}
	}

	public class List : ObjectFormatter
	{
		private readonly SimpleStrings _simpleStrings;

		public override int Width => _simpleStrings.Width;

		public List(IEnumerable enumerable, Settings settings)
		{
			List<string> list = new List<string>();
			IEnumerable<object> source = enumerable.Cast<object>();
			Func<object, ObjectFormatter> selector = (object x) => Get(x, null, settings);
			foreach (ObjectFormatter item in source.Select(selector))
			{
				int num = 0;
				string line;
				while ((line = item.GetLine(num)) != null)
				{
					list.Add(line);
					num = checked(num + 1);
				}
				if (num > 1)
				{
					list.Add("");
				}
			}
			_simpleStrings = new SimpleStrings(list.ToArray());
		}

		public override string GetLine(int iLine)
		{
			return _simpleStrings.GetLine(iLine);
		}
	}

	public class Table : ObjectFormatter
	{
		private readonly ITable _table;

		private readonly List<string> _tableStrings;

		private readonly int _width;

		public override int Width => _width;

		private string[] Columns => _table.Columns;

		public Table(ITable table, Settings settings)
		{
			_table = table;
			IEnumerable<object[]> rows = table.Rows;
			Func<object[], ObjectFormatter[]> selector = (object[] row) => row.Select((object x) => Get(x, null, settings)).ToArray();
			ObjectFormatter[][] array = rows.Select(selector).ToArray();
			_tableStrings = new List<string>();
			string text;
			string value;
			string value2;
			if (settings.VerticalTableSeperators)
			{
				text = " | ";
				value = " | ";
				value2 = " + ";
			}
			else
			{
				text = "   ";
				value = "   ";
				value2 = "   ";
			}
			int[] array2 = new int[Columns.Length];
			checked
			{
				for (int num = 0; num < Columns.Length; num++)
				{
					array2[num] = Columns[num].Length;
					ObjectFormatter[][] array3 = array;
					foreach (ObjectFormatter[] array4 in array3)
					{
						array2[num] = Math.Max(array2[num], array4[num].Width);
					}
				}
				_width = array2.Aggregate(0, (int acc, int width) => acc + width) + (array2.Length - 1) * text.Length;
				string[] array5 = array2.Select((int width) => string.Format(CultureInfo.InvariantCulture, "{{0,-{0}}}", new object[1] { width })).ToArray();
				StringBuilder stringBuilder = new StringBuilder(_width);
				bool flag = false;
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int num3 = 0; num3 < Columns.Length; num3++)
				{
					if (num3 > 0)
					{
						stringBuilder2.Append(value);
						stringBuilder.Append(value2);
					}
					stringBuilder2.AppendFormat(array5[num3], Columns[num3]);
					stringBuilder.Append(new string('-', array2[num3]));
					if (!flag && Columns[num3].Length > 0)
					{
						flag = true;
					}
				}
				if (flag)
				{
					_tableStrings.Add(stringBuilder2.ToString());
				}
				if (_tableStrings.Count > 0 && settings.HorizontalTableSeperators)
				{
					_tableStrings.Add(stringBuilder.ToString());
				}
				string[] array6 = array2.Select((int width) => string.Format(CultureInfo.InvariantCulture, "{{0,-{0}}}", new object[1] { width })).ToArray();
				ObjectFormatter[][] array7 = array;
				foreach (ObjectFormatter[] array8 in array7)
				{
					int num5 = 0;
					bool flag2;
					do
					{
						flag2 = false;
						StringBuilder stringBuilder3 = new StringBuilder();
						for (int num6 = 0; num6 < array8.Length; num6++)
						{
							if (num6 > 0)
							{
								stringBuilder3.Append(text);
							}
							string line = array8[num6].GetLine(num5);
							if (line != null)
							{
								stringBuilder3.AppendFormat(array6[num6], line);
								flag2 = true;
							}
							else
							{
								stringBuilder3.AppendFormat(array6[num6], "");
							}
						}
						if (flag2)
						{
							_tableStrings.Add(stringBuilder3.ToString());
						}
						num5++;
					}
					while (flag2);
				}
			}
		}

		public override string GetLine(int iLine)
		{
			if (iLine < _tableStrings.Count)
			{
				return _tableStrings[iLine];
			}
			return null;
		}
	}

	public class Labeled : ObjectFormatter
	{
		private readonly ObjectFormatter _objectFormatter;

		private readonly string _label;

		private readonly int _width;

		public override int Width => _width;

		public Labeled(ObjectFormatter objectFormatter, string label, Settings settings)
		{
			_objectFormatter = objectFormatter;
			_label = label;
			_width = Math.Max(label.Length, objectFormatter.Width);
		}

		public override string GetLine(int iLine)
		{
			return iLine switch
			{
				0 => new string('=', Width), 
				1 => _label, 
				2 => new string('-', Width), 
				_ => _objectFormatter.GetLine(checked(iLine - 3)), 
			};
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

	public abstract string GetLine(int iLine);

	public static ObjectFormatter Get(object obj, string label = null, Settings settings = null)
	{
		ObjectFormatter objectFormatter = null;
		if (settings != null && settings.ObjectMapper != null)
		{
			Tuple<object, string> tuple = settings.ObjectMapper(obj);
			obj = tuple.Item1;
			if (label == null)
			{
				label = tuple.Item2;
			}
		}
		objectFormatter = ((obj == null) ? Get("null", null, settings) : ((obj is DiagnosticDumpTable.RowObject) ? Get(((DiagnosticDumpTable.RowObject)obj).Obj, null, settings) : ((obj is ObjectFormatter) ? ((ObjectFormatter)obj) : ((obj is ITable) ? new Table((ITable)obj, settings) : ((!(obj is IEnumerable) || !(obj.GetType() != typeof(string))) ? ((ObjectFormatter)new SimpleString(obj.ToString())) : ((ObjectFormatter)new List((IEnumerable)obj, settings)))))));
		if ((label != null) & (label != ""))
		{
			return new Labeled(objectFormatter, label, settings);
		}
		return objectFormatter;
	}
}
