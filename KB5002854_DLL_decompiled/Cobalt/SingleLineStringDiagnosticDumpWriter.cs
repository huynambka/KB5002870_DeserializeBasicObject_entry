using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Cobalt;

public class SingleLineStringDiagnosticDumpWriter : DiagnosticDumpWriter
{
	private readonly List<Tuple<object, object>> _objects = new List<Tuple<object, object>>();

	public override string ToString()
	{
		return string.Join(",", _objects.Select((Tuple<object, object> o) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
		{
			o.Item1,
			ObjectToString(o.Item2)
		})));
	}

	public override void WriteObject(object name, object obj)
	{
		_objects.Add(new Tuple<object, object>(name, obj));
	}

	private static string ObjectToString(object obj)
	{
		if (obj is DiagnosticDumpTable table)
		{
			return TableToString(table);
		}
		if (obj is IEnumerable source && !(obj is string))
		{
			return string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join(",", source.Cast<object>().Select(ObjectToString)) });
		}
		return obj.ToString();
	}

	private static string TableToString(DiagnosticDumpTable table)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		bool flag2 = table.ColumnCount > 2;
		stringBuilder.Append("[");
		foreach (object[] row in table.Rows)
		{
			if (!flag)
			{
				stringBuilder.Append(", ");
			}
			if (flag2)
			{
				stringBuilder.AppendFormat("({0})", string.Join(",", row));
			}
			else
			{
				stringBuilder.Append(string.Join("=", row));
			}
			flag = false;
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
