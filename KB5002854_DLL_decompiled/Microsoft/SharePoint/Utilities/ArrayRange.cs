namespace Microsoft.SharePoint.Utilities;

internal class ArrayRange
{
	private int _start;

	private int _end;

	public int Start => _start;

	public int End => _end;

	public ArrayRange(int startIndex, int endIndex)
	{
		_start = startIndex;
		_end = endIndex;
	}

	public ArrayRange CreateRange(bool isLessThan, int newHealthScore, int oldHealthScore)
	{
		if (isLessThan)
		{
			return new ArrayRange(oldHealthScore + 1, newHealthScore);
		}
		return new ArrayRange(newHealthScore + 1, oldHealthScore);
	}
}
