using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class DictionaryFieldValueWriter : IFieldValueWriter
{
	public IDictionary<object, IDictionary<string, object>> Values { get; private set; }

	public DictionaryFieldValueWriter()
	{
		Values = new Dictionary<object, IDictionary<string, object>>();
	}

	public void WriteFieldValue(Guid recordKey, string fieldKey, object value, bool isListValue)
	{
		if (!Values.TryGetValue(recordKey, out var value2))
		{
			value2 = (Values[recordKey] = new Dictionary<string, object>());
		}
		if (isListValue)
		{
			object value3;
			IList<object> list = (IList<object>)(value2.TryGetValue(fieldKey, out value3) ? ((IList<object>)value3) : (value2[fieldKey] = new List<object>()));
			list.Add(value);
		}
		else
		{
			value2[fieldKey] = value;
		}
	}
}
