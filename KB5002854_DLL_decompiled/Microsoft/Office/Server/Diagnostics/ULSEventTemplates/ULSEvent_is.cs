namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_is : ULSEvent
{
	public ULSEvent_is(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1)
	{
		Send((object)int0, (object)string1);
	}
}
