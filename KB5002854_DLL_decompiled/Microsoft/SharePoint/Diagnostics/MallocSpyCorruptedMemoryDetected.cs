namespace Microsoft.SharePoint.Diagnostics;

internal sealed class MallocSpyCorruptedMemoryDetected : SqlExtendedEvent
{
	public override string EventName => "sqlos.malloc_spy_corrupted_memory_detected";

	public override void SetData(int id, string value)
	{
	}
}
