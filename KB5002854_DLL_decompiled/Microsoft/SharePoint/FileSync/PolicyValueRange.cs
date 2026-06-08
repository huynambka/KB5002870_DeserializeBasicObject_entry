namespace Microsoft.SharePoint.FileSync;

internal class PolicyValueRange
{
	public int StartValue { get; set; }

	public int EndValue { get; set; }

	public PolicyValueRange()
	{
	}

	public PolicyValueRange(int start, int end)
	{
		StartValue = start;
		EndValue = end;
	}
}
