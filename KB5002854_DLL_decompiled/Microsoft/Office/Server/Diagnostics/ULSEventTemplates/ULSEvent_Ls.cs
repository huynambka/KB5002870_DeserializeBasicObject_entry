namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_Ls : ULSEvent
{
	public ULSEvent_Ls(uint value)
		: base(value)
	{
	}

	public void Send(ulong ulong0, string string1)
	{
		Send((object)ulong0, (object)string1);
	}
}
