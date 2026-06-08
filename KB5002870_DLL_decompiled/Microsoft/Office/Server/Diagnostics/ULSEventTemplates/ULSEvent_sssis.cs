namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_sssis : ULSEvent
{
	public ULSEvent_sssis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, int int3, string string4)
	{
		Send((object)string0, (object)string1, (object)string2, (object)int3, (object)string4);
	}
}
