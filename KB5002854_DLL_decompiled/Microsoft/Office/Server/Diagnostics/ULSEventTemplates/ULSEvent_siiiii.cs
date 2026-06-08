namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_siiiii : ULSEvent
{
	public ULSEvent_siiiii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, int int2, int int3, int int4, int int5)
	{
		Send((object)string0, (object)int1, (object)int2, (object)int3, (object)int4, (object)int5);
	}
}
