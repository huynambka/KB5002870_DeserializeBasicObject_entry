namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_LL : ULSEvent
{
	public ULSEvent_LL(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0, ulong ulong1)
	{
		Send((object)ulong0, (object)ulong1);
	}
}
