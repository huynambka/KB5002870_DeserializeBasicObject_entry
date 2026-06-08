using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class FieldCache
{
	private object[] values;

	private string[] guidKeys;

	private string[] internalKeys;

	private string[] displayKeys;

	private int memorySize;

	public int EstimatedMemorySize => memorySize;

	public object this[object key]
	{
		get
		{
			TryGetValue(key.ToString(), out var value);
			return value;
		}
	}

	public FieldCache(int capacity)
	{
		values = new object[capacity];
		guidKeys = new string[capacity];
		internalKeys = new string[capacity];
		displayKeys = new string[capacity];
		memorySize = checked(capacity * 4 * IntPtr.Size + CachedObjectUtils.EstimateSize(memorySize));
	}

	public void SetValue(string guidKey, string internalKey, string displayKey, object value)
	{
		checked
		{
			for (int i = 0; i < guidKeys.Length; i++)
			{
				if (guidKeys[i] == null || guidKeys[i].Equals(guidKey))
				{
					if (guidKeys[i] == null)
					{
						guidKeys[i] = guidKey;
						internalKeys[i] = internalKey;
						displayKeys[i] = displayKey;
					}
					else
					{
						memorySize -= CachedObjectUtils.EstimateSize(values[i]);
					}
					values[i] = value;
					memorySize += CachedObjectUtils.EstimateSize(value);
					break;
				}
			}
		}
	}

	public bool ContainsKey(object key)
	{
		key = key.ToString();
		for (int i = 0; i < guidKeys.Length; i = checked(i + 1))
		{
			if (guidKeys[i] != null && (key.Equals(guidKeys[i]) || key.Equals(internalKeys[i]) || key.Equals(displayKeys[i])))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetValue(object key, out object value)
	{
		key = key.ToString();
		value = null;
		checked
		{
			for (int i = 0; i < guidKeys.Length; i++)
			{
				if (guidKeys[i] == null || (!guidKeys[i].Equals(key) && !displayKeys[i].Equals(key) && !internalKeys[i].Equals(key)))
				{
					continue;
				}
				value = values[i];
				if (displayKeys[i].Equals(key))
				{
					for (int j = i; j < guidKeys.Length; j++)
					{
						if (internalKeys[j].Equals(key))
						{
							value = values[j];
							break;
						}
					}
				}
				return true;
			}
			return false;
		}
	}
}
