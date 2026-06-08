namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssii : ULSEvent
{
	public ULSEvent_ssssii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, int int4, int int5)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)int4, (object)int5);
	}
}
