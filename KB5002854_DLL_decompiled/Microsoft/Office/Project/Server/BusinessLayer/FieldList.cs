using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class FieldList : Dictionary<string, bool>
{
	public FieldList(string[] fields)
	{
		foreach (string key in fields)
		{
			Add(key, value: true);
		}
	}

	public bool ContainsField(string fieldName)
	{
		return ContainsKey(fieldName);
	}
}
