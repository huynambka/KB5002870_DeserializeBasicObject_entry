namespace Microsoft.AnalysisServices;

public sealed class RemoveEventArgs : CollectionChangeEventArgs
{
	private int index = -1;

	public int Index => index;

	internal RemoveEventArgs(object element, int index)
		: base(element)
	{
		this.index = index;
	}
}
