namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_xxx : ULSEvent
{
	public ULSEvent_xxx(uint value)
		: base(value)
	{
	}

	public void Send(int int0, int int1, int int2)
	{
		Send((object)int0, (object)int1, (object)int2);
	}
}
