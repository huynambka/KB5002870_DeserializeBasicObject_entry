using System;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal class ItemRemovedEventArgs<T> : EventArgs
{
	public T Item { get; private set; }

	public ItemRemovedEventArgs(T item)
	{
		Item = item;
	}
}
