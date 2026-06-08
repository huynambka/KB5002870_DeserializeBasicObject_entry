namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_xss : ULSEvent
{
	public ULSEvent_xss(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, string string2)
	{
		Send((object)int0, (object)string1, (object)string2);
	}
}
