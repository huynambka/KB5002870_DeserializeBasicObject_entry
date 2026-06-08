namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_L : ULSEvent
{
	public ULSEvent_L(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0)
	{
		Send((object)ulong0);
	}
}
