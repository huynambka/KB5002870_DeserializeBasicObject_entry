namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sx : ULSEvent
{
	public ULSEvent_sx(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1)
	{
		Send((object)string0, (object)int1);
	}
}
