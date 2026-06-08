namespace Microsoft.Office.Web.Common;

internal class CapacityEntry
{
	public int PercentFull;

	public string Message;

	public CapacityEntry(int percentFull, string message)
	{
		PercentFull = percentFull;
		Message = message;
	}
}
