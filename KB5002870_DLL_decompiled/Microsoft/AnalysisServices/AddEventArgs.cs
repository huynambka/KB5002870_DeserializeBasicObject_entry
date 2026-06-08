namespace Microsoft.AnalysisServices;

public sealed class AddEventArgs : CollectionChangeEventArgs
{
	private int index = -1;

	public int Index => index;

	internal AddEventArgs(object element, int index)
		: base(element)
	{
		this.index = index;
	}
}
