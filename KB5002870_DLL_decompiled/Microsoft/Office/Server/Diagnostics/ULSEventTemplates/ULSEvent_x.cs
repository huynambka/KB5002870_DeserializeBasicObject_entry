namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_x : ULSEvent
{
	public ULSEvent_x(uint value)
		: base(value)
	{
	}

	public void Send(int int0)
	{
		Send((object)int0);
	}
}
