namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssiiiiiiiiiiiiiis : ULSEvent
{
	public ULSEvent_ssiiiiiiiiiiiiiis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, int int2, int int3, int int4, int int5, int int6, int int7, int int8, int int9, int int10, int int11, int int12, int int13, int int14, int int15, string string16)
	{
		Send((object)string0, (object)string1, (object)int2, (object)int3, (object)int4, (object)int5, (object)int6, (object)int7, (object)int8, (object)int9, (object)int10, (object)int11, (object)int12, (object)int13, (object)int14, (object)int15, (object)string16);
	}
}
