using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public static class ObjectComparingUtil
{
	public static StringComparer IdComparer => StringComparer.Ordinal;

	public static StringComparer NameComparer => StringComparer.InvariantCultureIgnoreCase;

	public static StringComparison ComparisonType => StringComparison.InvariantCultureIgnoreCase;

	public static bool IdsEqual(string id1, string id2)
	{
		return IdComparer.Equals(id1, id2);
	}

	public static bool NamesEqual(string name1, string name2)
	{
		return NameComparer.Equals(name1, name2);
	}

	public static string GenerateUniqueName(string initialName, IEnumerable<string> existingNames, int startSuffixIndex, Type type)
	{
		string text = initialName;
		int num = startSuffixIndex;
		if (type == typeof(DataModelingTable))
		{
			type = typeof(Dimension);
		}
		else if (type == typeof(DataModelingColumn))
		{
			type = typeof(DimensionAttribute);
		}
		else if (type == typeof(DataModelingDataSource))
		{
			type = typeof(DataSource);
		}
		if (type != null)
		{
			text = Utils.GetSyntacticallyValidName(text, type, (ModelType)1, 1103);
		}
		string text2 = text;
		while (existingNames.Contains(text2, NameComparer))
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, " {0}", num);
			text2 = text + text3;
			if (text2.Length > 100)
			{
				text2 = text.Substring(0, 100 - text3.Length) + text3;
			}
			num++;
		}
		return text2;
	}

	public static string GenerateUniqueName(string initialName, IEnumerable<string> existingNames, int startSuffixIndex)
	{
		return GenerateUniqueName(initialName, existingNames, startSuffixIndex, null);
	}
}
