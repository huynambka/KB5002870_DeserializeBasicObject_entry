using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Utilities;

internal class StringDeduplicator
{
	private Dictionary<string, string> table;

	private int maxTableSize;

	private int nextFlushOffset;

	public int MaxTableSize => maxTableSize;

	public int Count => table.Count;

	public StringDeduplicator(int maxTableSize, int initialCapacity)
	{
		if (maxTableSize < 0)
		{
			throw new ArgumentOutOfRangeException("maxTableSize");
		}
		table = new Dictionary<string, string>(initialCapacity, StringComparer.Ordinal);
		this.maxTableSize = maxTableSize;
	}

	public StringDeduplicator()
		: this(1000000, 1000)
	{
	}

	public bool Contains(string str)
	{
		return table.ContainsKey(str);
	}

	public string GetString(string str)
	{
		if (str == null)
		{
			return null;
		}
		if (table.TryGetValue(str, out var value))
		{
			return value;
		}
		if (maxTableSize >= 0 && table.Count > maxTableSize)
		{
			ULS.SendTraceTag(2154828u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "StringMerger: Flushing table because it has exceeded the maximum size of {0}", maxTableSize);
			if (maxTableSize < 4)
			{
				table.Clear();
			}
			else
			{
				int num = table.Count / 4;
				checked
				{
					if (nextFlushOffset + num > table.Count)
					{
						nextFlushOffset = 0;
					}
					List<string> list = new List<string>(num);
					Dictionary<string, string>.Enumerator enumerator = table.GetEnumerator();
					int num2 = 0;
					while (enumerator.MoveNext())
					{
						if (num2 >= nextFlushOffset)
						{
							list.Add(enumerator.Current.Key);
							if (list.Count >= num)
							{
								break;
							}
						}
						num2++;
					}
					nextFlushOffset += list.Count;
					for (int i = 0; i < list.Count; i++)
					{
						table.Remove(list[i]);
					}
				}
			}
		}
		table.Add(str, str);
		return str;
	}
}
