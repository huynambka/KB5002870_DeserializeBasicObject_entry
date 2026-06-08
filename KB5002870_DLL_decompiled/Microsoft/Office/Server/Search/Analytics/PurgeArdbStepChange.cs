namespace Microsoft.Office.Server.Search.Analytics;

internal struct PurgeArdbStepChange
{
	internal PurgeArdbStep Previous;

	internal PurgeArdbStep Next;

	public PurgeArdbStepChange(PurgeArdbStep previous, PurgeArdbStep next)
	{
		Previous = previous;
		Next = next;
	}
}
