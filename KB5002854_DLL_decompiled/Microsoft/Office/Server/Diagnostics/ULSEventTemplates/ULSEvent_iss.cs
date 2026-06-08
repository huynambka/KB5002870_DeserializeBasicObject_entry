namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_iss : ULSEvent
{
	public ULSEvent_iss(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1, string string2)
	{
		Send((object)int0, (object)string1, (object)string2);
	}
}
