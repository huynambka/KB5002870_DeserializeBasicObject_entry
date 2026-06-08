namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_siiiiiiii : ULSEvent
{
	public ULSEvent_siiiiiiii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, int int2, int int3, int int4, int int5, int int6, int int7, int int8)
	{
		Send((object)string0, (object)int1, (object)int2, (object)int3, (object)int4, (object)int5, (object)int6, (object)int7, (object)int8);
	}
}
