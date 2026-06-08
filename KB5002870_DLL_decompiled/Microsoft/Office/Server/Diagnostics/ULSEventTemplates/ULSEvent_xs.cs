namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_xs : ULSEvent
{
	public ULSEvent_xs(uint value)
		: base(value)
	{
	}

	public void Send(int int0, string string1)
	{
		Send((object)int0, (object)string1);
	}
}
