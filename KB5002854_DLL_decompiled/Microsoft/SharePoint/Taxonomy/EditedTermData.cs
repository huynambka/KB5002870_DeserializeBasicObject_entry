using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy;

internal class EditedTermData
{
	private const string MajorDelimiter = "|";

	private const string MinorDelimiter = ";";

	private Dictionary<Guid, List<string>> changedLocalCustomPropertyDict;

	private List<int> lcidsForChangedLabels;

	private List<int> lcidsForChangedDescriptions;

	private List<string> changedCustomProperties;

	private static string[] majorDelimiters = new string[1] { "|" };

	private static string[] minorDelimiters = new string[1] { ";" };

	internal int CheckedLcid { get; set; }

	private Dictionary<Guid, List<string>> ChangedLocalCustomPropertyDict
	{
		get
		{
			if (changedLocalCustomPropertyDict == null)
			{
				changedLocalCustomPropertyDict = new Dictionary<Guid, List<string>>();
			}
			return changedLocalCustomPropertyDict;
		}
	}

	internal List<int> LcidsForChangedLabels
	{
		get
		{
			if (lcidsForChangedLabels == null)
			{
				lcidsForChangedLabels = new List<int>();
			}
			return lcidsForChangedLabels;
		}
	}

	internal List<int> LcidsForChangedDescriptions
	{
		get
		{
			if (lcidsForChangedDescriptions == null)
			{
				lcidsForChangedDescriptions = new List<int>();
			}
			return lcidsForChangedDescriptions;
		}
	}

	internal List<string> ChangedCustomProperties
	{
		get
		{
			if (changedCustomProperties == null)
			{
				changedCustomProperties = new List<string>();
			}
			return changedCustomProperties;
		}
	}

	internal EditedTermData()
	{
	}

	internal string Serialize()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Serialize(LcidsForChangedLabels, "L", stringBuilder);
		Serialize(LcidsForChangedDescriptions, "D", stringBuilder);
		Serialize(ChangedCustomProperties, "P", stringBuilder);
		Serialize(ChangedLocalCustomPropertyDict, "LP", stringBuilder);
		return stringBuilder.ToString();
	}

	internal void AddLcidForChanagedLabels(int lcid)
	{
		if (!LcidsForChangedLabels.Contains(lcid))
		{
			LcidsForChangedLabels.Add(lcid);
		}
	}

	internal void AddLcidForChangedDescriptions(int lcid)
	{
		if (!LcidsForChangedDescriptions.Contains(lcid))
		{
			LcidsForChangedDescriptions.Add(lcid);
		}
	}

	internal List<string> GetChangedLocalCustomProperties(Guid termSetid)
	{
		List<string> value = null;
		if (!ChangedLocalCustomPropertyDict.TryGetValue(termSetid, out value))
		{
			value = new List<string>();
			ChangedLocalCustomPropertyDict[termSetid] = value;
		}
		return value;
	}

	private static void Serialize<T>(List<T> list, string listName, StringBuilder builder)
	{
		if (list.Count <= 0)
		{
			return;
		}
		if (builder.Length > 0)
		{
			builder.Append("|");
		}
		builder.Append(listName);
		foreach (T item in list)
		{
			builder.Append(";");
			builder.Append(item);
		}
	}

	private static void Serialize<T>(Dictionary<Guid, List<T>> dictionary, string listName, StringBuilder builder)
	{
		if (dictionary == null || dictionary.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<Guid, List<T>> item in dictionary)
		{
			if (item.Value == null || item.Value.Count == 0)
			{
				continue;
			}
			if (builder.Length > 0)
			{
				builder.Append("|");
			}
			builder.Append(listName);
			builder.Append(";");
			builder.Append(item.Key.ToString());
			foreach (T item2 in item.Value)
			{
				builder.Append(";");
				builder.Append(item2);
			}
		}
	}

	internal static EditedTermData Load(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		EditedTermData editedTermData = new EditedTermData();
		string[] array = data.Split(majorDelimiters, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(minorDelimiters, StringSplitOptions.RemoveEmptyEntries);
			if (array3.Length <= 1)
			{
				continue;
			}
			if (array3[0].Equals("L", StringComparison.OrdinalIgnoreCase))
			{
				LoadIntList(editedTermData.LcidsForChangedLabels, array3);
			}
			else if (array3[0].Equals("D", StringComparison.OrdinalIgnoreCase))
			{
				LoadIntList(editedTermData.LcidsForChangedDescriptions, array3);
			}
			else if (array3[0].Equals("P", StringComparison.OrdinalIgnoreCase))
			{
				LoadStringList(editedTermData.ChangedCustomProperties, array3);
			}
			else if (array3[0].Equals("LP", StringComparison.OrdinalIgnoreCase) && array3.Length > 1)
			{
				if (Guid.TryParse(array3[1], out var result))
				{
					LoadStringList(editedTermData.GetChangedLocalCustomProperties(result), array3, 2);
				}
			}
			else
			{
				ULS.SendTraceTag(1880408u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Found invalid data in the change log data {0}", data);
			}
		}
		return editedTermData;
	}

	private static void LoadIntList(List<int> listToLoad, string[] data)
	{
		for (int i = 1; i < data.Length; i = checked(i + 1))
		{
			if (int.TryParse(data[i], out var result) && !listToLoad.Contains(result))
			{
				listToLoad.Add(result);
			}
		}
	}

	private static void LoadStringList(List<string> listToLoad, string[] data)
	{
		LoadStringList(listToLoad, data, 1);
	}

	private static void LoadStringList(List<string> listToLoad, string[] data, int startIndex)
	{
		for (int i = startIndex; i < data.Length; i = checked(i + 1))
		{
			if (!listToLoad.Contains(data[i]))
			{
				listToLoad.Add(data[i]);
			}
		}
	}
}
