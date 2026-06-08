using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class GuidArray
{
	private readonly Guid[] items;

	internal int Length => items.Length;

	internal Guid this[int i]
	{
		get
		{
			return items[i];
		}
		set
		{
			items[i] = value;
		}
	}

	internal Guid[] Items => items;

	internal GuidArray(int length)
	{
		if (length < 0)
		{
			throw new ArgumentException("Length must be nonnegative.", "length");
		}
		items = new Guid[length];
	}

	internal void CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	internal string ToCommaDelimitedString()
	{
		if (items.Length != 0)
		{
			return PSDBUtility.GuidArrayToCommaDelimitedString(items);
		}
		return string.Empty;
	}

	public override string ToString()
	{
		return "Count = " + items.Length;
	}
}
