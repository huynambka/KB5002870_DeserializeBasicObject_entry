using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class CountableEntry : IComparable
{
	private int size;

	private int count;

	private SharedItemInternalKey sharedItemInternalKey;

	private ItemType itemType;

	internal int Size => size;

	internal SharedItemInternalKey SharedItemInternalKey => sharedItemInternalKey;

	internal ItemType Type => itemType;

	internal int Count => count;

	private CountableEntry()
	{
	}

	internal CountableEntry(SharedItemInternalKey sharedItemInternalKey, int size, ItemType type, int count)
	{
		this.sharedItemInternalKey = sharedItemInternalKey;
		this.size = size;
		itemType = type;
		this.count = count;
	}

	public int CompareTo(object obj)
	{
		CountableEntry countableEntry = obj as CountableEntry;
		int result = 0;
		if (countableEntry != null && Count > countableEntry.Count)
		{
			result = 1;
		}
		else if (countableEntry != null && Count < countableEntry.Count)
		{
			result = -1;
		}
		else if (countableEntry == null)
		{
			result = 1;
		}
		return result;
	}
}
