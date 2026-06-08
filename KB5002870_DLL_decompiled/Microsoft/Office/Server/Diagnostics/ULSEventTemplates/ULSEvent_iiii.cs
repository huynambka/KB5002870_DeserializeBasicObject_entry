namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_iiii : ULSEvent
{
	public ULSEvent_iiii(uint value)
		: base(value)
	{
	}

	public void Send(int int0, int int1, int int2, int int3)
	{
		Send((object)int0, (object)int1, (object)int2, (object)int3);
	}
}
