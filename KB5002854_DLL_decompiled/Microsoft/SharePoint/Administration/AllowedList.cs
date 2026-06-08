using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Administration;

public sealed class AllowedList : SPPersistedObject, IEnumerable<string>, IEnumerable
{
	[Persisted]
	private List<string> defaultValue = new List<string>();

	[Persisted]
	private List<string> customValue = new List<string>();

	public AllowedList()
	{
	}

	public AllowedList(string name, List<string> value, SPFarm farm)
		: base(name, farm)
	{
		value?.ForEach(delegate(string item)
		{
			defaultValue.Add((string)item.Trim().Clone());
		});
		base.Update();
	}

	internal void ResetDefaultValue(List<string> value)
	{
		if (value != null && value.Count != 0)
		{
			value.ForEach(delegate(string item)
			{
				defaultValue.Add((string)item.Trim().Clone());
			});
			base.Update();
		}
	}

	public IEnumerator<string> GetEnumerator()
	{
		foreach (string item in defaultValue)
		{
			yield return item;
		}
		foreach (string item2 in customValue)
		{
			yield return item2;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string text = value.Trim();
			if (!Contains(text))
			{
				customValue.Add(text);
				base.Update();
			}
		}
	}

	public void Remove(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string item = value.Trim();
			if (customValue.Remove(item))
			{
				base.Update();
			}
		}
	}

	public bool Contains(string value)
	{
		return this.Any((string x) => x.Equals(value, StringComparison.OrdinalIgnoreCase));
	}
}
