namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_siiiiiiiiiiiiiiisiiii : ULSEvent
{
	public ULSEvent_siiiiiiiiiiiiiiisiiii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, int int1, int int2, int int3, int int4, int int5, int int6, int int7, int int8, int int9, int int10, int int11, int int12, int int13, int int14, int int15, string string16, int int17, int int18, int int19, int int20)
	{
		Send((object)string0, (object)int1, (object)int2, (object)int3, (object)int4, (object)int5, (object)int6, (object)int7, (object)int8, (object)int9, (object)int10, (object)int11, (object)int12, (object)int13, (object)int14, (object)int15, (object)string16, (object)int17, (object)int18, (object)int19, (object)int20);
	}
}
