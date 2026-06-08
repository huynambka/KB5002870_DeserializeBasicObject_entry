namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_LLLLLL : ULSEvent
{
	public ULSEvent_LLLLLL(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0, ulong ulong1, ulong ulong2, ulong ulong3, ulong ulong4, ulong ulong5)
	{
		Send((object)ulong0, (object)ulong1, (object)ulong2, (object)ulong3, (object)ulong4, (object)ulong5);
	}
}
