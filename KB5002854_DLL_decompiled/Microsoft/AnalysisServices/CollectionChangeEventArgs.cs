using System;

namespace Microsoft.AnalysisServices;

public abstract class CollectionChangeEventArgs : EventArgs
{
	private object element;

	public object Element => element;

	internal CollectionChangeEventArgs(object element)
	{
		this.element = element;
	}
}
