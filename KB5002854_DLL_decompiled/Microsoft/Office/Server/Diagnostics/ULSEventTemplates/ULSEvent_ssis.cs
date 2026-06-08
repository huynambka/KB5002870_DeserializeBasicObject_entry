namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssis : ULSEvent
{
	public ULSEvent_ssis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, int int2, string string3)
	{
		Send((object)string0, (object)string1, (object)int2, (object)string3);
	}
}
