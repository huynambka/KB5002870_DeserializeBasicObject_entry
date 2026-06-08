using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class CsvRowEntry
{
	public string[] CsvRow;

	public Dictionary<string, int> FilteredFields;

	public string this[int index]
	{
		get
		{
			if (CsvRow == null || index < 0 || index >= CsvRow.Length)
			{
				return null;
			}
			return CsvRow[index];
		}
	}

	public string this[string field]
	{
		get
		{
			if (field == null || FilteredFields == null || !FilteredFields.ContainsKey(field))
			{
				return null;
			}
			return CsvRow[FilteredFields[field]];
		}
	}

	public string PrintRow()
	{
		if (CsvRow != null && CsvRow.Length != 0)
		{
			return string.Join(",", CsvRow);
		}
		return null;
	}

	public string PrintFilteredFields()
	{
		if (FilteredFields == null || FilteredFields.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, int> filteredField in FilteredFields)
		{
			stringBuilder.Append($"[{filteredField.Key},{filteredField.Value}]");
		}
		return stringBuilder.ToString();
	}
}
