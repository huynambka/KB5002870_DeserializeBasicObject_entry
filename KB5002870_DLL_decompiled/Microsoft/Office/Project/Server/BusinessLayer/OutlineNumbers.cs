using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OutlineNumbers
{
	public static Dictionary<Guid, string> CreateOutlineNumbers(IOutlineNumbering tasks, int index)
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>(tasks.Count);
		if (tasks.Count <= index)
		{
			return dictionary;
		}
		dictionary[tasks.Parent(index)] = string.Empty;
		dictionary[tasks.Current(index)] = string.Empty;
		OutlineNumbering outlineNumbering = new OutlineNumbering(tasks.Parent(index));
		for (int i = index; i < tasks.Count; i++)
		{
			if (tasks.Current(i) == tasks.Parent(i))
			{
				dictionary[tasks.Current(i)] = string.Empty;
			}
			outlineNumbering.Add(tasks.Current(i), tasks.Parent(i));
		}
		for (int j = index + 1; j < tasks.Count; j++)
		{
			if (!dictionary.ContainsKey(tasks.Parent(j)) || string.IsNullOrEmpty(dictionary[tasks.Parent(j)]))
			{
				dictionary[tasks.Current(j)] = outlineNumbering.GetCurrent(tasks.Current(j)).ToString();
			}
			else
			{
				dictionary[tasks.Current(j)] = dictionary[tasks.Parent(j)] + "." + outlineNumbering.GetCurrent(tasks.Current(j));
			}
		}
		if (tasks.Count > 1)
		{
			dictionary[tasks.Current(index)] = "0";
		}
		return dictionary;
	}
}
