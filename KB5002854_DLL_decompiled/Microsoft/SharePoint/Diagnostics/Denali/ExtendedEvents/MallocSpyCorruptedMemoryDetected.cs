namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MallocSpyCorruptedMemoryDetected : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlos.malloc_spy_corrupted_memory_detected";

	public override void SetData(int id, string value)
	{
	}
}
