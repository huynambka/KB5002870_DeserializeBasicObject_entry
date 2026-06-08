namespace Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

internal sealed class ULSEvent_ssssis : ULSEvent
{
	public ULSEvent_ssssis(uint value)
		: base(value)
	{
	}

	public void Send(string string0, string string1, string string2, string string3, int int4, string string5)
	{
		Send((object)string0, (object)string1, (object)string2, (object)string3, (object)int4, (object)string5);
	}
}
