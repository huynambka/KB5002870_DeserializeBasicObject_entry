namespace Microsoft.AnalysisServices;

public sealed class MoveEventArgs : CollectionChangeEventArgs
{
	private int fromIndex = -1;

	private int toIndex = -1;

	public int FromIndex => fromIndex;

	public int ToIndex => toIndex;

	internal MoveEventArgs(object element, int fromIndex, int toIndex)
		: base(element)
	{
		this.fromIndex = fromIndex;
		this.toIndex = toIndex;
	}
}
