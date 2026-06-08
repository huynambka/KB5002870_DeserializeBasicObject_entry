namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssiii : ULSEvent
{
	public ULSEvent_ssssiii(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, int int4, int int5, int int6)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)int4, (object)int5, (object)int6);
	}
}
