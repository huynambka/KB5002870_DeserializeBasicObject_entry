namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_isss : ULSEvent
{
	public ULSEvent_isss(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, string string2, string string3)
	{
		Send((object)int0, (object)string1, (object)string2, (object)string3);
	}
}
