using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TreePath : ITreePath
{
	public const int MaxLength = 3;

	public static readonly TreePath Empty = default(TreePath);

	private readonly object[] items;

	public int Length
	{
		get
		{
			if (items == null)
			{
				return 0;
			}
			return items.Length;
		}
	}

	public object this[int index] => items[index];

	public TreePath(params object[] items)
	{
		if (items.Length > 3)
		{
			throw new ArgumentException(null, "items");
		}
		this.items = items;
	}

	public TreePath Append(object item)
	{
		int length = Length;
		if (length >= 3)
		{
			throw new InvalidOperationException();
		}
		object[] array = new object[checked(length + 1)];
		if (length > 0)
		{
			Array.Copy(items, array, length);
		}
		array[length] = item;
		return new TreePath(array);
	}

	ITreePath ITreePath.Append(object item)
	{
		return Append(item);
	}
}
