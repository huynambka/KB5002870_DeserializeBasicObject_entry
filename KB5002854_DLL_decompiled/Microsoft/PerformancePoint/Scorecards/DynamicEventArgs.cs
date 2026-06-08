using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public class DynamicEventArgs<T> : EventArgs
{
	private int itemIndex;

	private T item;

	public T Item => item;

	public int ItemIndex => itemIndex;

	public DynamicEventArgs()
		: this(int.MinValue, default(T))
	{
	}

	public DynamicEventArgs(T item)
		: this(int.MinValue, item)
	{
	}

	public DynamicEventArgs(int itemIndex, T item)
	{
		this.item = item;
		this.itemIndex = itemIndex;
	}

	public static implicit operator string(DynamicEventArgs<T> obj)
	{
		return obj.ToString();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}, {1}", new object[2]
		{
			itemIndex,
			item.ToString()
		});
	}
}
