namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_LLLs : ULSEvent
{
	public ULSEvent_LLLs(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0, ulong ulong1, ulong ulong2, string string3)
	{
		Send((object)ulong0, (object)ulong1, (object)ulong2, (object)string3);
	}
}
